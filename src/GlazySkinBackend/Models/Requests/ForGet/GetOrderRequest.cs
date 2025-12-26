namespace GlazySkinBackend.Models.Requests.ForGet;

public class GetOrderRequest
{
    public Guid UserId { get; set; }
    public Guid OrderId { get; set; }
}