using Blog.AppConfig.Versions.V1;
using Blog.Model.Identity.Dto.Requests;
using Blog.Model.Identity.Dto.Responses;
using Blog.Services.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;

namespace Blog.Controllers.V1;

[ApiController]
public class AuthController : ControllerBase
{
    private readonly IJwtService _jwtService;
    private readonly IUserService _userSerivce;

    public AuthController(IJwtService jwtService, IUserService userService)
    {
        _jwtService = jwtService;
        _userSerivce = userService;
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

    public async Task<ActionResult<UserResponse>> Register(RegisterUserRequest request)
    {
        var user = await _userSerivce.Register(request);

        return CreatedAtAction(nameof(Register), new { id = user.Id }, user);
    }
}
