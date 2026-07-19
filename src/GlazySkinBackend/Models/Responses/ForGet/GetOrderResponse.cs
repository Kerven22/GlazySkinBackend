using GlazySkin.Domain.Models;

namespace GlazySkinBackend.Models.Responses.ForGet;

public class GetOrderResponse
{
    public Guid OrderId { get; set; }
    public Guid UserId { get; set; }
    public DateTimeOffset OrderCreatedAt { get; set; }
      
    public List<OrderItemDto> Items { get; set; }
    
    // Можно автоматически считать общую сумму заказа прямо при маппинге
    public decimal TotalPrice { get; set; }
}