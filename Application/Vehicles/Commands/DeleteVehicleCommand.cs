using Application.Exceptions;
using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Vehicles.Commands
{
    public class DeleteVehicleCommand : IRequest
    {
        public string LicensePlate { get; set; } = string.Empty;
    }

    public class DeleteVehicleCommandHandler : IRequestHandler<DeleteVehicleCommand>
    {
        private readonly MaintenanceContext context;

        public DeleteVehicleCommandHandler(MaintenanceContext context)
        {
            this.context = context;
        }

        public async Task Handle(DeleteVehicleCommand request, CancellationToken cancellationToken)
        {
            var vehicle = await context.Vehicles.FindAsync([request.LicensePlate], cancellationToken);
            if (vehicle == null)
            {
                throw new NotFoundException($"Vehicle {request.LicensePlate} does not exist.");
            }

            bool hasServiceRecords = await context.ServiceRecords
                .AnyAsync(s => s.VehicleLicensePlate == request.LicensePlate, cancellationToken);
            if (hasServiceRecords)
            {
                throw new BusinessRuleException(
                    $"Vehicle {request.LicensePlate} has service records and cannot be deleted.");
            }

            context.Vehicles.Remove(vehicle);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}