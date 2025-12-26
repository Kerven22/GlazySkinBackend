namespace GlazySkinBackend.Models.Requests.ForPost;

public class CreateProductRequest
{
    public Guid CategoryId { get; set; }
    public string Title { get; set; }
    public decimal Price { get; set; }
}