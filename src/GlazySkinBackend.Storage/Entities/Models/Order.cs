using System.ComponentModel.DataAnnotations;

namespace GlazySkinBackend.Stroage.Entities.Models;

public class Order
{
    [Key]
    public Guid OrderId { get; set; } 
    
    public Guid UserId { get; set; }
    
    public User User { get; set; } 
    
    public DateTimeOffset CreatedAt { get; set; } 
    
    public decimal TotalPrice { get; set; }
    public string Status { get; set; }
    
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}