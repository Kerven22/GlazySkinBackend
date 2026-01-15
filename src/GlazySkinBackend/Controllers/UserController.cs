using AutoMapper;
using GlazySkin.Domain.UseCases.User.DeleteUser;
using GlazySkin.Domain.UseCases.User.GetUser;
using GlazySkin.Domain.UseCases.User.GetUsers;
using GlazySkin.Domain.UseCases.User.SignIn;
using GlazySkin.Domain.UseCases.User.SignOn;
using GlazySkin.Domain.UseCases.User.UpdateUser;
using GlazySkinBackend.Authentication;
using GlazySkinBackend.Models.Requests.ForGet;
using GlazySkinBackend.Models.Requests.ForPost;
using GlazySkinBackend.Models.Requests.ForUpdate;
using GlazySkinBackend.Models.Responses.ForGet;
using Microsoft.AspNetCore.Mvc;

namespace GlazySkinBackend.Controllers;

[ApiController]
[Route("users")]
public class UserController(IMapper _mapper):ControllerBase
{
    [HttpPost("signon")]
    public async Task<IActionResult> SignOn(
        [FromBody] UserSignOnRequest userSignOn,
        [FromServices] ISignOnUseCase signOnUseCase,
        CancellationToken cancellationToken)
    {
        var command = _mapper.Map<SignOnCommand>(userSignOn); 
        var result = await signOnUseCase.Execute(command, cancellationToken);
        if (result)
            return Ok(result);
        else
            return BadRequest(result);
    }

    [HttpPost("signin")]
    public async Task<IActionResult> SignIn(
        [FromBody] SignInRequest signInRequest,
        [FromServices] ISignInUseCase signInUseCase,
        [FromServices] IAuthTokenStorage authTokenStorage,
        CancellationToken cancellationToken)
    {
        var command = new SignInCommand(signInRequest.Login, signInRequest.Password);
        var (identity, token) = await signInUseCase.Execute(command,cancellationToken); 
        authTokenStorage.Store(HttpContext, token);
        return Ok(identity); //TODO should return api identity
    }

    [HttpGet("{userId:guid}")]
    public async Task<IActionResult> GetUser(
        Guid userid,
        [FromServices] IGetUserUseCase getUser,
        CancellationToken cancellationToken)
    {
        var command = new GetUserCommand(userid);
        var user = await getUser.Execute(command, cancellationToken); 
        return Ok(user); 
    }

    [HttpGet]
    public async Task<IActionResult> GetUsers(
        [FromQuery] GetUsersRequest getUsersRequest,
        [FromServices] IGetUsersUseCase getUsersUseCase,
        CancellationToken cancellationToken)
    {
        var query = new GetUsersQuery(getUsersRequest.Skip, getUsersRequest.Take);
        var usersDto = await getUsersUseCase.Execute(query, cancellationToken);
        return Ok(_mapper.Map<GetUserRequest>(usersDto)); 
    }

    [HttpPut("{userId:guid}")]
    public async Task<IActionResult> UpdateUser(
        Guid userId,
        [FromBody] UpdateUserRequest updateUserRequest,
        [FromServices] IUpdateUserUseCase updateUser,
        CancellationToken cancellationToken)
    {
        var command = new UpdateUserCommand(userId, updateUserRequest.FirstName, updateUserRequest.SecondName,
            updateUserRequest.Email, updateUserRequest.Address, updateUserRequest.PhoneNumber, updateUserRequest.Age);
        var userDto = await updateUser.Execute(command, cancellationToken); 
        return Ok(_mapper.Map<GetUserResponse>(userDto)); 
    }

    [HttpDelete("{userId:guid}")]
    public async Task<IActionResult> DeleteUser(
        Guid userId,
        [FromServices] IDeleteUserUseCase deleteUserUseCase,
        CancellationToken cancellationToken)
    {
        var command = new DeleteUserCommand(userId);
        await deleteUserUseCase.Execute(command, cancellationToken);
        return NoContent(); 
    }
    
    [HttpPatch]
    public async Task<IActionResult> UpdatePartially()
    {
        return Ok(); 
    }
}