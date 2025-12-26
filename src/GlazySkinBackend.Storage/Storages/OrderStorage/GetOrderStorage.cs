using AutoMapper;
using AutoMapper.QueryableExtensions;
using GlazySkinBackend.Domain.Models;
using GlazySkin.Domain.UseCases.Order;
using GlazySkinBackend.Stroage.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace GlazySkinBackend.Storage.Storages.OrderStorage;

public class GetOrderStorage:IGetOrderStorage
{
    private readonly GlazySkinDbContext _dbContext;
    private readonly IMapper _mapper;
    public GetOrderStorage(
        GlazySkinDbContext dbContext,
        IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper; 
    }
    public async Task<OrderDto> GetOrder(Guid orderId, CancellationToken cancellationToken)
    {
        return await _dbContext.Orders
            .ProjectTo<OrderDto>(_mapper.ConfigurationProvider)
            .FirstAsync(o => o.OrderId == orderId, cancellationToken); 
    }
}