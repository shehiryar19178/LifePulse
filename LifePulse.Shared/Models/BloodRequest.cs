using System.Text.Json.Serialization;

namespace LifePulse.Shared.Models;

public class BloodRequest
{
    [JsonPropertyName("request_id")] public int RequestId { get; set; }
    [JsonPropertyName("patient_name")] public string PatientName { get; set; } = "";
    [JsonPropertyName("patient_cnic")] public string PatientCNIC { get; set; } = "";
    [JsonPropertyName("contact_phone")] public string ContactPhone { get; set; } = "";
    [JsonPropertyName("blood_group")] public string BloodGroup { get; set; } = "O+";
    [JsonPropertyName("urgency")] public string Urgency { get; set; } = "Urgent";
    [JsonPropertyName("units_required")] public int UnitsRequired { get; set; } = 1;
    [JsonPropertyName("city")] public string City { get; set; } = "";
    [JsonPropertyName("hospital_name")] public string HospitalName { get; set; } = "";
    [JsonPropertyName("family_donor_name")] public string FamilyDonorName { get; set; } = "";
    [JsonPropertyName("family_donor_phone")] public string FamilyDonorPhone { get; set; } = "";
    [JsonPropertyName("voice_note_base64")] public string? VoiceNoteBase64 { get; set; }
    [JsonPropertyName("status")] public string Status { get; set; } = "Open";
}