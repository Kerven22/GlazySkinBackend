namespace GlazySkin.Domain.UseCases.User.DeleteUser;

public interface IDeleteUserStorage
{
    Task DeleteUser(Guid userId, CancellationToken cancellationToken);
}