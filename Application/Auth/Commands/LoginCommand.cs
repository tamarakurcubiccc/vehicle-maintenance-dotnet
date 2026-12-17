using Application.Exceptions;
using Domain;
using FluentValidation;
using Infrastructure.Auth;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Auth.Commands
{
    public class LoginCommand : IRequest<string>
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class LoginCommandValidator : AbstractValidator<LoginCommand>
    {
        public LoginCommandValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Email is not valid.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.");
        }
    }

    public class LoginCommandHandler : IRequestHandler<LoginCommand, string>
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IJwtService jwtService;
        private readonly IValidator<LoginCommand> validator;

        public LoginCommandHandler(UserManager<ApplicationUser> userManager, IJwtService jwtService,
            IValidator<LoginCommand> validator)
        {
            this.userManager = userManager;
            this.jwtService = jwtService;
            this.validator = validator;
        }

        public async Task<string> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            await validator.ValidateAndThrowAsync(request, cancellationToken);

            var user = await userManager.FindByEmailAsync(request.Email);
            if (user == null || !await userManager.CheckPasswordAsync(user, request.Password))
            {
                throw new AuthException();
            }

            var roles = await userManager.GetRolesAsync(user);
            return jwtService.GenerateToken(user, roles);
        }
    }
}