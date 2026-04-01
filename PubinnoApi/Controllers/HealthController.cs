using Microsoft.AspNetCore.Mvc;
using PubinnoApi.Data;

namespace PubinnoApi.Controllers;

[ApiController]
[Route("health")]
public class HealthController : ControllerBase
{
	private readonly AppDbContext _db;

	public HealthController(AppDbContext db)
	{
		_db = db;
	}

	[HttpGet]
	public IActionResult Get()
	{
		try
		{
			using var conn = _db.CreateConnection();
			conn.Open();

			return Ok(new { status = "ok", db = "ok" });
		}
		catch(Exception ex)
		{
			return StatusCode(500, new { status = "fail", db = "fail",error = ex.Message  });
		}
	}
}