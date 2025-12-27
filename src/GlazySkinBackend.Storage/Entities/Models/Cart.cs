using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GlazySkinBackend.Stroage.Entities.Models;

public class Cart
{
    [Key]
    public Guid CartId { get; set; }
    
    public Guid UserId { get; set; }
    
   // [ForeignKey(nameof(UserId))]
    public User User { get; set; }
    
    public ICollection<Product>? Products { get; set; }
    public int? Quantity { get; set; }
    public decimal? Price { get; set; }
    
}