using GlazySkin.Domain.UseCases.Cart.AddProductToCart;
using GlazySkin.Domain.UseCases.Cart.DeleteProductFromCart;
using GlazySkin.Domain.UseCases.Cart.DeleteProductsFromCart;
using GlazySkin.Domain.UseCases.Cart.GetProductsFromCart;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GlazySkinBackend.Controllers;

[ApiController]
[Route("carts")]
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

    [HttpPost("{cartId:guid}")] //The User should be authentication
    public async Task<IActionResult> AddProduct(
        Guid cartId,
        [FromQuery] Guid categoryId,
        [FromQuery] Guid productId, 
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

    [HttpDelete("{cartId:guid}/{productId:guid}")]  //The User should be authentication
    public async Task<IActionResult> DeleteProcuct(
        Guid cartId,
        Guid productId,
        CancellationToken cancallationToken)
    {
        await _sender.Send(new DeleteProductFromCartCommand(cartId, productId), cancallationToken); 
        return NoContent();
    }

    [HttpDelete("{cartId:guid}/allProducts")]  //The User should be authentication
    public async Task<IActionResult> DeleteProducts(
        Guid cartId,
        CancellationToken cancellationToken)
    {
        await _sender.Send(new DeleteProductsFromCartCommand(cartId), cancellationToken);
        return NoContent(); 
    }
}