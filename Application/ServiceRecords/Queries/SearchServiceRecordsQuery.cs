using Domain;
using FluentValidation;
using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.ServiceRecords.Queries
{
    public class SearchServiceRecordsQuery : IRequest<List<ServiceRecordListItemDto>>
    {
        public string? LicensePlate { get; set; }
        public int? MechanicId { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
    }

    public class SearchServiceRecordsQueryValidator : AbstractValidator<SearchServiceRecordsQuery>
    {
        public SearchServiceRecordsQueryValidator()
        {
            RuleFor(x => x.To)
                .GreaterThanOrEqualTo(x => x.From)
                .When(x => x.From.HasValue && x.To.HasValue)
                .WithMessage("'To' date must be after 'From' date.");
        }
    }

    public class SearchServiceRecordsQueryHandler : IRequestHandler<SearchServiceRecordsQuery, List<ServiceRecordListItemDto>>
    {
        private readonly MaintenanceContext context;

        public SearchServiceRecordsQueryHandler(MaintenanceContext context)
        {
            this.context = context;
        }

        public async Task<List<ServiceRecordListItemDto>> Handle(SearchServiceRecordsQuery request, CancellationToken cancellationToken)
        {
            IQueryable<ServiceRecord> query = context.ServiceRecords;

            if (!string.IsNullOrWhiteSpace(request.LicensePlate))
            {
                query = query.Where(s => s.VehicleLicensePlate == request.LicensePlate);
            }

            if (request.MechanicId.HasValue)
            {
                query = query.Where(s => s.MechanicId == request.MechanicId.Value);
            }

            if (request.From.HasValue)
            {
                var from = request.From.Value.Date;
                query = query.Where(s => s.Date >= from);
            }

            if (request.To.HasValue)
            {
                var toExclusive = request.To.Value.Date.AddDays(1);
                query = query.Where(s => s.Date < toExclusive);
            }

            return await query
                .OrderByDescending(s => s.Date)
                .Select(s => new ServiceRecordListItemDto(
                    s.Id,
                    s.Date,
                    s.VehicleLicensePlate,
                    s.Mechanic!.FirstName + " " + s.Mechanic.LastName,
                    s.Mileage,
                    s.Items.Sum(i => i.Quantity * i.UnitPrice)))
                .ToListAsync(cancellationToken);
        }
    }
}