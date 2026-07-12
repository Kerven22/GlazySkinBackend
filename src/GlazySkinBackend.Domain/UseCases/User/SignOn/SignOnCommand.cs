
using GlazySkin.Domain.Monitoring;
using GlazySkinBackend.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.User.SignOn;

public record SignOnCommand(
    string Login,
    string Password,
    
    string FirstName,
    string SecondName,
    string PhoneNumber,
    string Email,
    int Age):IRequest<UserDto>, IMonitoredRequest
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