namespace GlazySkinBackend.Models.Requests.ForGet;

public class GetProductRequest
{
    public Guid CategoryId { get; set; }
    public Guid ProductId { get; set; }
}