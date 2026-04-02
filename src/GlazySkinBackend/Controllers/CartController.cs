using Microsoft.AspNetCore.Mvc;

namespace GlazySkinBackend.Controllers;

[ApiController]
[Route("cart")]
public class CartController:ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetProductsFromCart()
    {
        return Ok("products which user save to cart"); 
    }
}