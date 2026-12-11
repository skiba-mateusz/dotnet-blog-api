using Blog.AppConfig.Identity;
using Blog.AppConfig.Versions.V1;
using Blog.Exceptions;
using Blog.Model.Forum.Dto.Requests;
using Blog.Services.Threads;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using System.Net.Mime;
using Thread = Blog.Model.Forum.Thread;

namespace Blog.Controllers.V1;

[ApiController]
[Authorize]
public class ThreadsController : ControllerBase
{
    private readonly IThreadService _service;

    public ThreadsController(IThreadService service)
    {
        _service = service;
    }

    [EnableQuery]
    [HttpGet(RouteNames.Thread.List)]
    [ProducesResponseType(typeof(IEnumerable<Thread>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [Produces(MediaTypeNames.Application.Json)]
    [RightsAuthorize(Rights.Thread.List)]
    public ActionResult<IEnumerable<Thread>> List()
    {
        var threads = _service.List();
        return Ok(threads);
    }

    [HttpGet(RouteNames.Thread.Get)]
    [ProducesResponseType(typeof(Thread), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Produces(MediaTypeNames.Application.Json)]
    [RightsAuthorize(Rights.Thread.Get)]
    public ActionResult<Thread> Get([FromRoute] Guid id)
    {
        var thread = _service.Get(id);
        return Ok(thread);
    }

    [HttpPost(RouteNames.Thread.Create)]
    [ProducesResponseType(typeof(Thread), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [Produces(MediaTypeNames.Application.Json)]
    [RightsAuthorize(Rights.Thread.Create)]
    public async Task<ActionResult<Thread>> Create([FromBody] CreateThreadRequest request)
    {
        var thread = await _service.Create(User.GetUserId(), request);
        return CreatedAtAction(nameof(Get), new { id = thread.Id }, thread);
    }

    [HttpPut(RouteNames.Thread.Update)]
    [ProducesResponseType(typeof(Thread), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [Produces(MediaTypeNames.Application.Json)]
    [RightsAuthorize(Rights.Thread.Update)]
    public async Task<ActionResult<Thread>> Update([FromRoute] Guid id, [FromBody] UpdateThreadRequest request)
    {
        var thread = await _service.Update(id, User.GetUserId(), request);
        return Ok(thread);
    }

    [HttpDelete(RouteNames.Thread.Delete)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [RightsAuthorize(Rights.Thread.Delete)]
    public async Task<ActionResult> Delete([FromRoute] Guid id)
    {
        await _service.Delete(id, User.GetUserId(), User.IsAdmin());
        return NoContent();
    }
}
