using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductPortal.Data;

namespace ProductPortal.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AuditController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public AuditController(ApplicationDbContext db) => _db = db;

    // GET /api/audit?from=2022-06-01&to=2022-06-30
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        var q = _db.ProductAudits.AsNoTracking().AsQueryable();
        if (from.HasValue) q = q.Where(a => a.PerformedAtUtc >= from.Value);
        if (to.HasValue) q = q.Where(a => a.PerformedAtUtc <= to.Value);
        var data = await q
            .OrderByDescending(a => a.PerformedAtUtc)
            .ToListAsync();
        return Ok(data);
    }
}
