using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LifePulse.DAL;
using LifePulse.Shared.Models;

namespace LifePulse.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DonationsController : ControllerBase
{
    private readonly AppDbContext _db;
    public DonationsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Donation>>> GetAll() =>
        Ok(await _db.Donations.ToListAsync());

    [HttpPost]
    public async Task<ActionResult<Donation>> RecordDonation(Donation donation)
    {
        using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            var donor = await _db.Donors.FindAsync(donation.DonorId);
            var request = await _db.BloodRequests.FindAsync(donation.RequestId);

            if (donor is null || request is null)
                return NotFound("Donor or Blood Request not found.");

            if (!donor.IsAvailable)
                return Conflict("Donor is currently in 90-day recovery cooldown.");

            donation.DonatedAt = DateTime.UtcNow;
            _db.Donations.Add(donation);

            donor.IsAvailable = false;
            donor.LastDonationDate = DateTime.UtcNow;
            request.Status = "Fulfilled";

            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            return CreatedAtAction(nameof(GetAll), new { id = donation.DonationId }, donation);
        }
        catch
        {
            await tx.RollbackAsync();
            return StatusCode(500, "Transaction failed and rolled back.");
        }
    }
}
