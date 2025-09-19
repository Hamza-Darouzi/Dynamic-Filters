

namespace GSTASK.API.Controllers.Admin;

[Route("api/admin/[controller]")]
[Authorize(Roles = nameof(Roles.Admin))]
[ApiController]
public class ArticleController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpGet("Filter")]
    public async Task<IActionResult> Filter([FromQuery] ArticlesFilterRequest request)
    {
        var response = await _mediator.Send(request);
        if (response.error != Error.None)
            return BadRequest(response);
        return Ok(response);
    }

    [HttpGet("Get")]
    public async Task<IActionResult> Get([FromQuery] ArticlesGetRequest request)
    {
        var response = await _mediator.Send(request);
        if (response.error != Error.None)
            return BadRequest(response);
        return Ok(response);
    }

    [HttpPost("Create")]

    public async Task<IActionResult> Create([FromBody] ArticlesCreateRequest request)
    {
        var response = await _mediator.Send(request);
        if (response.error != Error.None)
            return BadRequest(response);
        return Created();
    }

    [HttpPut("Update")]

    public async Task<IActionResult> Update([FromBody] ArticlesUpdateRequest request)
    {
        var response = await _mediator.Send(request);
        if (response.error != Error.None)
            return BadRequest(response);
        return Ok(response);
    }

    [HttpDelete("Delete")]
    public async Task<IActionResult> Delete([FromQuery] UsersDeleteRequest request)
    {
        var response = await _mediator.Send(request);
        if (response.error != Error.None)
            return BadRequest(response);
        return Ok(response);
    }

}
