using AutoMapper;
using AutoMapper.QueryableExtensions;
using GlazySkinBackend.Domain.Models;
using GlazySkin.Domain.UseCases.User.GetUsers;
using GlazySkinBackend.Stroage.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace GlazySkinBackend.Storage.Storages.UserStorage;

internal class GetUsersStorage:IGetUsersStorage
{
    private readonly GlazySkinDbContext _dbContext;
    private readonly IMapper _mapper;

    public GetUsersStorage(
        GlazySkinDbContext dbContext,
        IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }
    public async Task<IEnumerable<UserDto>> GetUsers(int skip, int take, CancellationToken cancellationToken)
    {
        return await _dbContext.Users
            .AsNoTracking()
            .OrderBy(u=>u.UserId)
            .Skip(skip)
            .Take(take)
            .ProjectTo<UserDto>(_mapper.ConfigurationProvider)
            .ToArrayAsync(cancellationToken);
    }
}