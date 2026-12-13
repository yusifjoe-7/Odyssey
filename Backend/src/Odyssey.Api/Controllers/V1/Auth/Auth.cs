using Microsoft.AspNetCore.Mvc;

namespace Odyssey.Api.Controllers.V1.Auth;

[ApiController]
[Route("/auth")]
public class AuthController : V1BaseController
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok();
    }
}
