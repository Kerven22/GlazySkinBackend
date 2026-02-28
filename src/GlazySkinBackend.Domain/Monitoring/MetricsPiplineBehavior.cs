using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;
using OpenTelemetry;
using OpenTelemetry.Context.Propagation;

namespace GlazySkin.Domain.Monitoring;
internal abstract class DefautlDiganosticMiddleware
{
    protected static readonly TextMapPropagator _propagator = Propagators.DefaultTextMapPropagator;
}
internal class MetricsPiplineBehavior<TRequest, TResponse>: DefautlDiganosticMiddleware,IPipelineBehavior<TRequest, TResponse> where TRequest:IRequest<TResponse>
{
    private readonly DomainMetrics _domainMetrics;
    private readonly ILogger<MetricsPiplineBehavior<TRequest, TResponse>> _logger; 
    public MetricsPiplineBehavior(DomainMetrics domainMetrics, ILogger<MetricsPiplineBehavior<TRequest, TResponse>> logger)
    {
        _domainMetrics = domainMetrics;
        _logger = logger; 
    }
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (request is not IMonitoredRequest monitoredRequest) return await next.Invoke();
        
        using var activity = DomainMetrics.ActivitySource.StartActivity("My.Activity", ActivityKind.Internal, default(ActivityContext));
        activity?.AddTag("glazySkin.command", request.GetType().Name);
        
        try
        {
            var result = await next.Invoke();
            monitoredRequest.MonitorSuccess(_domainMetrics);
            activity?.AddTag("error", false); 
            return result; 
        }
        catch (Exception e)
        {
            monitoredRequest.MonitorFailure(_domainMetrics);
            activity?.AddTag("error", true);
            _logger.LogError(e, "Unhendled error caugth while handling commnad {command}", request);
            throw;
        }

    }
}