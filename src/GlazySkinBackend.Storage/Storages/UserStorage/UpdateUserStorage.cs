using AutoMapper;
using AutoMapper.QueryableExtensions;
using GlazySkinBackend.Domain.Models;
using GlazySkin.Domain.UseCases.User.UpdateUser;
using GlazySkinBackend.Stroage.DbContexts;
using GlazySkinBackend.Stroage.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace GlazySkinBackend.Storage.Storages.UserStorage;

internal class UpdateUserStorage(
    GlazySkinDbContext _dbContext,
    IMapper _mapper):IUpdateUserStorage
{
   
    public async Task<UserDto> UpdateUser(Guid userId, string firstName, string secondName, string email, string phoneNumber, string adderss,
        int age, CancellationToken cancellationToken)
    {
        var userDto = new UserDto()
        {
            FirstName = firstName, 
            SecondName = secondName, 
            Email = email, 
            PhoneNumber = phoneNumber,
            Address = adderss,
            Age = age
        };
        
        await _dbContext.Users
            .ProjectTo<User>(_mapper.ConfigurationProvider)
            .FirstAsync(u => u.UserId == userId, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        
        return userDto;
    }
}