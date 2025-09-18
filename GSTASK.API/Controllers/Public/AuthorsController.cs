

namespace GSTASK.API.Controllers.Public;

[Route("api/public/[controller]")]
[Authorize(nameof(User))]
[ApiController]
[AllowAnonymous]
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

   

}
