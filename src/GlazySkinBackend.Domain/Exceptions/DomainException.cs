namespace GlazySkin.Domain.UseCases.Exceptions;

public class DomainException:Exception
{
    private readonly DomainErrorCode _domainErrorCode; 
    
    public DomainException(DomainErrorCode errorCode, string message)
    {
        _domainErrorCode = errorCode;
    }
}