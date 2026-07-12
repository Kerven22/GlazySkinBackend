using AutoMapper;
using GlazySkin.Domain.UseCases.User.DeleteUser;
using GlazySkinBackend.Domain.Models;
using GlazySkinBackend.Stroage.DbContexts;
using GlazySkinBackend.Stroage.Entities.Models;

namespace GlazySkinBackend.Storage.Storages.UserStorage;

internal class DeleteUserStorage(
    GlazySkinDbContext _dbContext, 
    IMapper _mapper):IDeleteUserStorage
{
    public async Task DeleteUser(UserDto userDto, CancellationToken cancellationToken)
    {
        var user = _mapper.Map<User>(userDto);
            _dbContext.Users.Remove(user);
            await _dbContext.SaveChangesAsync(cancellationToken); 
    }
}