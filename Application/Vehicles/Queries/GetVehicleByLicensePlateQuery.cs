using Application.Exceptions;
using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Vehicles.Queries
{
    public class GetVehicleByLicensePlateQuery : IRequest<VehicleDetailsDto>
    {
        public string LicensePlate { get; set; } = string.Empty;
    }

    public class GetVehicleByLicensePlateQueryHandler : IRequestHandler<GetVehicleByLicensePlateQuery, VehicleDetailsDto>
    {
        private readonly MaintenanceContext context;

        public GetVehicleByLicensePlateQueryHandler(MaintenanceContext context)
        {
            this.context = context;
        }

        public async Task<VehicleDetailsDto> Handle(GetVehicleByLicensePlateQuery request, CancellationToken cancellationToken)
        {
            var vehicle = await context.Vehicles
                .Where(v => v.LicensePlate == request.LicensePlate)
                .Select(v => new VehicleDetailsDto(
                    v.LicensePlate,
                    v.Make,
                    v.Model,
                    v.ManufactureYear,
                    v.Mileage,
                    v.ServiceRecords.Count(),
                    v.ServiceRecords.Max(s => (DateTime?)s.Date)))
                .SingleOrDefaultAsync(cancellationToken);

            if (vehicle == null)
            {
                throw new NotFoundException($"Vehicle {request.LicensePlate} does not exist.");
            }

            return vehicle;
        }
    }
}