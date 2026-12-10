using Application.Exceptions;
using FluentValidation;
using Infrastructure;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace Application.Vehicles.Commands
{
    //what client sends
    public class CreateVehicleCommand: VehicleCommandBase,IRequest<string>
    {
      
    }

    //validator
    public class CreateVehicleCommandValidator : AbstractValidator<CreateVehicleCommand>
    {
        public CreateVehicleCommandValidator()
        {
            Include(new VehicleDataValidator());
        }
    }

        public class CreateVehicleCommandHandler : IRequestHandler<CreateVehicleCommand, string>
        {
            private readonly MaintenanceContext context;
            private readonly IValidator<CreateVehicleCommand> validator;

            public CreateVehicleCommandHandler(MaintenanceContext context, IValidator<CreateVehicleCommand> validator)
            {
                this.context = context;
                this.validator = validator;
            }

            public async Task<string> Handle(CreateVehicleCommand request, CancellationToken cancellationToken)
            {
                await validator.ValidateAndThrowAsync(request, cancellationToken);

                bool exists = await context.Vehicles
                    .AnyAsync(v => v.LicensePlate == request.LicensePlate, cancellationToken);
                if (exists)
                {
                    throw new BusinessRuleException($"Vehicle {request.LicensePlate} already exists.");
                }

                var vehicle = request.ToVehicle();
                context.Vehicles.Add(vehicle);
                await context.SaveChangesAsync(cancellationToken);

                return vehicle.LicensePlate;
            }
        }
}
