using GlazySkin.Domain.Authentication;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace GlazySkinBackend.Monitoring;

public static class OpenTelemetryServicesCollectionsExtentions
{
    public static IServiceCollection AddApiMetrics(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOpenTelemetry()
            .WithMetrics(builder =>
                builder.AddAspNetCoreInstrumentation()
                    .AddMeter("GlazySkin.Domain")
                    .AddPrometheusExporter())
            .WithTracing(builder=> builder
                .ConfigureResource(r=>r.AddService("GlazySkin.Domain"))
                .AddAspNetCoreInstrumentation(options =>
                {
                    options.Filter += context =>
                    {
                        return context.Request.Path.Value!.Contains("metrics", StringComparison.InvariantCulture) &&
                               !context.Request.Path.Value!.Contains("swagger", StringComparison.InvariantCulture);
                    };
                    options.EnrichWithHttpResponse = (activity, response) =>
                    {
                        activity.AddTag("error", response.StatusCode>=400);
                    };
                })
                .AddEntityFrameworkCoreInstrumentation(cfg=>cfg.SetDbStatementForText = true)
                .AddSource("My.Activity")
                .AddConsoleExporter()
                .AddJaegerExporter(cfg=>cfg.Endpoint = new Uri(configuration.GetConnectionString("jeager")!)));
        
        return services;
    }
}