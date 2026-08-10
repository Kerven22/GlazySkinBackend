using GlazySkin.Domain.Authentication;
using System.Security.Cryptography;
using System.Text;
using FluentAssertions;


namespace GlazySkinBackend.Authentication;

public class AesSymmetricEncryptorDecryptorShould
{
    private readonly AesSymmetricEncryptorDecryptor _service;

    public AesSymmetricEncryptorDecryptorShould()
    {
        _service = new AesSymmetricEncryptorDecryptor();
    }

    [Theory]
    [InlineData(16)] // AES-128
    [InlineData(24)] // AES-192
    [InlineData(32)] // AES-256
    public async Task EncryptAndDecrypt_ValidKeySizes_ShouldReturnOriginalText(int keySize)
    {
        // Arrange
        var originalText = "Hello, World! Secret Message 123 @#$";
        var key = RandomNumberGenerator.GetBytes(keySize);

        // Act
        var encryptedText = await _service.Encrypt(originalText, key, CancellationToken.None);
        var decryptedText = await _service.Decryptor(encryptedText, key, CancellationToken.None);

        // Assert
        encryptedText.Should().NotBeNullOrEmpty();
        encryptedText.Should().NotBe(originalText); // Текст действительно зашифрован
        decryptedText.Should().Be(originalText);     // Дешифрация вернула исходный текст
    }

    [Fact]
    public async Task Encrypt_SameTextTwice_ShouldProduceDifferentCiphertextsDueToRandomIv()
    {
        // Arrange
        var plainText = "Consistent text";
        var key = RandomNumberGenerator.GetBytes(32);

        // Act
        var ciphertext1 = await _service.Encrypt(plainText, key, CancellationToken.None);
        var ciphertext2 = await _service.Encrypt(plainText, key, CancellationToken.None);

        // Assert
        ciphertext1.Should().NotBe(ciphertext2); // IV случайный, поэтому шифротексты разные
    }

    [Theory]
    [InlineData(0)]
    [InlineData(15)]
    [InlineData(31)]
    [InlineData(64)]
    public async Task Encrypt_InvalidKeySize_ShouldThrowArgumentException(int invalidSize)
    {
        // Arrange
        var plainText = "Some text";
        var invalidKey = new byte[invalidSize];

        // Act
        Func<Task> act = async () => await _service.Encrypt(plainText, invalidKey, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>()
            .WithParameterName("key")
            .WithMessage("*Длина ключа AES должна быть 16, 24 или 32 байта*");
    }

    [Fact]
    public async Task Encrypt_NullKey_ShouldThrowArgumentException()
    {
        // Arrange
        var plainText = "Some text";

        // Act
        Func<Task> act = async () => await _service.Encrypt(plainText, null!, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>()
            .WithParameterName("key");
    }

    [Fact]
    public async Task Decryptor_CorruptedCiphertext_ShouldThrowCryptographicException()
    {
        // Arrange
        var key = RandomNumberGenerator.GetBytes(32);
        var invalidBase64 = Convert.ToBase64String(Encoding.UTF8.GetBytes("ShortInvalidStringWith16BytesIV!!!!"));

        // Act
        Func<Task> act = async () => await _service.Decryptor(invalidBase64, key, CancellationToken.None);

        // Assert
        // Ошибка возникнет при финализации CryptoStream из-за неверного паддинга битых данных
        await act.Should().ThrowAsync<CryptographicException>();
    }
}
