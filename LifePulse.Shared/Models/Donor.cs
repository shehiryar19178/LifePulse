using System.Text.Json.Serialization;

namespace LifePulse.Shared.Models;

public class Donor
{
    [JsonPropertyName("donor_id")] public int DonorId { get; set; }
    [JsonPropertyName("full_name")] public string FullName { get; set; } = "";
    [JsonPropertyName("cnic")] public string CNIC { get; set; } = "";
    [JsonPropertyName("phone")] public string Phone { get; set; } = "";
    [JsonPropertyName("blood_group")] public string BloodGroup { get; set; } = "O+";
    [JsonPropertyName("age")] public int Age { get; set; } = 25;
    [JsonPropertyName("city")] public string City { get; set; } = "";
    [JsonPropertyName("hospital_name")] public string HospitalName { get; set; } = "";
    [JsonPropertyName("health_cleared")] public bool HealthCleared { get; set; } = true;
    [JsonPropertyName("health_notes")] public string HealthNotes { get; set; } = "Medically Fit";
    [JsonPropertyName("offer_type")] public string OfferType { get; set; } = "Voluntary Hospital Donation";
    [JsonPropertyName("is_available")] public bool IsAvailable { get; set; } = true;
    [JsonPropertyName("last_donation_date")] public DateTime? LastDonationDate { get; set; }

    [JsonIgnore]
    public int DaysRemaining => LastDonationDate.HasValue
        ? Math.Max(0, 90 - (int)(DateTime.UtcNow - LastDonationDate.Value).TotalDays)
        : 0;
}
