using GlazySkin.Domain.Monitoring;
using GlazySkinBackend.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.Category.UpdateCategory;

public record UpdateCategoryCommand(Guid categoyId, string title):IRequest<CategoryDto>, IMonitoredRequest
{ 
    public void MonitorSuccess(DomainMetrics metrics)
    {
        metrics.IncrementCounter(this.GetType().Name, 1, DomainMetrics.ResutlTags(true));
    }

    public void MonitorFailure(DomainMetrics metrics)
    {
        metrics.IncrementCounter(this.GetType().Name, 1, DomainMetrics.ResutlTags(false));
    }
}