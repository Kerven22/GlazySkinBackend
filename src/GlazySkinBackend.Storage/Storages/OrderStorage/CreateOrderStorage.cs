using AutoMapper;
using GlazySkinBackend.Domain.Models;
using GlazySkin.Domain.UseCases.Order.CreateOrder;
using GlazySkinBackend.Stroage.DbContexts;
using GlazySkinBackend.Stroage.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace GlazySkinBackend.Storage.Storages.OrderStorage;

internal class CreateOrderStorage(
    IGuidFactory _guidFactory,
    IMomentProvider _momentProvider,
    IMapper _mapper,
    GlazySkinDbContext _dbContext):ICreateOrderStorage
{
    public async Task<OrderDto> CreateOrder(Guid userId, List<CreateOrderItemCommand> items,  CancellationToken cancellationToken)
    {
        var orderId = _guidFactory.Create;
        var orderItemId = _guidFactory.Create; 
        var order = new Order()
        {
            OrderId = orderId,
            UserId = userId,
            CreatedAt = _momentProvider.GetTime,
            Status = "Pending"
        };
        
        // 1. Собираем ID товаров для запроса цен из БД
        var productIds = items.Select(p => p.ProductId).ToList();

        var products = await _dbContext.Products
            .Where(p => productIds.Contains(p.ProductId))
            .ToDictionaryAsync(p => p.ProductId, p => p.Price, cancellationToken);

        // 2. Итерируемся по элементам запроса (где есть количество!)
        foreach (var itemRequest in items)
        {
            if (!products.TryGetValue(itemRequest.ProductId, out decimal currentPrice))
            {
                throw new Exception($"Товар с ID {itemRequest.ProductId} не найден в базе данных.");
            }

            var orderItem = new OrderItem
            {
                OrderItemId = _guidFactory.Create, // Генерируем НОВЫЙ ID для каждой строчки товара!
                OrderId = orderId,
                ProductId = itemRequest.ProductId,
                Quantity = itemRequest.Quantity, // Теперь это поле доступно!
                Price = currentPrice // Фиксируем цену из БД
            };

            order.Items.Add(orderItem);
        }

        // 3. Сохраняем в базу данных
        await _dbContext.Orders.AddAsync(order, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        // 4. Маппим созданный order в OrderDto и возвращаем
        // Если у вас подключен AutoMapper, это будет выглядеть так:
        return _mapper.Map<OrderDto>(order);
    }
}