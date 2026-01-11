using ImarRuhsatTakip.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class LogController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public LogController(ApplicationDbContext db) => _db = db;

    [HttpGet]
    public IActionResult GetLogs()
    {
        var logs = _db.Loglar
            .OrderByDescending(l => l.Tarih)
            .Take(100)
            .ToList();
        return Ok(logs);
    }
}