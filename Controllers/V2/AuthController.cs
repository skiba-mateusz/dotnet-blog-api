using Blog.AppConfig.Versions.V2;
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

    public AuthController(IUserService userService)
    {
        _userSerivce = userService;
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
