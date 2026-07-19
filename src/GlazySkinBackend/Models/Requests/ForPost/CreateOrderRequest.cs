namespace GlazySkinBackend.Models.Requests.ForPost;

public class CreateOrderRequest
{
    public Guid ProductId { get; set; }
    
    public int Quantity { get; set; }
}