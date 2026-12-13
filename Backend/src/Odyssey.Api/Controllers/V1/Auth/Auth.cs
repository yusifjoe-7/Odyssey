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

    [HttpPost("register")]
    public async Task<ActionResult<Guid>> Register(
        [FromForm] RegisterUserRequest request,
        CancellationToken cancellationToken)
    {
        var command = new RegisteringCommand(
            request.FirestName,
            request.SecondName,
            request.UserName,
            request.Email,
            request.Password,
            RoleToRegister(request),          // Role is inferred from the route/caller context
            request.Image);

        var userId = await _sender.Send(command, cancellationToken);
        return Ok(userId);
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

    private static string RoleToRegister(RegisterUserRequest request)
    {
        // The DTO carries no role; default to Customer. Callers that need
        // Owner/Admin registration should supply the role explicitly.
        return "Customer";
    }
}
