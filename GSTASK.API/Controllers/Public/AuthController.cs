

namespace GSTASK.API.Controllers.Public;

[Route("api/public/[controller]")]
[ApiController]
[AllowAnonymous]
public class AuthController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;


    [HttpPost("Login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var result = await _mediator.Send(request);
        if (result.data is null)
            return BadRequest(result);
        return Ok(result);
    }

    [HttpPost("SignUp")]

    public async Task<IActionResult> SignUp([FromBody] UserSignUpRequest request)
    {
        var response = await _mediator.Send(request);
        if (response.error != Error.None)
            return BadRequest(response);
        return Created();
    }
    [HttpPost("ForgetPassword")]
    public async Task<IActionResult> ForgetPassword([FromBody] ForgetPasswordRequest request)
    {
        var result = await _mediator.Send(request);
        if (result.data is false)
            return BadRequest(result);
        return Ok(result);
    }

    [HttpPut("ConfirmEmail")]
    public async Task<IActionResult> ConfirmPassword([FromBody] ConfirmEmailRequest request)
    {
        var result = await _mediator.Send(request);
        if (result.data is false)
            return BadRequest(result);
        return Ok(result);
    }

    [HttpPost("ConfirmationCode")]
    public async Task<IActionResult> ConfirmPassword([FromBody] ConfirmationCodeRequest request)
    {
        var result = await _mediator.Send(request);
        if (result.data is false)
            return BadRequest(result);
        return Ok(result);
    }

    [HttpPut("ResetPassword")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        var result = await _mediator.Send(request);
        if (result.data is false)
            return BadRequest(result);
        return Ok(result);
    }
    [HttpPut("ResetKnownPassword")]
    [Authorize(Roles = nameof(Roles.User))]
    public async Task<IActionResult> ResetKnownPassword([FromBody] ResetKnownPasswordRequest request)
    {
        var result = await _mediator.Send(request);
        if (result.data is false)
            return BadRequest(result);
        return Ok(result);
    }
    [HttpPost("Refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequest request)
    {
        var result = await _mediator.Send(request);
        if (result.data is false)
            return BadRequest(result);
        return Ok(result);
    }
}
