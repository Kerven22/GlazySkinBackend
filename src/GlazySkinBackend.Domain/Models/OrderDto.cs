using GlazySkin.Domain.Models;

namespace GlazySkinBackend.Domain.Models;

public class OrderDto
{
      public Guid OrderId { get; set; }
      public Guid UserId { get; set; }
      public DateTimeOffset OrderCreatedAt { get; set; }
      
      public List<OrderItemDto> Items { get; set; }
    
      // Можно автоматически считать общую сумму заказа прямо при маппинге
      public decimal TotalPrice => Items?.Sum(x => x.Price * x.Quantity) ?? 0;
}