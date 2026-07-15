using System.Security.Cryptography;
using System.Text;

namespace GlazySkin.Domain.Authentication;

internal class AesSymmetricEncryptorDecryptor:ISymmetricEncryptor, ISymmetricDecryptor
{
    private readonly Lazy<Aes> _aes = new(Aes.Create);
    private const int IvSize = 16;
    public async Task<string> Encrypt(string plainText, byte[] key, CancellationToken cancellationToken)
    {
        if (key == null || (key.Length != 16 && key.Length != 24 && key.Length != 32))
        {
            throw new ArgumentException("Длина ключа AES должна быть 16, 24 или 32 байта (128, 192 или 256 бит).", nameof(key));
        }
        var iv = RandomNumberGenerator.GetBytes(IvSize);
        
        using var memoryStream = new MemoryStream();
        await memoryStream.WriteAsync(iv, cancellationToken);
        var encryptor = _aes.Value.CreateEncryptor(key, iv); 
            
        await using (var stream = new CryptoStream(
                         memoryStream,
                         encryptor,
                         CryptoStreamMode.Write))
        {
            await stream.WriteAsync(Encoding.UTF8.GetBytes(plainText), cancellationToken); 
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