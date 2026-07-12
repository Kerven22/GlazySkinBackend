using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GlazySkinBackend.Stroage.Entities.Models;

public class User
{
    [Key]
    public Guid UserId { get; set; }

    public string Login { get; set; } = string.Empty; 
    public byte[] PasswordHash { get; set; }
    public byte[] Salt { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string SecondName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty; 
    public int Age { get; set; }
    
    public string? Address { get; set; }
    public DateTimeOffset RegistredAt { get; set; }
    
    public Cart? Cart { get; set; }
    
    [InverseProperty(nameof(Session.User))]
    public ICollection<Session> Sessions { get; set; }
}