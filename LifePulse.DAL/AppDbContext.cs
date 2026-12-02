using Microsoft.EntityFrameworkCore;
using LifePulse.Shared.Models;

namespace LifePulse.DAL;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Donor> Donors { get; set; }
    public DbSet<BloodRequest> BloodRequests { get; set; }
    public DbSet<Donation> Donations { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Ignore Supabase Postgrest BaseModel properties so EF Core doesn't try to map them
        modelBuilder.Ignore<Func<CancellationToken, Task<string>>>();

        modelBuilder.Entity<Donor>(entity =>
        {
            entity.ToTable("donors");
            entity.HasKey(e => e.DonorId);
            entity.Property(e => e.DonorId).HasColumnName("donor_id");
            entity.Property(e => e.FullName).HasColumnName("full_name");
            entity.Property(e => e.CNIC).HasColumnName("cnic");
            entity.Property(e => e.Phone).HasColumnName("phone");
            entity.Property(e => e.BloodGroup).HasColumnName("blood_group");
            entity.Property(e => e.Age).HasColumnName("age");
            entity.Property(e => e.City).HasColumnName("city");
            entity.Property(e => e.HospitalName).HasColumnName("hospital_name");
            entity.Property(e => e.HealthCleared).HasColumnName("health_cleared");
            entity.Property(e => e.HealthNotes).HasColumnName("health_notes");
            entity.Property(e => e.OfferType).HasColumnName("offer_type");
            entity.Property(e => e.IsAvailable).HasColumnName("is_available");
            entity.Property(e => e.LastDonationDate).HasColumnName("last_donation_date");
            entity.Ignore(e => e.DaysRemaining);
            entity.Ignore("BaseUrl");
            entity.Ignore("RequestClientOptions");
            entity.Ignore("GetHeaders");
            entity.Ignore("TableName");
            entity.Ignore("PrimaryKey");
        });

        modelBuilder.Entity<BloodRequest>(entity =>
        {
            entity.ToTable("blood_requests");
            entity.HasKey(e => e.RequestId);
            entity.Property(e => e.RequestId).HasColumnName("request_id");
            entity.Property(e => e.PatientName).HasColumnName("patient_name");
            entity.Property(e => e.PatientCNIC).HasColumnName("patient_cnic");
            entity.Property(e => e.ContactPhone).HasColumnName("contact_phone");
            entity.Property(e => e.BloodGroup).HasColumnName("blood_group");
            entity.Property(e => e.Urgency).HasColumnName("urgency");
            entity.Property(e => e.UnitsRequired).HasColumnName("units_required");
            entity.Property(e => e.City).HasColumnName("city");
            entity.Property(e => e.HospitalName).HasColumnName("hospital_name");
            entity.Property(e => e.FamilyDonorName).HasColumnName("family_donor_name");
            entity.Property(e => e.FamilyDonorPhone).HasColumnName("family_donor_phone");
            entity.Property(e => e.VoiceNoteBase64).HasColumnName("voice_note_base64");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Ignore("BaseUrl");
            entity.Ignore("RequestClientOptions");
            entity.Ignore("GetHeaders");
            entity.Ignore("TableName");
            entity.Ignore("PrimaryKey");
        });

        modelBuilder.Entity<Donation>(entity =>
        {
            entity.ToTable("donations");
            entity.HasKey(e => e.DonationId);
            entity.Property(e => e.DonationId).HasColumnName("donation_id");
            entity.Property(e => e.RequestId).HasColumnName("request_id");
            entity.Property(e => e.DonorId).HasColumnName("donor_id");
            entity.Property(e => e.DonatedAt).HasColumnName("donated_at");
            entity.Ignore("BaseUrl");
            entity.Ignore("RequestClientOptions");
            entity.Ignore("GetHeaders");
            entity.Ignore("TableName");
            entity.Ignore("PrimaryKey");
        });
    }
}
