using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GlazySkinBackend.Stroage.Entities.Models;

public class User
{
    [Key]
    public Guid UserId { get; set; }
    public string Login { get; set; }
    public byte[] PasswordHash { get; set; }
    public byte[] Salt { get; set; }
    public string FirstName { get; set; }
    public string SecondName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public int Age { get; set; }
    
    public string? Address { get; set; }
    public DateTimeOffset RegistredAt { get; set; }
    
    public Guid CartId { get; set; }
    [ForeignKey(nameof(CartId))]
    public Cart Cart { get; set; }
}