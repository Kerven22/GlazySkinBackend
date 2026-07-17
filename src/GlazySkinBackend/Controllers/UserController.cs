using AutoMapper;
using GlazySkin.Domain.UseCases.User.DeleteUser;
using GlazySkin.Domain.UseCases.User.GetUser;
using GlazySkin.Domain.UseCases.User.GetUsers;
using GlazySkin.Domain.UseCases.User.SignIn;
using GlazySkin.Domain.UseCases.User.SignOn;
using GlazySkin.Domain.UseCases.User.SignOut;
using GlazySkin.Domain.UseCases.User.UpdateUser;
using GlazySkinBackend.Authentication;
using GlazySkinBackend.Models.Requests.ForGet;
using GlazySkinBackend.Models.Requests.ForPost;
using GlazySkinBackend.Models.Requests.ForUpdate;
using GlazySkinBackend.Models.Responses.ForGet;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GlazySkinBackend.Controllers;

[ApiController]
[Route("users")]
public class UserController(IMapper _mapper, ISender _sender):ControllerBase
{
    [HttpPost("signOn")]
    public async Task<IActionResult> SignOn(
        [FromBody] UserSignOnRequest userSignOn,
        CancellationToken cancellationToken)
    {
        var command = _mapper.Map<SignOnCommand>(userSignOn); 
        var result = await _sender.Send(command, cancellationToken);
        return Ok(result); 
    }

    [HttpPost("signIn")]
    public async Task<IActionResult> SignIn(
        [FromBody] SignInRequest signInRequest,
        [FromServices] IAuthTokenStorage authTokenStorage,
        CancellationToken cancellationToken)
    {
        var command = new SignInCommand(signInRequest.Login, signInRequest.Password);
        var (identity, token) = await _sender.Send(command,cancellationToken); 
        authTokenStorage.Store(HttpContext, token);
        return Ok(identity); //TODO should return api identity
    }

    [HttpPost("signOut")]
    public async Task<IActionResult> SignOut(CancellationToken cancellationToken)
    {
         await _sender.Send(new SignOutCommand(), cancellationToken); 
        return Ok("SignOut");     
    }
    
    
    [HttpGet("{userId:guid}")]  //This endpoint only for admin
    public async Task<IActionResult> GetUser(
        Guid userid,
        CancellationToken cancellationToken)
    {
        var command = new GetUserQuery(userid);
        var user = await _sender.Send(command, cancellationToken); 
        return Ok(user); 
    }

    [HttpGet]  //This endpoint only for admin
    public async Task<IActionResult> GetUsers(
        [FromQuery] GetUsersRequest getUsersRequest,
        CancellationToken cancellationToken)
    {
        var query = new GetUsersQuery(getUsersRequest.Skip, getUsersRequest.Take);
        var usersDto = await _sender.Send(query, cancellationToken);
        return Ok(_mapper.Map<IEnumerable<GetUserResponse>>(usersDto)); 
    }

    [HttpPut("{userId:guid}")]  
    public async Task<IActionResult> UpdateUser(
        Guid userId,
        [FromBody] UpdateUserRequest updateUserRequest,
        CancellationToken cancellationToken)
    {
        var command = new UpdateUserCommand(userId, updateUserRequest.FirstName, updateUserRequest.SecondName,
            updateUserRequest.Email, updateUserRequest.Address, updateUserRequest.PhoneNumber, updateUserRequest.Age);
        var userDto = await _sender.Send(command, cancellationToken); 
        return Ok(_mapper.Map<GetUserResponse>(userDto)); 
    }

    [HttpDelete("{userId:guid}")]  
    public async Task<IActionResult> DeleteUser(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var command = new DeleteUserCommand(userId);
        await _sender.Send(command, cancellationToken);
        return NoContent(); 
    }
    
    [HttpPatch]
    public async Task<IActionResult> UpdatePartially()
    {
        return Ok(); 
    }
}