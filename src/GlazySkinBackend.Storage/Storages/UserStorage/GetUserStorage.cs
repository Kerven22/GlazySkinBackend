using AutoMapper;
using AutoMapper.QueryableExtensions;
using GlazySkinBackend.Domain.Models;
using GlazySkin.Domain.UseCases.User.GetUser;
using GlazySkinBackend.Stroage.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace GlazySkinBackend.Storage.Storages.UserStorage;

internal class GetUserStorage:IGetUserStorage
{
    private readonly GlazySkinDbContext _dbContext;
    private readonly IMapper _mapper;
    public GetUserStorage(GlazySkinDbContext dbContext,IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }
    
    public async Task<UserDto> Execute(Guid userId, CancellationToken cancellationToken)
    {
        return  await _dbContext.Users
            .Where(u => u.UserId == userId)
            .ProjectTo<UserDto>(_mapper.ConfigurationProvider)
            .FirstAsync(cancellationToken);
    }
}