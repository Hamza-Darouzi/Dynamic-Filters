

namespace GSTASK.API.Controllers.Admin;

[Route("api/admin/[controller]")]
[Authorize(Roles = nameof(Roles.Admin))]
[ApiController]
public class CommentController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpGet("Filter")]
    public async Task<IActionResult> Filter([FromQuery] CommentsFilterRequest request)
    {
        var response = await _mediator.Send(request);
        if (response.error != Error.None)
            return BadRequest(response);
        return Ok(response);
    }


    [HttpPost("Create")]

    public async Task<IActionResult> Create([FromBody] CommentsCreateRequest request)
    {
        var response = await _mediator.Send(request);
        if (response.error != Error.None)
            return BadRequest(response);
        return Created();
    }

    [HttpPut("Update")]

    public async Task<IActionResult> Update([FromBody] CommentsUpdateRequest request)
    {
        var response = await _mediator.Send(request);
        if (response.error != Error.None)
            return BadRequest(response);
        return Ok(response);
    }

    [HttpDelete("Delete")]
    public async Task<IActionResult> Delete([FromQuery] CommentsDeleteRequest request)
    {
        var response = await _mediator.Send(request);
        if (response.error != Error.None)
            return BadRequest(response);
        return Ok(response);
    }

}
