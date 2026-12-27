using Application.Exceptions;
using Application.Telemetry;
using FluentValidation;
using Infrastructure;
using Infrastructure.Suppliers;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Application.ServiceRecords.Queries
{
    public static class ExperimentVariants
    {
        public const string Default = "default";
        public const string NPlusOne = "n-plus-one";
        public const string NPlusOneFixed = "n-plus-one-fixed";
        public const string SlowDependency = "slow-dependency";
        public const string SlowDependencyFixed = "slow-dependency-fixed";
        public const string RedundantQuery = "redundant-query";
        public const string RedundantQueryFixed = "redundant-query-fixed";

        public static readonly string[] All =
        [
            Default, NPlusOne, NPlusOneFixed, SlowDependency, SlowDependencyFixed, RedundantQuery, RedundantQueryFixed
        ];

        // supplier delay per call, used only in slow-dependency variants
        public const int SupplierDelayMs = 800;
    }

    public class GetServiceRecordByIdQuery : IRequest<ServiceRecordDetailsDto>
    {
        public int Id { get; set; }
        public string Variant { get; set; } = ExperimentVariants.Default;
    }

    public class GetServiceRecordByIdQueryValidator : AbstractValidator<GetServiceRecordByIdQuery>
    {
        public GetServiceRecordByIdQueryValidator()
        {
            RuleFor(x => x.Variant)
                .Must(v => ExperimentVariants.All.Contains(v))
                .WithMessage($"Variant must be one of: {string.Join(", ", ExperimentVariants.All)}.");
        }
    }

    public class GetServiceRecordByIdQueryHandler : IRequestHandler<GetServiceRecordByIdQuery, ServiceRecordDetailsDto>
    {
        private readonly MaintenanceContext context;
        private readonly SupplierClient supplierClient;

        public GetServiceRecordByIdQueryHandler(MaintenanceContext context, SupplierClient supplierClient)
        {
            this.context = context;
            this.supplierClient = supplierClient;
        }

        public async Task<ServiceRecordDetailsDto> Handle(GetServiceRecordByIdQuery request, CancellationToken cancellationToken)
        {
            // variant is visible as a tag on the Handler span
            Activity.Current?.SetTag("experiment.variant", request.Variant);

            // 1. database – own span, SQL spans become its children
            ServiceRecordDetailsDto serviceRecord;
            using (var loadActivity = ApplicationTelemetry.Source.StartActivity("Load service record"))
            {
                serviceRecord = request.Variant switch
                {
                    ExperimentVariants.NPlusOne => await LoadWithNPlusOneAsync(request.Id, cancellationToken),
                    ExperimentVariants.RedundantQuery => await LoadWithRedundantQueryAsync(request.Id, cancellationToken),
                    _ => await LoadAsync(request.Id, cancellationToken)
                };
                loadActivity?.SetTag("service.items.count", serviceRecord.Items.Count);
            }

            // 2. supplier – own span, HTTP spans become its children
            List<ServiceItemDto> items;
            using (ApplicationTelemetry.Source.StartActivity("Add supplier prices"))
            {
                items = request.Variant switch
                {
                    ExperimentVariants.SlowDependency =>
                        await AddSupplierPricesOneByOneAsync(serviceRecord.Items, ExperimentVariants.SupplierDelayMs, cancellationToken),
                    ExperimentVariants.SlowDependencyFixed =>
                        await AddSupplierPricesAsync(serviceRecord.Items, ExperimentVariants.SupplierDelayMs, cancellationToken),
                    _ => await AddSupplierPricesAsync(serviceRecord.Items, 0, cancellationToken)
                };
            }

            return serviceRecord with { Items = items };
        }

        // CORRECT: one SQL query with projection (service record, vehicle, mechanic, items, part names)
        private async Task<ServiceRecordDetailsDto> LoadAsync(int id, CancellationToken cancellationToken)
        {
            var serviceRecord = await context.ServiceRecords
                .Where(s => s.Id == id)
                .Select(s => new ServiceRecordDetailsDto(
                    s.Id,
                    s.Date,
                    s.Mileage,
                    s.Description,
                    s.VehicleLicensePlate,
                    s.Vehicle!.Make + " " + s.Vehicle.Model,
                    s.Mechanic!.FirstName + " " + s.Mechanic.LastName,
                    s.Items.Sum(i => i.Quantity * i.UnitPrice),
                    s.Items
                        .OrderBy(i => i.PartCode)
                        .Select(i => new ServiceItemDto(
                            i.PartCode,
                            i.Part!.Name,
                            i.Quantity,
                            i.UnitPrice,
                            i.Quantity * i.UnitPrice,
                            null,
                            null))
                        .ToList()))
                .SingleOrDefaultAsync(cancellationToken);

            if (serviceRecord == null)
            {
                throw new NotFoundException($"Service record {id} does not exist.");
            }

            return serviceRecord;
        }

        // PROBLEM n-plus-one: one query for the service record, then one query per item for the part name
        private async Task<ServiceRecordDetailsDto> LoadWithNPlusOneAsync(int id, CancellationToken cancellationToken)
        {
            var serviceRecord = await context.ServiceRecords
                .AsNoTracking()
                .Include(s => s.Vehicle)
                .Include(s => s.Mechanic)
                .Include(s => s.Items)
                .SingleOrDefaultAsync(s => s.Id == id, cancellationToken);

            if (serviceRecord == null)
            {
                throw new NotFoundException($"Service record {id} does not exist.");
            }

            var items = new List<ServiceItemDto>();
            foreach (var item in serviceRecord.Items.OrderBy(i => i.PartCode))
            {
                var partName = await context.Parts
                    .Where(p => p.Code == item.PartCode)
                    .Select(p => p.Name)
                    .SingleAsync(cancellationToken);

                items.Add(new ServiceItemDto(
                    item.PartCode,
                    partName,
                    item.Quantity,
                    item.UnitPrice,
                    item.Quantity * item.UnitPrice,
                    null,
                    null));
            }

            return new ServiceRecordDetailsDto(
                serviceRecord.Id,
                serviceRecord.Date,
                serviceRecord.Mileage,
                serviceRecord.Description,
                serviceRecord.VehicleLicensePlate,
                serviceRecord.Vehicle!.Make + " " + serviceRecord.Vehicle.Model,
                serviceRecord.Mechanic!.FirstName + " " + serviceRecord.Mechanic.LastName,
                items.Sum(i => i.LineTotal),
                items);
        }

        // PROBLEM redundant-query: checks existence with one query, then loads the same record with another
        private async Task<ServiceRecordDetailsDto> LoadWithRedundantQueryAsync(int id, CancellationToken cancellationToken)
        {
            bool exists = await context.ServiceRecords
                .AnyAsync(s => s.Id == id, cancellationToken);
            if (!exists)
            {
                throw new NotFoundException($"Service record {id} does not exist.");
            }

            return await LoadAsync(id, cancellationToken);
        }

        // CORRECT: one HTTP call for all parts
        private async Task<List<ServiceItemDto>> AddSupplierPricesAsync(IEnumerable<ServiceItemDto> items,
            int delayMs, CancellationToken cancellationToken)
        {
            var codes = items.Select(i => i.PartCode);
            var supplierPrices = await supplierClient.GetPricesAsync(codes, delayMs, cancellationToken);

            var pricesByCode = supplierPrices
                .ToDictionary(p => p.Code, StringComparer.OrdinalIgnoreCase);

            return items
                .Select(i =>
                {
                    var supplier = pricesByCode.GetValueOrDefault(i.PartCode);
                    return i with
                    {
                        SupplierPrice = supplier?.Price,
                        InStock = supplier?.InStock
                    };
                })
                .ToList();
        }

        // PROBLEM slow-dependency: one HTTP call per item, one after another
        private async Task<List<ServiceItemDto>> AddSupplierPricesOneByOneAsync(IEnumerable<ServiceItemDto> items,
            int delayMs, CancellationToken cancellationToken)
        {
            var result = new List<ServiceItemDto>();
            foreach (var item in items)
            {
                var supplier = await supplierClient.GetPriceAsync(item.PartCode, delayMs, cancellationToken);
                result.Add(item with
                {
                    SupplierPrice = supplier?.Price,
                    InStock = supplier?.InStock
                });
            }
            return result;
        }
    }
}