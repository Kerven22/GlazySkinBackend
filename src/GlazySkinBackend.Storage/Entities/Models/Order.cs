using System.ComponentModel.DataAnnotations;

namespace GlazySkinBackend.Stroage.Entities.Models;

public class Order
{
    [Key]
    public Guid OrederId { get; set; }
    
    public Guid UserId { get; set; }
    
    public Guid CategoryId { get; set; }
    
    public Guid ProductId { get; set; }
    
    public Guid? CartId { get; set; }
    
    
    public DateTimeOffset OrderCreatedAt { get; set; }
}