using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LifePulse.DAL;
using LifePulse.Shared.Models;

namespace LifePulse.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BloodRequestsController : ControllerBase
{
    private readonly AppDbContext _db;
    public BloodRequestsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BloodRequest>>> GetAll() =>
        Ok(await _db.BloodRequests.ToListAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<BloodRequest>> GetById(int id)
    {
        var req = await _db.BloodRequests.FindAsync(id);
        return req is null ? NotFound() : Ok(req);
    }

    [HttpPost]
    public async Task<ActionResult<BloodRequest>> Create(BloodRequest request)
    {
        _db.BloodRequests.Add(request);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = request.RequestId }, request);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, BloodRequest updated)
    {
        if (id != updated.RequestId) return BadRequest();
        _db.Entry(updated).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var req = await _db.BloodRequests.FindAsync(id);
        if (req is null) return NotFound();
        _db.BloodRequests.Remove(req);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
