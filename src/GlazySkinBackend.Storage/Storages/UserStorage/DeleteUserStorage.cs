using GlazySkin.Domain.UseCases.User.DeleteUser;

namespace GlazySkinBackend.Storage.Storages.UserStorage;

internal class DeleteUserStorage:IDeleteUserStorage
{
    public Task DeleteUser(Guid userId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}