using Application.Exceptions;
using FluentValidation;
using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Parts.Commands
{
    public class CreatePartCommand : PartCommandBase, IRequest<string>
    {
    }

    public class CreatePartCommandValidator : AbstractValidator<CreatePartCommand>
    {
        public CreatePartCommandValidator()
        {
            Include(new PartDataValidator());
        }
    }

    public class CreatePartCommandHandler : IRequestHandler<CreatePartCommand, string>
    {
        private readonly MaintenanceContext context;
        private readonly IValidator<CreatePartCommand> validator;

        public CreatePartCommandHandler(MaintenanceContext context, IValidator<CreatePartCommand> validator)
        {
            this.context = context;
            this.validator = validator;
        }

        public async Task<string> Handle(CreatePartCommand request, CancellationToken cancellationToken)
        {
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            bool exists = await context.Parts
                .AnyAsync(p => p.Code == request.Code, cancellationToken);
            if (exists)
            {
                throw new BusinessRuleException($"Part {request.Code} already exists.");
            }

            var part = request.ToPart();
            context.Parts.Add(part);
            await context.SaveChangesAsync(cancellationToken);

            return part.Code;
        }
    }
}