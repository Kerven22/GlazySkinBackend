namespace GlazySkinBackend.Models.Requests.ForPost;

public class CreateOrderRequest
{
    public Guid UserId { get; set; }
    public Guid CategoryId { get; set; }
    
    public Guid CartId { get; set; }
    public Guid ProductId { get; set; }
    
}