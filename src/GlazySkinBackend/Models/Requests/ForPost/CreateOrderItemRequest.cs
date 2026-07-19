namespace GlazySkinBackend.Models.Requests.ForPost;

public class CreateOrderItemRequest
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
}