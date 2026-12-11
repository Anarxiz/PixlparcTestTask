
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PixlparcTestTask.Api.Contracts;
using PixlparcTestTask.Api.Extensions;
using PixlparcTestTask.Api.Services;

namespace PixlparcTestTask.Api.Controllers;

[ApiController]
[Route("")]
public class RegistrationController : ControllerBase
{
    private readonly RegistrationService _service;

    public RegistrationController(RegistrationService service)
    {
        _service = service;
    }

    [HttpGet()]
    public async Task<IActionResult> GetPage()
    {
        return Ok();
    }

    [HttpPost("request-code")]
    [EnableRateLimiting(RateLimitingExtensions.EmailRequestPolicy)]
    public async Task<IActionResult> RequestCode(
        [FromBody] RequestCodeRequest request,
        CancellationToken ct)
    {
        await _service.RequestCodeAsync(request.Email, ct);

        return Accepted();
    }

    [HttpPost("verify-code")]
    [EnableRateLimiting(RateLimitingExtensions.CodeVerifyPolicy)]
    public async Task<IActionResult> VerifyCode(
        [FromBody] VerifyCodeRequest request,
        CancellationToken ct)
    {
        bool isVerified = await _service.VerifyCodeAsync(request.Email, request.Code, ct);

        if (!isVerified)
        {
            return BadRequest(new { Code = "invalid_or_expired_code" });
        }

        return Ok(new { Message = "Email успешно подтверждён." });
    }

}
