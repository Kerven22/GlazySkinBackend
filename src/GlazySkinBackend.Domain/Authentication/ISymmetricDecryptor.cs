namespace GlazySkin.Domain.Authentication;

internal interface ISymmetricDecryptor
{
    Task<string> Decryptor(string encryptedText, byte[] key, CancellationToken cancellationToken); 
}