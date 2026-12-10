using FluentValidation;

namespace Application.Parts
{
    public class PartDataValidator : AbstractValidator<PartCommandBase>
    {
        public PartDataValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("Code is required.")
                .MaximumLength(20).WithMessage("Code can have at most 20 characters.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Name can have at most 100 characters.");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Price must be greater than 0.")
                .PrecisionScale(10, 2, false).WithMessage("Price can have at most 8 digits and 2 decimals.");
        }
    }
}