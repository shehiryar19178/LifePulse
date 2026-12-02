using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LifePulse.DAL;
using LifePulse.Shared.Models;

namespace LifePulse.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DonorsController : ControllerBase
{
    private readonly AppDbContext _db;
    public DonorsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Donor>>> GetAll() =>
        Ok(await _db.Donors.ToListAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<Donor>> GetById(int id)
    {
        var donor = await _db.Donors.FindAsync(id);
        return donor is null ? NotFound() : Ok(donor);
    }

    [HttpPost]
    public async Task<ActionResult<Donor>> Create(Donor donor)
    {
        if (donor.Age < 18 || donor.Age > 65)
            return BadRequest("Donor age must be between 18 and 65.");

        _db.Donors.Add(donor);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = donor.DonorId }, donor);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Donor updated)
    {
        if (id != updated.DonorId) return BadRequest();
        _db.Entry(updated).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var donor = await _db.Donors.FindAsync(id);
        if (donor is null) return NotFound();
        _db.Donors.Remove(donor);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
