using AutoMapper;
using AutoMapper.QueryableExtensions;
using GlazySkinBackend.Domain.Models;
using GlazySkin.Domain.UseCases.Order.GetOrders;
using GlazySkinBackend.Stroage.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace GlazySkinBackend.Storage.Storages.OrderStorage;

internal class GetOrdersStorage:IGetOrdersStorage
{
    private readonly GlazySkinDbContext _dbContext;
    private readonly IMapper _mapper;

    public GetOrdersStorage(
        GlazySkinDbContext dbContext,
        IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper; 
    }
    public async Task<IEnumerable<OrderDto>> GetOrders(CancellationToken cancellationToken)
    {
        return await _dbContext.Orders
            .ProjectTo<OrderDto>(_mapper.ConfigurationProvider)
            .ToArrayAsync(cancellationToken);
    }
}