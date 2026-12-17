using Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using FluentValidation;

namespace RestWebApi.ErrorHandling
{
    public class GlobalExceptionHandler:IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            if (exception is NotFoundException notFound)
            {
                await Results.Problem(
                    title: "Not found",
                    detail: notFound.Message,
                    statusCode: StatusCodes.Status404NotFound
                ).ExecuteAsync(httpContext);
                return true;
            }

            if (exception is BusinessRuleException businessRule)
            {
                await Results.Problem(
                    title: "Business rule violated",
                    detail: businessRule.Message,
                    statusCode: StatusCodes.Status400BadRequest
                ).ExecuteAsync(httpContext);
                return true;
            }

            if (exception is AuthException auth)
            {
                await Results.Problem(
                    title: "Unauthorized",
                    detail: auth.Message,
                    statusCode: StatusCodes.Status401Unauthorized
                ).ExecuteAsync(httpContext);
                return true;
            }

            if (exception is ValidationException validationException)
            {
                var errors=validationException.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.ErrorMessage).ToArray()
                    );

                await Results.ValidationProblem(errors, title: "Invalid data")
                    .ExecuteAsync(httpContext);
                return true;
            }

            // everything else: 500 without details
            return false;
        }
    }
}
