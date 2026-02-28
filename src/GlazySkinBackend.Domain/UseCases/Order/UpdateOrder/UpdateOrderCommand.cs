using GlazySkin.Domain.Monitoring;
using GlazySkinBackend.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.Order.UpdateOrder;

public record UpdateOrderCommand(Guid OrderId, Guid UserId, Guid CategoryId, Guid ProductId): IRequest<OrderDto>, IMonitoredRequest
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