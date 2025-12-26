namespace GlazySkinBackend.Models.Responses.ForGet;

public class GetProductResponse
{
    public Guid CategoryId { get; set; }
    public Guid ProductId { get; set; }
    public string Title { get; set; }
    public decimal Price { get; set; }
}