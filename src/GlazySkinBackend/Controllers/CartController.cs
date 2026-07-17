using GlazySkin.Domain.UseCases.Cart.AddProductToCart;
using GlazySkin.Domain.UseCases.Cart.GetProducts;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GlazySkinBackend.Controllers;

[ApiController]
[Route("cartProduct")]
public class CartController(ISender _sender):ControllerBase
{
    [HttpGet("{cartId:guid}")]  // The User shold be authentication
    public async Task<IActionResult> GetProductsFromCart(
        Guid cartId,
        CancellationToken cancellationToken)
    {
        var products = await _sender.Send(new GetProductsCommand(cartId), cancellationToken); 
        return Ok(products); 
    }

    [HttpPost] //The User should be authentication
    public async Task<IActionResult> AddProduct(
        [FromQuery] Guid categoryId,
        [FromQuery] Guid productId,
        [FromQuery] Guid cartId,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new AddProductToCartCommand(cartId, categoryId, productId), cancellationToken); 
        return Ok(result); 
    }

    [HttpPatch] //The User should be authentication
    public async Task<IActionResult> UpdateCountProduct()
    {
        return Ok("Count product have changed"); 
    }

    [HttpDelete("{productId:guid}")]  //The User should be authentication
    public async Task<IActionResult> DeleteProcuct()
    {
        return Ok("Deletet product with Id:  from card");
    }

    [HttpDelete]  //The User should be authentication
    public async Task<IActionResult> DeleteProducts()
    {
        return Ok("Deleted all product from card"); 
    }
}