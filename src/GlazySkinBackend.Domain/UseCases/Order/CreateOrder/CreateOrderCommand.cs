using GlazySkin.Domain.Monitoring;
using GlazySkinBackend.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.Order.CreateOrder;

public record CreateOrderCommand(Guid UserId, List<CreateOrderItemCommand> Items) : IRequest<OrderDto>, IMonitoredRequest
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

public class CreateOrderItemCommand
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
}