using Microsoft.AspNetCore.Mvc;
using PubinnoApi.Models.Requests;
using PubinnoApi.Services.Interfaces;
using PubinnoApi.Validators;

namespace PubinnoApi.Controllers;

[ApiController]
[Route("v1")]
public class PoursController : ControllerBase
{
    private readonly IPourService _service;

    public PoursController(IPourService service)
    {
        _service = service;
    }

    [HttpPost("pours")]
    public async Task<IActionResult> Create(CreatePourRequest req)
    {
        if (!CreatePourValidator.Validate(req, out var error))
            return BadRequest(error);

        var created = await _service.CreatePourAsync(req);

        if (!created)
            return Ok(new { status = "duplicate", message = "eventId already exists" });

        return Ok(new { status = "ok" });
    }

    [HttpGet("taps/{deviceId}/summary")]
    public async Task<IActionResult> Summary(string deviceId, DateTime from, DateTime to)
    {
        var result = await _service.GetSummaryAsync(deviceId, from, to);
        return Ok(result);
    }
}