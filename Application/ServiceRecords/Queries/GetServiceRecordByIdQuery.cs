using Application.Exceptions;
using Infrastructure;
using Infrastructure.Suppliers;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.ServiceRecords.Queries
{
    public class GetServiceRecordByIdQuery : IRequest<ServiceRecordDetailsDto>
    {
        public int Id { get; set; }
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

            var serviceRecord = await context.ServiceRecords
                .Where(s => s.Id == request.Id)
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
                throw new NotFoundException($"Service record {request.Id} does not exist.");
            }

            var codes = serviceRecord.Items.Select(i => i.PartCode);
            var supplierPrices = await supplierClient.GetPricesAsync(codes, cancellationToken);
            var pricesByCode = supplierPrices.ToDictionary(p => p.Code, StringComparer.OrdinalIgnoreCase);

            var items = serviceRecord.Items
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

            return serviceRecord with { Items = items };
        }

    }
    }
