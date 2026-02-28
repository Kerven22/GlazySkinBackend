using GlazySkin.Domain.Authentication;
using GlazySkin.Domain.Monitoring;
using MediatR;

namespace GlazySkin.Domain.UseCases.User.SignIn;

public record SignInCommand(string Login, string Password):IRequest<(IIdentity, string)>, IMonitoredRequest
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