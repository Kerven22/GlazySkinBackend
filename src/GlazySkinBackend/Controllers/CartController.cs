using Microsoft.AspNetCore.Mvc;

namespace GlazySkinBackend.Controllers;

[ApiController]
[Route("cart")]
public class CartController:ControllerBase
{
    [HttpGet]  // The User shold be authentication
    public async Task<IActionResult> GetProductsFromCart()
    {
        return Ok("products which user save to cart"); 
    }

    [HttpPost] //The User should be authentication
    public async Task<IActionResult> AddProduct()
    {
        return Ok("Added product to card"); 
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