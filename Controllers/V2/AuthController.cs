using Blog.AppConfig.Versions.V2;
using Blog.Model.Identity.Dto.Requests;
using Blog.Model.Identity.Dto.Responses;
using Blog.Model.V2.Identity.Dto.Requests;
using Blog.Services.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;

namespace Blog.Controllers.V2;

[ApiController]
public class AuthController : ControllerBase
{
    private readonly IUserService _userSerivce;
    private readonly IJwtService _jwtService;

    public AuthController(IUserService userService, IJwtService jwtService)
    {
        _userSerivce = userService;
        _jwtService = jwtService;
    }

    [AllowAnonymous]
    [HttpPost(RouteNames.Auth.Login)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [Produces(MediaTypeNames.Application.Json)]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        var token = await _jwtService.Authenticate(request);

        if (token == null)
        {
            return new UnauthorizedResult();
        }

        return Ok(token);
    }

    [AllowAnonymous]
    [HttpPost(RouteNames.Auth.Register)]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [Produces(MediaTypeNames.Application.Json)]
    public async Task<ActionResult<UserResponse>> Register(RegisterUserRequestV2 request)
    {
        var user = await _userSerivce.Register(request);

        return CreatedAtAction(nameof(Register), new { id = user.Id }, user);
    }
}
