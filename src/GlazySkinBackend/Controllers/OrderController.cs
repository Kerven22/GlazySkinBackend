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
        var orders = await _send.Send(cancellationToken);
        return Ok(_mapper.Map<IEnumerable<GetOrderResponse>>(orders));
    }

    [HttpGet("{userId:guid}")]
    public async Task<IActionResult> GetOrdersForUser()
    {
        return Ok("Orders for user"); 
    }


    [HttpGet("{orderId:guid}")]
    public async Task<IActionResult> GetOrderForUser(
        Guid orderId,
        CancellationToken cancellationToken)
    {
        var command = new GetOrderQuery(orderId);
        var order = await _send.Send(command, cancellationToken); 
        return Ok(_mapper.Map<OrderDto>(order)); 
    }

    [HttpPost("{userId:guid}")] //create order only authentication users
    public async Task<IActionResult> CreateOrder(
        [FromBody] CreateOrderRequest createOrderRequest,
        CancellationToken cancellationToken)
    {
        var command = new CreateOrderCommand(createOrderRequest.UserId, createOrderRequest.CategoryId,
            createOrderRequest.ProductId, createOrderRequest.CartId);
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
