using Blog.AppConfig.Identity;
using Blog.AppConfig.Versions.V1;
using Blog.Model.Identity;
using Blog.Model.Identity.Dto.Requests;
using Blog.Model.Identity.Dto.Responses;
using Blog.Services.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using System.Net.Mime;

namespace Blog.Controllers.V1;

[ApiController]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _service;

    public UsersController(IUserService service)
    {
        _service = service;
    }

    [EnableQuery]
    [HttpGet(RouteNames.User.List)]
    [ProducesResponseType(typeof(IEnumerable<UserResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [Produces(MediaTypeNames.Application.Json)]
    [RightsAuthorize(Rights.User.List)]
    public ActionResult<IEnumerable<UserResponse>> List()
    {
        var users = _service.List();
        return Ok(users);
    }

    [HttpGet(RouteNames.User.GetProfile)]
    [ProducesResponseType(typeof(UserProfileResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Produces(MediaTypeNames.Application.Json)]
    [RightsAuthorize(Rights.User.GetProfile)]
    public ActionResult<UserProfileResponse> GetProfile([FromRoute] Guid id)
    {
        var profile = _service.GetProfile(id);
        return Ok(profile);
    }

    [HttpGet(RouteNames.User.Me)]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Produces(MediaTypeNames.Application.Json)]
    [RightsAuthorize(Rights.User.Me)]
    public ActionResult<UserResponse> Me()
    {
        return Ok(_service.Get(User.GetUserId()));
    }

    [HttpPut(RouteNames.User.Update)]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Produces(MediaTypeNames.Application.Json)]
    [RightsAuthorize(Rights.User.Update)]
    public async Task<ActionResult<UserResponse>> Update([FromRoute] Guid id, [FromBody] UpdateUserRequest request)
    {
        var user = await _service.Update(id, User.GetUserId(), User.IsAdmin(), request);
        return Ok(user);
    }

    [HttpDelete(RouteNames.User.Delete)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Produces(MediaTypeNames.Application.Json)]
    [RightsAuthorize(Rights.User.Delete)]
    public async Task<ActionResult> Delete([FromRoute] Guid id)
    {
        await _service.Delete(id, User.GetUserId(), User.IsAdmin());
        return NoContent();
    }

    [HttpPost(RouteNames.User.Block)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [RightsAuthorize(Rights.User.Block)]
    public async Task<IActionResult> Block([FromRoute] Guid id, [FromBody] BlockUserRequest request)
    {
        await _service.Block(id, User.GetUserId(), request);
        return NoContent();
    }

    [HttpPost(RouteNames.User.Unblock)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [RightsAuthorize(Rights.User.Block)]
    public async Task<IActionResult> Unblock([FromRoute] Guid id)
    {
        await _service.Unblock(id);
        return NoContent();
    }
}
