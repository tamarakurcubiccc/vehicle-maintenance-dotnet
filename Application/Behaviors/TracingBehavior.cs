using Application.Telemetry;
using MediatR;
using System.Diagnostics;

namespace Application.Behaviors
{
    public class TracingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : notnull
    {
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            var requestName = typeof(TRequest).Name;

            using var activity = ApplicationTelemetry.Source.StartActivity($"MediatR {requestName}");
            activity?.SetTag("mediatr.request", requestName);

            try
            {
                var response = await next();
                activity?.SetStatus(ActivityStatusCode.Ok);
                return response;
            }
            catch (Exception exception)
            {
                // only the exception type: messages can contain personal data
                activity?.SetStatus(ActivityStatusCode.Error, exception.GetType().Name);
                throw;
            }
        }
    }
}