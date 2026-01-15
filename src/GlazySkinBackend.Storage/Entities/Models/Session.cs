using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GlazySkinBackend.Stroage.Entities.Models;

public class Session
{
    [Key]
    public Guid SessionId { get; set; }
    
    public Guid UserId { get; set; }
    public DateTimeOffset ExpiredAt { get; set; }
    
    [ForeignKey(nameof(UserId))]
    public User User { get; set; }
}