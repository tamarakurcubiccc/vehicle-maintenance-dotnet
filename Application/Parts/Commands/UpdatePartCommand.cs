using Application.Exceptions;
using FluentValidation;
using Infrastructure;
using MediatR;

namespace Application.Parts.Commands
{
    public class UpdatePartCommand : PartCommandBase, IRequest
    {
    }

    public class UpdatePartCommandValidator : AbstractValidator<UpdatePartCommand>
    {
        public UpdatePartCommandValidator()
        {
            Include(new PartDataValidator());
        }
    }

    public class UpdatePartCommandHandler : IRequestHandler<UpdatePartCommand>
    {
        private readonly MaintenanceContext context;
        private readonly IValidator<UpdatePartCommand> validator;

        public UpdatePartCommandHandler(MaintenanceContext context, IValidator<UpdatePartCommand> validator)
        {
            this.context = context;
            this.validator = validator;
        }

        public async Task Handle(UpdatePartCommand request, CancellationToken cancellationToken)
        {
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            var part = await context.Parts.FindAsync([request.Code], cancellationToken);
            if (part == null)
            {
                throw new NotFoundException($"Part {request.Code} does not exist.");
            }

            part.Name = request.Name;
            part.Price = request.Price;

            await context.SaveChangesAsync(cancellationToken);
        }
    }
}