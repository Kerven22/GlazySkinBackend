namespace GlazySkinBackend.Models.Requests.ForUpdate;

public class UpdateProductRequest
{
    public Guid ProductId { get; set; }
    public Guid CategoryId { get; set; }
    public string Title { get; set; }
    public decimal Price { get; set; }
}