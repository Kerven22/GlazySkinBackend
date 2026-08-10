using FluentAssertions;
using GlazySkin.Domain.Authentication;
using GlazySkin.Domain.Models;
using Microsoft.Extensions.Options;
using Moq;
using Moq.Language.Flow;

namespace GlazySkinBackend.Authentication;

using System;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

public class AuthenticationServiceShould
{
    private readonly Mock<IOptions<AuthenticationConfiguration>> _mockOptions;
    private readonly Mock<IAuthenticationStorage> _mockStorage;
    private readonly Mock<ISymmetricDecryptor> _mockDecryptor;
    private readonly Mock<ILogger<AuthenticationService>> _mockLogger;
    
    private readonly AuthenticationConfiguration _config;
    private readonly AuthenticationService _service;

    public AuthenticationServiceShould()
    {
        _mockOptions = new Mock<IOptions<AuthenticationConfiguration>>();
        _mockOptions
            .Setup(o => o.Value)
            .Returns(new AuthenticationConfiguration
            {
                Base64String = "XtDotH86WLjaEoFev6uZFN/3C0EQIApoD+5iqqmPtpg=",
            });
        _mockStorage = new Mock<IAuthenticationStorage>();
        _mockDecryptor = new Mock<ISymmetricDecryptor>();
        _mockLogger = new Mock<ILogger<AuthenticationService>>();

        _service = new AuthenticationService(
            _mockOptions.Object,
            _mockStorage.Object,
            _mockDecryptor.Object,
            _mockLogger.Object
        );
    }

    [Fact]
    public async Task Authenticate_ValidToken_ReturnsAuthenticatedUser()
    {
        // Arrange
        var token = "valid-token";
        var userId = Guid.NewGuid();
        var sessionId = Guid.NewGuid();
        var session = new Session 
        { 
            UserId = userId, 
            ExpiresAt = DateTimeOffset.UtcNow.AddHours(1) 
        };

        _mockDecryptor
            .Setup(d => d.Decryptor(token, _config.Key, It.IsAny<CancellationToken>()))
            .ReturnsAsync(sessionId.ToString());

        _mockStorage
            .Setup(s => s.FindSession(sessionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(session);

        // Act
        var result = await _service.Authenticate(token, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().NotBe(User.Guest);
        
        var user = result.Should().BeOfType<User>().Subject;
        user.UserId.Should().Be(userId);
    }

    [Fact]
    public async Task Authenticate_DecryptionThrowsCryptographicException_LogsWarningAndReturnsGuest()
    {
        // Arrange
        var token = "forged-token";
        var exception = new CryptographicException("Decryption failed");

        _mockDecryptor
            .Setup(d => d.Decryptor(token, _config.Key, It.IsAny<CancellationToken>()))
            .ThrowsAsync(exception);

        // Act
        var result = await _service.Authenticate(token, CancellationToken.None);

        // Assert
        result.Should().Be(User.Guest);
        
        _mockLogger.Verify(
            x => x.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Cannot decrypt auth token")),
                exception,
                It.IsAny<Func<It.IsAnyType, Exception, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task Authenticate_DecryptedStringIsNotGuid_ReturnsGuest()
    {
        // Arrange
        var token = "invalid-guid-token";
        _mockDecryptor
            .Setup(d => d.Decryptor(token, _config.Key, It.IsAny<CancellationToken>()))
            .ReturnsAsync("not-a-guid-string");

        // Act
        var result = await _service.Authenticate(token, CancellationToken.None);

        // Assert
        result.Should().Be(User.Guest);
    }

    [Fact]
    public async Task Authenticate_SessionNotFoundInStorage_ReturnsGuest()
    {
        // Arrange
        var token = "valid-token";
        var sessionId = Guid.NewGuid();

        _mockDecryptor
            .Setup(d => d.Decryptor(token, _config.Key, It.IsAny<CancellationToken>()))
            .ReturnsAsync(sessionId.ToString());

        _mockStorage
            .Setup(s => s.FindSession(sessionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Session)null);

        // Act
        var result = await _service.Authenticate(token, CancellationToken.None);

        // Assert
        result.Should().Be(User.Guest);
    }

    [Fact]
    public async Task Authenticate_SessionExpired_ReturnsGuest()
    {
        // Arrange
        var token = "valid-token";
        var sessionId = Guid.NewGuid();
        var expiredSession = new Session 
        { 
            UserId = Guid.NewGuid(), 
            ExpiresAt = DateTimeOffset.UtcNow.AddHours(-1) 
        };

        _mockDecryptor
            .Setup(d => d.Decryptor(token, _config.Key, It.IsAny<CancellationToken>()))
            .ReturnsAsync(sessionId.ToString());

        _mockStorage
            .Setup(s => s.FindSession(sessionId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expiredSession);

        // Act
        var result = await _service.Authenticate(token, CancellationToken.None);

        // Assert
        result.Should().Be(User.Guest);
    }
}
