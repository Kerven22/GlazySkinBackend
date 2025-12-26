namespace GlazySkinBackend.Models.Requests.ForUpdate;

public class UpdateOrderRequest
{
    public Guid UserId { get; set; }
    public Guid CategoryId { get; set; }
    public Guid ProductId { get; set; }
}