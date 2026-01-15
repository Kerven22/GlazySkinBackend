using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GlazySkinBackend.Stroage.Entities.Models;

public class Cart
{
    [Key]
    public Guid CartId { get; set; }
    
    public Guid UserId { get; set; }
    
    public User User { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>(); 
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    
}