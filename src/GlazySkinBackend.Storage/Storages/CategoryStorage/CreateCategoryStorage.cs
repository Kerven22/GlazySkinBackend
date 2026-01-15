using AutoMapper;
using AutoMapper.QueryableExtensions;
using GlazySkinBackend.Domain.Models;
using GlazySkin.Domain.UseCases.Category.CreateCategory;
using GlazySkinBackend.Stroage.DbContexts;
using GlazySkinBackend.Stroage.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace GlazySkinBackend.Storage.Storages.CategoryStorage;

internal class CreateCategoryStorage:ICreateCategoryStorage
{
    private readonly GlazySkinDbContext _dbContext;
    private readonly IGuidFactory _guidFactory;
    private readonly IMapper _mapper; 

    public CreateCategoryStorage(
        GlazySkinDbContext dbContext, 
        IMapper mapper,
        IGuidFactory guidFactory)
    {
        _dbContext = dbContext;
        _guidFactory = guidFactory;
        _mapper = mapper; 
    }
    public async Task<CategoryDto> CreateCategory(string name, CancellationToken cancellationToken)
    {
        var id = _guidFactory.Create;
        var category = new Category()
        {
            CategoryId = id, 
            Name = name
        };
        await _dbContext.Categories.AddAsync(category, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

         return await _dbContext.Categories
             .Where(c=>c.CategoryId == id)
             .ProjectTo<CategoryDto>(_mapper.ConfigurationProvider)
            .FirstAsync(cancellationToken);
    }
}