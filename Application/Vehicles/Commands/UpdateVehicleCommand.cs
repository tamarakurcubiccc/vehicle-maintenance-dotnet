using Application.Exceptions;
using FluentValidation;
using Infrastructure;
using MediatR;

namespace Application.Vehicles.Commands
{
    public class UpdateVehicleCommand : VehicleCommandBase, IRequest
    {
    }

    public class UpdateVehicleCommandValidator : AbstractValidator<UpdateVehicleCommand>
    {
        public UpdateVehicleCommandValidator()
        {
            Include(new VehicleDataValidator());
        }
    }

    public class UpdateVehicleCommandHandler : IRequestHandler<UpdateVehicleCommand>
    {
        private readonly MaintenanceContext context;

        public UpdateVehicleCommandHandler(MaintenanceContext context)
        {
            this.context = context;
        }

        public async Task Handle(UpdateVehicleCommand request, CancellationToken cancellationToken)
        {
            var vehicle = await context.Vehicles.FindAsync([request.LicensePlate], cancellationToken);
            if (vehicle == null)
            {
                throw new NotFoundException($"Vehicle {request.LicensePlate} does not exist.");
            }

            if (request.Mileage < vehicle.Mileage)
            {
                throw new BusinessRuleException(
                    $"Mileage cannot be lower than current vehicle mileage ({vehicle.Mileage}).");
            }

            vehicle.Make = request.Make;
            vehicle.Model = request.Model;
            vehicle.ManufactureYear = request.ManufactureYear;
            vehicle.Mileage = request.Mileage;

            await context.SaveChangesAsync(cancellationToken);
        }
    }
}