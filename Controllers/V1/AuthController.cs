using Blog.AppConfig.Versions.V1;
using Blog.Model.Identity.Dto.Requests;
using Blog.Model.Identity.Dto.Responses;
using Blog.Services.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Blog.Controllers.V1;

[ApiController]
public class AuthController : ControllerBase
{
    private readonly IJwtService _jwtService;

    public AuthController(IJwtService jwtService)
    {
        _jwtService = jwtService;
    }

    [AllowAnonymous]
    [HttpPost(RouteNames.Auth.Login)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        var token = await _jwtService.Authenticate(request);

        if (token == null)
        {
            return new UnauthorizedResult();
        }

        return token;
    }
}
