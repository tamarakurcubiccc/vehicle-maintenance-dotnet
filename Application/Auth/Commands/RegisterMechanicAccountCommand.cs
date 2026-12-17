using Application.Exceptions;
using Domain;
using FluentValidation;
using FluentValidation.Results;
using Infrastructure;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Application.Auth.Commands
{
    public class RegisterMechanicAccountCommand : IRequest<string>
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public int MechanicId { get; set; }
    }

    public class RegisterMechanicAccountCommandValidator : AbstractValidator<RegisterMechanicAccountCommand>
    {
        public RegisterMechanicAccountCommandValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Email is not valid.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.");

            RuleFor(x => x.MechanicId)
                .GreaterThan(0).WithMessage("Mechanic is required.");
        }
    }

    public class RegisterMechanicAccountCommandHandler : IRequestHandler<RegisterMechanicAccountCommand, string>
    {
        private readonly MaintenanceContext context;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IValidator<RegisterMechanicAccountCommand> validator;

        public RegisterMechanicAccountCommandHandler(MaintenanceContext context,
            UserManager<ApplicationUser> userManager, IValidator<RegisterMechanicAccountCommand> validator)
        {
            this.context = context;
            this.userManager = userManager;
            this.validator = validator;
        }

        public async Task<string> Handle(RegisterMechanicAccountCommand request, CancellationToken cancellationToken)
        {
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            bool mechanicExists = await context.Mechanics
                .AnyAsync(m => m.Id == request.MechanicId, cancellationToken);
            if (!mechanicExists)
            {
                throw new BusinessRuleException($"Mechanic {request.MechanicId} does not exist.");
            }

            bool hasAccount = await userManager.Users
                .AnyAsync(u => u.MechanicId == request.MechanicId, cancellationToken);
            if (hasAccount)
            {
                throw new BusinessRuleException($"Mechanic {request.MechanicId} already has an account.");
            }

            if (await userManager.FindByEmailAsync(request.Email) != null)
            {
                throw new BusinessRuleException($"Email {request.Email} is already used.");
            }

            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                MechanicId = request.MechanicId
            };

            // Identity hashes the password and checks password rules
            var result = await userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                var failures = result.Errors.Select(e => new ValidationFailure(
                    e.Code.Contains("Password") ? nameof(request.Password) : nameof(request.Email),
                    e.Description));
                throw new ValidationException(failures);
            }

            await userManager.AddToRoleAsync(user, Roles.Mechanic);
            return user.Id;
        }
    }
}