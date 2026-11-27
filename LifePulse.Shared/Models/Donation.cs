using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace LifePulse.Shared.Models;

[Table("donations")]
public class Donation : BaseModel
{
    [PrimaryKey("donation_id", false)]
    public int DonationId { get; set; }

    [Column("request_id")]
    public int RequestId { get; set; }

    [Column("donor_id")]
    public int DonorId { get; set; }

    [Column("donation_status")]
    public string DonationStatus { get; set; } = "Completed";

    [Column("donated_at")]
    public DateTime DonatedAt { get; set; } = DateTime.UtcNow;
}
