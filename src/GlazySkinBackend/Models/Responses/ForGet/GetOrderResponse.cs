namespace GlazySkinBackend.Models.Responses.ForGet;

public class GetOrderResponse
{
    public Guid OrderId { get; set; }
    public Guid UserId { get; set; }
    public Guid CategoryId { get; set; }
    public Guid ProductId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}