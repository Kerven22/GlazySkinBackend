using AutoMapper;
using GlazySkin.Domain.UseCases.Category.Order.GetOrdersByDate;
using GlazySkin.Domain.UseCases.Category.Order.GetOrdersByPeriod;
using GlazySkin.Domain.UseCases.Category.Order.GetOrdersByUser;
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
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GlazySkinBackend.Controllers;

[ApiController]
[Route("orders")]
public class OrderController(IMapper _mapper, ISender _send):ControllerBase
{
    [HttpGet]  //This endpoint only for admin
    public async Task<IActionResult> GetOrders(
        CancellationToken cancellationToken)
    {
        var orders = await _send.Send(new GetOrdersCommand(),cancellationToken);
        return Ok(_mapper.Map<IEnumerable<GetOrderResponse>>(orders));
    }

    [HttpGet("{userId:guid}")]
    public async Task<IActionResult> GetOrdersForUser(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var orders = await _send.Send(new GetOrdersByUserQuery(userId), cancellationToken); 
        return Ok(orders); 
    }

    [HttpGet("ByDate")]
    public async Task<IActionResult> GetOrdersByDate(DateTime dateTime, CancellationToken cancellationToken)
    {
        var orders = await _send.Send(new GetOrdersByDateQuery(dateTime), cancellationToken);
        return Ok(orders); 
    }

    [HttpGet("ByPeriod")]
    public async Task<IActionResult> GetOrdersByPeriod(DateTime start, DateTime end,
        CancellationToken cancellationToken)
    {
        var orders = await _send.Send(new GetOrdersByPeriodQuery(start, end), cancellationToken);
        return Ok(orders); 
    }


    [HttpGet("{userId:guid}/{orderId}")]
    public async Task<IActionResult> GetOrderForUser(
        Guid orderId,
        Guid userId,
        CancellationToken cancellationToken)
    {
        var command = new GetOrderQuery(userId, orderId);
        var order = await _send.Send(command, cancellationToken); 
        return Ok(_mapper.Map<OrderDto>(order)); 
    }

    [HttpPost("{userId:guid}")] //create order only authentication users
    public async Task<IActionResult> CreateOrder(
        Guid userId,
        [FromBody] List<CreateOrderRequest> createOrderRequest,
        CancellationToken cancellationToken)
    {
        var createOrderItemDtos = _mapper.Map<List<CreateOrderItemCommand>>(createOrderRequest); 
        var command = new CreateOrderCommand(userId,createOrderItemDtos);
        var productDto = await _send.Send(command, cancellationToken);  
        return Ok(_mapper.Map<GetOrderResponse>(productDto)); 
    }

    [HttpPut("{orderId:guid}")] // update order only admin
    public async Task<IActionResult> UpdateOrder(
        Guid orderId, 
        [FromBody] UpdateOrderRequest updateOrderRequest,
        CancellationToken cancellationToken)
    {
        var command = new UpdateOrderCommand(orderId, updateOrderRequest.UserId, updateOrderRequest.CategoryId,
            updateOrderRequest.ProductId);
        var orderDto = await _send.Send(command, cancellationToken);
        return Ok(_mapper.Map<GetOrderResponse>(orderDto));
    }

    [HttpDelete("{orderId:guid}")]  // The user can delete the order after the admin approves it
    public async Task<IActionResult> DeleteOrder(
        Guid orderId,
        CancellationToken cancellationToken)
    {
        var command = new DeleteOrderCommand(orderId);
        await _send.Send(command, cancellationToken);
        return NoContent();
    }
    
    [HttpPatch] // The authentication user can update 
    public async Task<IActionResult> UpdatePartiallyOrder()
    {
        return Ok(); 
    }

}
