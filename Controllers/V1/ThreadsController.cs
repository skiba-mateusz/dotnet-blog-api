using Blog.AppConfig.Versions.V1;
using Blog.Model.Forum.Dto;
using Blog.Services.Threads;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;

namespace Blog.Controllers.V1
{
    [ApiController]
    public class ThreadsController : ControllerBase
    {
        private readonly IThreadService _service;

        public ThreadsController(IThreadService service)
        {
            _service = service;
        }

        [HttpGet(RouteNames.Thread.List)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(IEnumerable<Thread>), StatusCodes.Status200OK)]
        [Produces(MediaTypeNames.Application.Json)]
        public ActionResult<IEnumerable<Thread>> GetAll()
        {
            var threads = _service.List();
            return Ok(threads);
        }

        [HttpGet(RouteNames.Thread.Get)]
        [ProducesResponseType(typeof(IEnumerable<Thread>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [Produces(MediaTypeNames.Application.Json)]
        public ActionResult<Thread> Get([FromRoute] Guid id)
        {
            var thread = _service.Get(id);
            return Ok(thread);
        }

        [HttpPost(RouteNames.Thread.Create)]
        [ProducesResponseType(typeof(Thread), StatusCodes.Status201Created)]
        [Produces(MediaTypeNames.Application.Json)]
        public async Task<ActionResult<Thread>> Create([FromBody] CreateThreadRequest request)
        {
            var client = await _service.Create(request);
            return CreatedAtAction(nameof(Get), new { id = client.Id }, client);
        }
    }
}
