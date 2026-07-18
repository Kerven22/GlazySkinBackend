namespace GlazySkin.Domain.Models;

public class CartProductDto
{
    public Guid IdProduct { get; set; }
    public string Name { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal Unit_Price { get; set; }
}