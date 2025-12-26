namespace GlazySkinBackend.Models.Requests.ForUpdate;

public class UpdateUserRequest
{
    public string Loging { get; set; }
    
    public string FirstName { get; set; }
    
    public string SecondName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public int Age { get; set; }
    public string Address { get; set; }
}