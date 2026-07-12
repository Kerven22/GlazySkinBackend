using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GlazySkinBackend.Stroage.Entities.Models;

public class Cart
{
    [Key]
    public Guid CartId { get; set; }
    
    public Guid? UserId { get; set; }
    
    public User? User { get; set; }

    public ICollection<CartProduct> Items { get; set; } = new List<CartProduct>();

    public int TotalQuantity => Items.Sum(item => item.Quantity); 
    public decimal TotalPrice => Items.Sum(item => item.Price*item.Quantity); 
}