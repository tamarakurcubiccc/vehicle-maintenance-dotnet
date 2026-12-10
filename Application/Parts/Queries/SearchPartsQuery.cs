using Domain;
using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Parts.Queries
{
    public class SearchPartsQuery : IRequest<List<PartDto>>
    {
        public string? Name { get; set; }
        public decimal? MaxPrice { get; set; }
    }

    public class SearchPartsQueryHandler : IRequestHandler<SearchPartsQuery, List<PartDto>>
    {
        private readonly MaintenanceContext context;

        public SearchPartsQueryHandler(MaintenanceContext context)
        {
            this.context = context;
        }

        public async Task<List<PartDto>> Handle(SearchPartsQuery request, CancellationToken cancellationToken)
        {
            IQueryable<Part> query = context.Parts;

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                query = query.Where(p => p.Name.Contains(request.Name));
            }

            if (request.MaxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= request.MaxPrice.Value);
            }

            return await query
                .OrderBy(p => p.Name)
                .Select(p => new PartDto(p.Code, p.Name, p.Price))
                .ToListAsync(cancellationToken);
        }
    }
}