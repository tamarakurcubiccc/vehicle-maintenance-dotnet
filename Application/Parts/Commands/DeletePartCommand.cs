using Application.Exceptions;
using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Parts.Commands
{
    public class DeletePartCommand : IRequest
    {
        public string Code { get; set; } = string.Empty;
    }

    public class DeletePartCommandHandler : IRequestHandler<DeletePartCommand>
    {
        private readonly MaintenanceContext context;

        public DeletePartCommandHandler(MaintenanceContext context)
        {
            this.context = context;
        }

        public async Task Handle(DeletePartCommand request, CancellationToken cancellationToken)
        {
            var part = await context.Parts.FindAsync([request.Code], cancellationToken);
            if (part == null)
            {
                throw new NotFoundException($"Part {request.Code} does not exist.");
            }

            bool isUsed = await context.ServiceItems
                .AnyAsync(si => si.PartCode == request.Code, cancellationToken);
            if (isUsed)
            {
                throw new BusinessRuleException(
                    $"Part {request.Code} is used in service records and cannot be deleted.");
            }

            context.Parts.Remove(part);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}