using Application.Telemetry;
using MediatR;

namespace Application.Behaviors
{
    public class HandlerTracingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : notnull
    {
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            using var activity = ApplicationTelemetry.Source.StartActivity($"Handler {typeof(TRequest).Name}");
            return await next();
        }
    }
}