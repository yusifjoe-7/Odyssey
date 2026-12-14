using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Odyssey.Application.DOTs.Auth;
using Odyssey.Application.Users.Login;
using Odyssey.Application.Users.Registering;
using Odyssey.Application.Users.Refresh;
using Odyssey.Application.Users.Logout;

namespace Odyssey.Api.Controllers.V1.Auth;

[ApiController]
[Route("/auth")]
public class AuthController : V1BaseController
{
    private readonly ISender _sender;

    public AuthController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok();
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResult>> Login(
        [FromBody] LoginCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(command, cancellationToken);
        return Ok(result);
    }

    [HttpPost("register/customer")]
    public async Task<ActionResult<Guid>> RegisterCustomer(
        [FromForm] RegisterUserRequest request,
        CancellationToken cancellationToken)
    {
        var userId = await RegisterUser(request, "Customer", cancellationToken);
        return Ok(userId);
    }

    [HttpPost("register/owner")]
    public async Task<ActionResult<Guid>> RegisterOwner(
        [FromForm] RegisterUserRequest request,
        CancellationToken cancellationToken)
    {
        var userId = await RegisterUser(request, "Owner", cancellationToken);
        return Ok(userId);
    }

    [HttpPost("register/admin")]
    public async Task<ActionResult<Guid>> RegisterAdmin(
        [FromForm] RegisterUserRequest request,
        CancellationToken cancellationToken)
    {
        var userId = await RegisterUser(request, "Admin", cancellationToken);
        return Ok(userId);
    }

    // There is no public register endpoint for SuperUser: superusers are created
    // only through the admin request flow handled by the SuperUser controller.
    private async Task<Guid> RegisterUser(
        RegisterUserRequest request,
        string role,
        CancellationToken cancellationToken)
    {
        var command = new RegisteringCommand(
            request.FirestName,
            request.SecondName,
            request.UserName,
            request.Email,
            request.Password,
            role,
            request.Image);

        return await _sender.Send(command, cancellationToken);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(
        [FromBody] LogoutCommand command,
        CancellationToken cancellationToken)
    {
        await _sender.Send(command, cancellationToken);
        return Ok();
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<UpdateAccessTokenResult>> Refresh(
        [FromBody] UpdateAccessTokenCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(command, cancellationToken);
        return Ok(result);
    }
}
