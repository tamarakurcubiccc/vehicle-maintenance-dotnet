using Application.Exceptions;
using Infrastructure;
using MediatR;


namespace Application.Parts.Queries
{
    public class GetPartByCodeQuery : IRequest<PartDto>
    {
        public string Code { get; set; } = string.Empty;
    }

    public class GetPartByCodeQueryHandler : IRequestHandler<GetPartByCodeQuery, PartDto>
    {
        private readonly MaintenanceContext context;

        public GetPartByCodeQueryHandler(MaintenanceContext context)
        {
            this.context = context;
        }

        public async Task<PartDto> Handle(GetPartByCodeQuery request, CancellationToken cancellationToken)
        {
            var part = await context.Parts.FindAsync([request.Code], cancellationToken);
            if (part == null)
            {
                throw new NotFoundException($"Part {request.Code} does not exist.");
            }

            return part.ToDto();
        }
    }
}