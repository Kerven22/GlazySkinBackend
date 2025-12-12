using System.Security.Cryptography;
using System.Text;

namespace GlazySkin.Domain.Authentication;

public class PasswordManager:IPasswordManager
{
    private readonly Lazy<SHA256> sha256 = new(SHA256.Create);
    private const int SaltLength = 100; 
    
    public (byte[] Salt, byte[] Hash) GeneratePasswordParts(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltLength);
        
        var hash = ComputeHash(password, salt);
        return (salt, hash.ToArray()); 
    }
    public bool ComparePasswords(string password, byte[] salt, byte[] passwordHash)=>
        ComputeHash(password, salt).SequenceEqual(passwordHash);

    private ReadOnlySpan<byte> ComputeHash(string plaintText, byte[] salt)
    {
        var plainTextBytes = Encoding.UTF8.GetBytes(plaintText);
        var buffer = new byte[plainTextBytes.Length + salt.Length]; 
        Array.Copy(plainTextBytes, buffer, plainTextBytes.Length);
        Array.Copy(salt,0,buffer,plainTextBytes.Length,salt.Length);
        lock (sha256)
        {
            return sha256.Value.ComputeHash(buffer);
        }
    }
}