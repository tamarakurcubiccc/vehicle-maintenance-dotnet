using Domain;
using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Vehicles.Queries
{
    public class SearchVehiclesQuery : IRequest<List<VehicleListItemDto>>
    {
        public string? Make { get; set; }
        public string? Model { get; set; }
        public int? MinYear { get; set; }
    }

    public class SearchVehiclesQueryHandler : IRequestHandler<SearchVehiclesQuery, List<VehicleListItemDto>>
    {
        private readonly MaintenanceContext context;

        public SearchVehiclesQueryHandler(MaintenanceContext context)
        {
            this.context = context;
        }

        public async Task<List<VehicleListItemDto>> Handle(SearchVehiclesQuery request, CancellationToken cancellationToken)
        {
            IQueryable<Vehicle> query = context.Vehicles;

            if (!string.IsNullOrWhiteSpace(request.Make))
            {
                query = query.Where(v => v.Make.Contains(request.Make));
            }

            if (!string.IsNullOrWhiteSpace(request.Model))
            {
                query = query.Where(v => v.Model.Contains(request.Model));
            }

            if (request.MinYear.HasValue)
            {
                query = query.Where(v => v.ManufactureYear >= request.MinYear.Value);
            }

            return await query
                .OrderBy(v => v.Make)
                .ThenBy(v => v.Model)
                .Select(v => new VehicleListItemDto(v.LicensePlate, v.Make, v.Model, v.ManufactureYear))
                .ToListAsync(cancellationToken);
        }
    }
}