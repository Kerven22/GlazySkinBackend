using OpenTelemetry.Metrics;

namespace GlazySkinBackend.Monitoring;

public static class MetricsServicesCollectionsExtentions
{
    public static IServiceCollection AddApiMetrics(this IServiceCollection services)
    {
        services.AddOpenTelemetry()
            .WithMetrics(builder =>
                builder.AddAspNetCoreInstrumentation()
                    .AddMeter("GlazySkin.Domain")
                    .AddPrometheusExporter()
                    .AddView("http.server.request.duration", new ExplicitBucketHistogramConfiguration()
                    {
                        Boundaries = [0, 0.05, 0.1, 0.25, 0.5, 0.75, 1, 2.5, 5, 7.5, 10]
                    }));
        
        return services;
    }
}