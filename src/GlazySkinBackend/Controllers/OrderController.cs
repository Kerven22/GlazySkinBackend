using AutoMapper;
using GlazySkinBackend.Domain.Models;
using GlazySkin.Domain.UseCases.Order;
using GlazySkin.Domain.UseCases.Order.CreateOrder;
using GlazySkin.Domain.UseCases.Order.DeleteOreder;
using GlazySkin.Domain.UseCases.Order.GetOrders;
using GlazySkin.Domain.UseCases.Order.UpdateOrder;
using GlazySkinBackend.Models.Requests.ForDelete;
using GlazySkinBackend.Models.Requests.ForGet;
using GlazySkinBackend.Models.Requests.ForPost;
using GlazySkinBackend.Models.Requests.ForUpdate;
using GlazySkinBackend.Models.Responses.ForGet;
using Microsoft.AspNetCore.Mvc;

namespace GlazySkinBackend.Controllers;

[ApiController]
[Route("orders")]
public class OrderController(IMapper _mapper):ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetOrders(
        [FromServices] IGetOrdersUseCase getOrdersUseCase,
        CancellationToken cancellationToken)
    {
        var orders = await getOrdersUseCase.Execute(cancellationToken);
        return Ok(_mapper.Map<GetOrderResponse>(orders));
    }

    [HttpGet("{orderid:guid}")]
    public async Task<IActionResult> GetOrder(
        [FromBody]GetOrderRequest getOrderRequest,
        [FromServices] IGetOrderUseCase getOrderUseCase,
        CancellationToken cancellationToken)
    {
        var command = new GetOrderQuery(getOrderRequest.OrderId, getOrderRequest.UserId);
        var order = await getOrderUseCase.Execute(command, cancellationToken); 
        return Ok(_mapper.Map<OrderDto>(order)); 
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder(
        [FromBody] CreateOrderRequest createOrderRequest,
        [FromServices] ICreateOrderUseCase orderUseCase,
        CancellationToken cancellationToken)
    {
        var command = new CreateOrderCommand(createOrderRequest.UserId, createOrderRequest.CategoryId,
            createOrderRequest.ProductId);
        var productDto = await orderUseCase.Execute(command, cancellationToken);  
        return Ok(_mapper.Map<GetOrderResponse>(productDto)); 
    }

    [HttpPut("{orderId:guid}")]
    public async Task<IActionResult> UpdateOrder(
        Guid orderId, 
        [FromBody] UpdateOrderRequest updateOrderRequest,
        [FromServices] IUpdateOrderUseCase updateOrderUseCase,
        CancellationToken cancellationToken)
    {
        var command = new UpdateOrderCommand(orderId, updateOrderRequest.UserId, updateOrderRequest.CategoryId,
            updateOrderRequest.ProductId);
        var orderDto = await updateOrderUseCase.Execute(command, cancellationToken);
        return Ok(_mapper.Map<GetOrderResponse>(orderDto));
    }

    [HttpDelete("{orderId:guid}")]
    public async Task<IActionResult> DeleteOrder(
        Guid orderId,
        [FromBody] DeleteOrderRequest deleteOrderRequest,
        [FromServices] IDeleteOrderUseCase deleteOrderUseCase,
        CancellationToken cancellationToken)
    {
        var command = new DeleteOrderCommand(orderId, deleteOrderRequest.UserId);
        await deleteOrderUseCase.Execute(command, cancellationToken);
        return NoContent();
    }
    
    [HttpPatch]
    public async Task<IActionResult> UpdatePartiallyOrder()
    {
        return Ok(); 
    }

}
