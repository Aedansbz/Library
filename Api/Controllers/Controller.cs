using Application.Commands;
using Application.Query;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{



    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IMediator _mediator;
        public BooksController(IMediator mediator) => _mediator = mediator;

        [HttpPost]
        public async Task<ActionResult<int>> Add([FromBody] AddBookCommand cmd, CancellationToken ct)
        {
            var id = await _mediator.Send(cmd, ct);
            return Ok(id);
        }

        [HttpPut("{id:int}/title")]
        public async Task<ActionResult> UpdateTitle(int id, [FromBody] string title, CancellationToken ct)
        {
            var ok = await _mediator.Send(new UpdateBookTitleCommand(id, title), ct);
            return ok ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id, CancellationToken ct)
        {
            var ok = await _mediator.Send(new DeleteBookCommand(id), ct);
            return ok ? NoContent() : NotFound();
        }

        [HttpGet("search")]
        public async Task<ActionResult<List<BookDto>>> Search([FromQuery] string title, CancellationToken ct)
        {
            var result = await _mediator.Send(new SearchBooksQuery(title), ct);
            return Ok(result);
        }
    }

}
