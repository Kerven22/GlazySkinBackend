using AutoMapper;
using GlazySkinBackend.Domain.Models;
using GlazySkin.Domain.UseCases.Order.CreateOrder;
using GlazySkinBackend.Stroage.DbContexts;
using GlazySkinBackend.Stroage.Entities.Models;

namespace GlazySkinBackend.Storage.Storages.OrderStorage;

internal class CreateOrderStorage:ICreateOrderStorage
{
    private readonly GlazySkinDbContext _dbContext;
    private readonly IGuidFactory _guidFactory; 
    private readonly IMomentProvider _momentProvider;
    private readonly IMapper _mapper; 
    
    public CreateOrderStorage(
        GlazySkinDbContext dbContext,
        IGuidFactory guidFactory,
        IMomentProvider momentProvider,
        IMapper mapper)
    {
        _dbContext = dbContext;
        _guidFactory = guidFactory;
        _momentProvider = momentProvider;
        _mapper = mapper; 
    }
    public async Task<OrderDto> CreateOrder(Guid userId, Guid categoryId, Guid productId, Guid cartId, CancellationToken cancellationToken)
    {
        var orderId = _guidFactory.Create;
        var createdMoment = _momentProvider.GetTime; 
        var order = new Order()
        {
            OrederId = orderId,
            UserId = userId,
            CategoryId = categoryId,
            CartId = cartId, 
            ProductId = productId,
            OrderCreatedAt = createdMoment
        };
        await _dbContext.Orders.AddAsync(order, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return _mapper.Map<OrderDto>(order); 
    }
}