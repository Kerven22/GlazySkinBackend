using AutoMapper;
using GlazySkinBackend.Domain.Models;
using GlazySkin.Domain.UseCases.Order.UpdateOrder;
using GlazySkinBackend.Stroage.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace GlazySkinBackend.Storage.Storages.OrderStorage;

internal class UpdateOrderStorage:IUpdateOrderStorage
{
    private readonly GlazySkinDbContext _dbContext;
    private readonly IMapper _mapper; 
    
    public UpdateOrderStorage(
        GlazySkinDbContext dbContext,
        IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper; 
    }
    public async Task<OrderDto> UpdateOrder(
        Guid orderId, 
        Guid userId, 
        Guid categoryId, 
        Guid productId, 
        CancellationToken cancellationToken)
    {

        var order = await _dbContext.Orders
            .FirstAsync(o => o.OrederId == orderId, cancellationToken);
        order.UserId = userId;
        order.CategoryId = categoryId;
        order.ProductId = productId;
        await _dbContext.SaveChangesAsync(cancellationToken);
        return _mapper.Map<OrderDto>(order);
    }
}