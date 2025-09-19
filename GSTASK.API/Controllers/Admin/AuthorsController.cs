

namespace GSTASK.API.Controllers.Admin;

[Route("api/admin/[controller]")]
[ApiController]
[Authorize(Roles = nameof(Roles.Admin))]

public class AuthorsController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;

    [HttpGet("Filter")]
    public async Task<IActionResult> Filter([FromQuery] UsersFilterRequest request)
    {
        var response = await _mediator.Send(request);
        if (response.error != Error.None)
            return BadRequest(response);
        return Ok(response);
    }

    [HttpGet("Get")]
    public async Task<IActionResult> Get([FromQuery] UsersGetRequest request)
    {
        var response = await _mediator.Send(request);
        if (response.error != Error.None)
            return BadRequest(response);
        return Ok(response);
    }

    [HttpPost("Create")]

    public async Task<IActionResult> Create([FromBody] UserSignUpRequest request)
    {
        var response = await _mediator.Send(request);
        if (response.error != Error.None)
            return BadRequest(response);
        return Created();
    }

    [HttpPut("Update")]

    public async Task<IActionResult> Update([FromBody] UsersUpdateRequest request)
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
