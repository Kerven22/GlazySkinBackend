namespace GlazySkinBackend.Domain.Models;

public class UserDto
{
    public Guid UserId { get; set; }
    
    public Guid CartId { get; set; }
    public string Login { get; set; }
    public string FirstName { get; set; }
    public string SecondName { get; set; }
    public string Address { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public int Age { get; set; }
}