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

    public Task<OrderDto> UpdateOrder(Guid orderId, Guid userId, Guid categoryId, Guid ProductId, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}