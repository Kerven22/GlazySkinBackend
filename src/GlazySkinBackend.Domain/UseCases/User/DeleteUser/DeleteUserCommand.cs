using GlazySkin.Domain.Monitoring;
using MediatR;

namespace GlazySkin.Domain.UseCases.User.DeleteUser;

public record DeleteUserCommand(Guid UserId):IRequest, IMonitoredRequest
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