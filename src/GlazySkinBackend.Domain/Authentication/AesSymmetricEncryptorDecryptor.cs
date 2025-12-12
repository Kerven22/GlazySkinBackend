using System.Security.Cryptography;
using System.Text;

namespace GlazySkin.Domain.Authentication;

internal class AesSymmetricEncryptorDecryptor:ISymmetricEncryptor, ISymmetricDecryptor
{
    private readonly Lazy<Aes> _aes = new(Aes.Create);
    private const int IvSize = 16;
    public async Task<string> Encrypt(string plainText, byte[] key, CancellationToken cancellationToken)
    {
        var iv = RandomNumberGenerator.GetBytes(IvSize);
        using var memoryStream = new MemoryStream();
        await memoryStream.WriteAsync(iv, cancellationToken);
        var encryptor = _aes.Value.CreateEncryptor(key, iv); 
            
        await using (var stream = new CryptoStream(
                         memoryStream,
                         encryptor,
                         CryptoStreamMode.Write))
        {
            await stream.WriteAsync(Convert.FromBase64String(plainText), cancellationToken); 
        }

        return Convert.ToBase64String(memoryStream.ToArray());
    }

    public async Task<string> Decryptor(string encryptedText, byte[] key, CancellationToken cancellationToken)
    {
        var encryptedBytes = Convert.FromBase64String(encryptedText);
        var iv = new byte[IvSize]; 
        Array.Copy(encryptedBytes,0, iv,0, IvSize);
        var decryptor = _aes.Value.CreateDecryptor(key, iv);
        var decryptodStream = new MemoryStream();
        await using (var stream = new CryptoStream(
                         decryptodStream,
                         decryptor,
                         CryptoStreamMode.Write))
        {
            await stream.WriteAsync(encryptedBytes.AsMemory(IvSize), cancellationToken); 
        }

        return Encoding.UTF8.GetString(decryptodStream.ToArray());
    }
}