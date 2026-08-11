namespace GlazySkin.Domain.Authentication;

public interface IPasswordManager
{
    bool ComparePasswords(string password, byte[] salt, byte[] passwordHash);

    (byte[] Salt, byte[] Hash) 
        GeneratePasswordParts(string password); 
}