using Application.Exceptions;
using Domain;
using FluentValidation;
using Infrastructure;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace Application.ServiceRecords.Commands
{
    public class CreateServiceRecordCommand : IRequest<int>
    {
        public string LicensePlate { get; set; } = string.Empty;
        public int MechanicId { get; set; }
        public DateTime Date { get; set; }
        public int Mileage { get; set; }
        public string Description { get; set; } = string.Empty;
        public List<ItemInput> Items { get; set; } = [];

        public class ItemInput
        {
            public string PartCode { get; set; } = string.Empty;
            public int Quantity { get; set; }
        }

        public class CreateServiceRecordCommandValidator : AbstractValidator<CreateServiceRecordCommand>
        {
            public CreateServiceRecordCommandValidator()
            {
                RuleFor(x => x.LicensePlate)
                    .NotEmpty().WithMessage("License plate is required.");

                RuleFor(x => x.MechanicId)
                    .GreaterThan(0).WithMessage("Mechanic is required.");

                RuleFor(x => x.Date)
                    .NotEmpty().WithMessage("Date is required.")
                    .LessThanOrEqualTo(_ => DateTime.Now).WithMessage("Date cannot be in the future.");

                RuleFor(x => x.Mileage)
                    .GreaterThanOrEqualTo(0).WithMessage("Mileage cannot be negative.");

                RuleFor(x => x.Description)
                    .MaximumLength(500).WithMessage("Description can have at most 500 characters.");


                RuleFor(x => x.Items)
                    .Cascade(CascadeMode.Stop)
                    .NotEmpty().WithMessage("Service record must have at least one item.")
                        .Must(items => items.Select(i => (i.PartCode ?? "").ToUpper()).Distinct().Count() == items.Count)
                    .WithMessage("The same part cannot be added more than once.");

                RuleForEach(x => x.Items).ChildRules(item =>
                {
                    item.RuleFor(i => i.PartCode)
                        .NotEmpty().WithMessage("Part code is required.");
                    item.RuleFor(i => i.Quantity)
                        .GreaterThan(0).WithMessage("Quantity must be greater than 0.");
                });
            }
        }
        public class CreateServiceRecordCommandHandler : IRequestHandler<CreateServiceRecordCommand, int>
        {
            private readonly MaintenanceContext context;
            private readonly IValidator<CreateServiceRecordCommand> validator;

            public CreateServiceRecordCommandHandler(MaintenanceContext context, IValidator<CreateServiceRecordCommand> validator)
            {
                this.context = context;
                this.validator = validator;
            }

            public async Task<int> Handle(CreateServiceRecordCommand request, CancellationToken cancellationToken)
            {
                await validator.ValidateAndThrowAsync(request, cancellationToken);

                // 1. vehicle must exist
                var vehicle = await context.Vehicles.FindAsync([request.LicensePlate], cancellationToken);
                if (vehicle == null)
                {
                    throw new BusinessRuleException($"Vehicle {request.LicensePlate} does not exist.");
                }

                // 2. mechanic must exist
                bool mechanicExists = await context.Mechanics
                    .AnyAsync(m => m.Id == request.MechanicId, cancellationToken);
                if (!mechanicExists)
                {
                    throw new BusinessRuleException($"Mechanic {request.MechanicId} does not exist.");
                }
                // 3. all parts must exist – one query for all codes
                var codes = request.Items.Select(i => i.PartCode).ToList();
                var parts = await context.Parts
                    .Where(p => codes.Contains(p.Code))
                    .ToDictionaryAsync(p => p.Code, StringComparer.OrdinalIgnoreCase, cancellationToken);

                var missing = codes.Where(c => !parts.ContainsKey(c)).ToList();
                if (missing.Count > 0)
                {
                    throw new BusinessRuleException($"Parts do not exist: {string.Join(", ", missing)}.");
                }
                // 4. mileage cannot go down
                if (request.Mileage < vehicle.Mileage)
                {
                    throw new BusinessRuleException(
                        $"Mileage cannot be lower than current vehicle mileage ({vehicle.Mileage}).");
                }
                // 5. create service record with items, copy current part price
                var serviceRecord = new ServiceRecord
                {
                    VehicleLicensePlate = vehicle.LicensePlate,
                    MechanicId = request.MechanicId,
                    Date = request.Date,
                    Mileage = request.Mileage,
                    Description = request.Description,
                    Items = request.Items.Select(i => new ServiceItem
                    {
                        PartCode = parts[i.PartCode].Code,
                        Quantity = i.Quantity,
                        UnitPrice = parts[i.PartCode].Price
                    }).ToList()
                };
                vehicle.Mileage = request.Mileage;

                context.ServiceRecords.Add(serviceRecord);
                await context.SaveChangesAsync(cancellationToken);   // all or nothing

                return serviceRecord.Id;
            }
        }
    }
        }
