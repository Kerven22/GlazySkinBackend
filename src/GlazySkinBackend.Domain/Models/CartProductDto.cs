namespace GlazySkin.Domain.Models;

public class CartProductDto
{
    public Guid Id { get; set; }
    public Guid IdProduct { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
}