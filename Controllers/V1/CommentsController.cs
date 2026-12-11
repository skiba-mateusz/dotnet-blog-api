using Blog.AppConfig.Identity;
using Blog.AppConfig.Versions.V1;
using Blog.Exceptions;
using Blog.Model.Forum;
using Blog.Model.Forum.Dto.Requests;
using Blog.Services.Comments;
using Blog.Services.Posts;
using Blog.Services.Threads;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using System.Net.Mime;

namespace Blog.Controllers.V1;

[ApiController]
[Authorize]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _service;

    public CommentsController(ICommentService service)
    {
        _service = service;
    }

    [EnableQuery]
    [HttpGet(RouteNames.Comment.List)]
    [ProducesResponseType(typeof(IEnumerable<Comment>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [Produces(MediaTypeNames.Application.Json)]
    [RightsAuthorize(Rights.Comment.List)]
    public ActionResult<IEnumerable<Comment>> List([FromRoute] Guid postId)
    {
        var comments = _service.List(postId);
        return Ok(comments);
    }

    [HttpGet(RouteNames.Comment.Get)]
    [ProducesResponseType(typeof(Comment), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Produces(MediaTypeNames.Application.Json)]
    [RightsAuthorize(Rights.Comment.Get)]
    public ActionResult<Comment> Get([FromRoute] Guid id)
    {
        var comment = _service.Get(id);
        return Ok(comment);
    }

    [HttpPost(RouteNames.Comment.Create)]
    [ProducesResponseType(typeof(Comment), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Produces(MediaTypeNames.Application.Json)]
    [RightsAuthorize(Rights.Comment.Create)]
    public async Task<ActionResult<Comment>> Create([FromRoute] Guid postId, [FromBody] CreateCommentRequest request)
    {
        var comment = await _service.Create(postId, User.GetUserId(), request);
        return CreatedAtAction(nameof(Get), new { id = comment.Id }, comment);
    }

    [HttpPut(RouteNames.Comment.Update)]
    [ProducesResponseType(typeof(Comment), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Produces(MediaTypeNames.Application.Json)]
    [RightsAuthorize(Rights.Comment.Update)]
    public async Task<ActionResult<Comment>> Update([FromRoute] Guid id, [FromBody] UpdateCommentRequest request)
    {
        var comment = await _service.Update(id, User.GetUserId(), request);
        return Ok(comment);
    }

    [HttpDelete(RouteNames.Comment.Delete)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [RightsAuthorize(Rights.Comment.Delete)]
    public async Task<ActionResult> Delete([FromRoute] Guid id)
    {
        await _service.Delete(id, User.GetUserId(), User.IsAdmin());
        return NoContent();
    }
}
