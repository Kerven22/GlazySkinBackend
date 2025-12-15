using GlazySkin.Domain.UseCases.User.SignOn;
using GlazySkinBackend.Models.Requests;
using Microsoft.AspNetCore.Mvc;

namespace GlazySkinBackend.Controllers;

[ApiController]
[Route("users")]
public class UserController:ControllerBase
{
    [HttpPost("signon")]
    public async Task<IActionResult> SignOn(
        [FromBody] UserSignOnRequest userSignOn,
        [FromServices] ISignOnUseCase signOnUseCase,
        CancellationToken cancellationToken)
    {
        var command = new SignOnCommand(
            userSignOn.Login,
            userSignOn.Password,
            userSignOn.FirstName,
            userSignOn.SecondName,
            userSignOn.Phone,
            userSignOn.Email,
            userSignOn.Age);

        var result = await signOnUseCase.Execute(command, cancellationToken);
        return Ok(result);
    }
}