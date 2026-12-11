using Blog.AppConfig.Identity;
using Blog.AppConfig.Versions.V1;
using Blog.Exceptions;
using Blog.Model.Forum;
using Blog.Model.Forum.Dto.Requests;
using Blog.Services.Posts;
using Blog.Services.Threads;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using System.Net.Mime;

namespace Blog.Controllers.V1;

[ApiController]
[Authorize]
public class PostsController : ControllerBase
{
    private readonly IPostService _service;

    public PostsController(IPostService service)
    {
        _service = service;
    }

    [EnableQuery]
    [HttpGet(RouteNames.Post.List)]
    [ProducesResponseType(typeof(IEnumerable<Post>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [Produces(MediaTypeNames.Application.Json)]
    [RightsAuthorize(Rights.Post.List)]
    public ActionResult<IEnumerable<Post>> List([FromRoute] Guid threadId)
    {
        var posts = _service.List(threadId);
        return Ok(posts);
    }

    [HttpGet(RouteNames.Post.Get)]
    [ProducesResponseType(typeof(Post), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Produces(MediaTypeNames.Application.Json)]
    [RightsAuthorize(Rights.Post.Get)]
    public ActionResult<Post> Get([FromRoute] Guid id)
    {
        var post = _service.Get(id);
        return Ok(post);
    }

    [HttpPost(RouteNames.Post.Create)]
    [ProducesResponseType(typeof(Post), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Produces(MediaTypeNames.Application.Json)]
    [RightsAuthorize(Rights.Post.Create)]
    public async Task<ActionResult<Post>> Create([FromRoute] Guid threadId, [FromBody] CreatePostRequest request)
    {
        var post = await _service.Create(threadId, User.GetUserId(), request);
        return CreatedAtAction(nameof(Get), new { id = post.Id }, post);
    }

    [HttpPut(RouteNames.Post.Update)]
    [ProducesResponseType(typeof(Post), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Produces(MediaTypeNames.Application.Json)]
    [RightsAuthorize(Rights.Post.Update)]
    public async Task<ActionResult<Post>> Update([FromRoute] Guid id, [FromBody] UpdatePostRequest request)
    {
        var post = await _service.Update(id, User.GetUserId(), request);
        return Ok(post);
    }

    [HttpDelete(RouteNames.Post.Delete)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [RightsAuthorize(Rights.Post.Delete)]
    public async Task<ActionResult> Delete([FromRoute] Guid id)
    {
        await _service.Delete(id, User.GetUserId(), User.IsAdmin());
        return NoContent();
    }

    [HttpPost(RouteNames.Post.Restore)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [RightsAuthorize(Rights.Post.Restore)]
    public async Task<IActionResult> Restore([FromRoute] Guid id)
    {
        await _service.Restore(id);
        return NoContent();
    }
}
