using Application.Exceptions;
using FluentValidation;
using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Vehicles.Commands
{
    public class CreateVehicleCommand : VehicleCommandBase, IRequest<string>
    {
    }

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

        public CreateVehicleCommandHandler(MaintenanceContext context)
        {
            this.context = context;
        }

        public async Task<string> Handle(CreateVehicleCommand request, CancellationToken cancellationToken)
        {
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