using AutoMapper;
using AutoMapper.QueryableExtensions;
using GlazySkin.Domain.UseCases.Category.GetCategory;
using GlazySkinBackend.Domain.Models;
using GlazySkinBackend.Stroage.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace GlazySkinBackend.Stroage.Storages.CategoryStorage;

internal class GetCategoriesStorage:IGetCategoriesStorage
{
    private readonly GlazySkinDbContext _dbContext;
    private readonly IMapper _mapper; 

    public GetCategoriesStorage(
        GlazySkinDbContext dbContext,
        IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper; 
    }
    public async Task<IEnumerable<CategoryDto>> GetAllCategories(CancellationToken cancellationToken)
    {
        var categories = await _dbContext.Categories
            .ProjectTo<CategoryDto>(_mapper.ConfigurationProvider)
            .ToArrayAsync(cancellationToken);
        return categories; 
    }
}