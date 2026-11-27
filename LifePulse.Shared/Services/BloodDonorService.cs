using System.Net;
using System.Net.Http.Json;
using LifePulse.Shared.Models;

namespace LifePulse.Shared.Services;

public class BloodDonorService
{
    private readonly HttpClient _http = new();
    private readonly string _url = "https://gbnguztunvefphvfyaur.supabase.co";
    private readonly string _key = "sb_publishable_UWacy1rEAoED2iuRgxQB7Q_pbJ7bnGZ";

    public BloodDonorService()
    {
        _http.DefaultRequestHeaders.Add("apikey", _key);
        _http.DefaultRequestHeaders.Add("Prefer", "return=representation");
    }

    public async Task<List<BloodRequest>> GetRequestsAsync()
    {
        var resp = await _http.GetAsync($"{_url}/rest/v1/blood_requests?select=*&order=request_id.desc");
        if (!resp.IsSuccessStatusCode)
            throw new Exception($"Load Requests Error ({resp.StatusCode}): {await resp.Content.ReadAsStringAsync()}");
        return await resp.Content.ReadFromJsonAsync<List<BloodRequest>>() ?? new();
    }

    public async Task PostRequestAsync(BloodRequest req)
    {
        var payload = new
        {
            patient_name = req.PatientName.Trim(),
            patient_cnic = req.PatientCNIC.Trim(),
            contact_phone = req.ContactPhone.Trim(),
            blood_group = req.BloodGroup,
            urgency = req.Urgency,
            units_required = Math.Max(1, req.UnitsRequired),
            city = req.City.Trim(),
            hospital_name = req.HospitalName.Trim(),
            family_donor_name = string.IsNullOrWhiteSpace(req.FamilyDonorName) ? null : req.FamilyDonorName.Trim(),
            family_donor_phone = string.IsNullOrWhiteSpace(req.FamilyDonorPhone) ? null : req.FamilyDonorPhone.Trim(),
            voice_note_base64 = req.VoiceNoteBase64,
            status = "Open"
        };
        var resp = await _http.PostAsJsonAsync($"{_url}/rest/v1/blood_requests", payload);
        if (!resp.IsSuccessStatusCode)
            throw new Exception($"Save Request Error ({resp.StatusCode}): {await resp.Content.ReadAsStringAsync()}");
    }

    public async Task<string> DonateToRequestAsync(BloodRequest req, Donor donor)
    {
        if (!donor.HealthCleared)
            throw new Exception("Medical Block: Is donor ki health screening clear nahi hai!");

        if (donor.DaysRemaining > 0)
            throw new Exception($"Cooldown Active: Yeh donor abhi {donor.DaysRemaining} din baad dubara blood donate kar sakta hai.");

        // 1. Mark Blood Request as Fulfilled
        var r1 = await _http.PatchAsJsonAsync($"{_url}/rest/v1/blood_requests?request_id=eq.{req.RequestId}", new { status = "Fulfilled" });
        if (!r1.IsSuccessStatusCode)
            throw new Exception($"Request Update Failed: {await r1.Content.ReadAsStringAsync()}");

        // 2. Lock Donor for 90-Day Medical Cooldown
        var r2 = await _http.PatchAsJsonAsync($"{_url}/rest/v1/donors?donor_id=eq.{donor.DonorId}", new
        {
            is_available = false,
            last_donation_date = DateTime.UtcNow
        });
        if (!r2.IsSuccessStatusCode)
            throw new Exception($"Donor Cooldown Update Failed: {await r2.Content.ReadAsStringAsync()}");

        // 3. Log Permanent Donation Record in History Table
        var r3 = await _http.PostAsJsonAsync($"{_url}/rest/v1/donations", new
        {
            request_id = req.RequestId,
            donor_id = donor.DonorId
        });
        if (!r3.IsSuccessStatusCode)
            throw new Exception($"History Log Failed: {await r3.Content.ReadAsStringAsync()}");

        return $"Shukriya {donor.FullName}! Request #{req.RequestId} ({req.PatientName}) ke liye blood donation record ho gayi hai aur 90-day cooldown shuru ho gaya hai.";
    }

    public async Task DeleteRequestAsync(int id)
    {
        var r = await _http.DeleteAsync($"{_url}/rest/v1/blood_requests?request_id=eq.{id}");
        if (!r.IsSuccessStatusCode) throw new Exception(await r.Content.ReadAsStringAsync());
    }

    public async Task<List<Donor>> GetDonorsAsync(string group = "", string city = "")
    {
        var resp = await _http.GetAsync($"{_url}/rest/v1/donors?select=*&order=donor_id.desc");
        if (!resp.IsSuccessStatusCode)
            throw new Exception($"Load Donors Error ({resp.StatusCode}): {await resp.Content.ReadAsStringAsync()}");

        var list = await resp.Content.ReadFromJsonAsync<List<Donor>>() ?? new();

        // Auto-reactivate donors whose 90-day medical cooldown has finished
        foreach (var d in list.Where(x => !x.IsAvailable && x.LastDonationDate.HasValue && x.DaysRemaining == 0))
        {
            d.IsAvailable = true;
            _ = _http.PatchAsJsonAsync($"{_url}/rest/v1/donors?donor_id=eq.{d.DonorId}", new { is_available = true });
        }

        if (!string.IsNullOrWhiteSpace(group))
            list = list.Where(d => d.BloodGroup == group).ToList();

        if (!string.IsNullOrWhiteSpace(city))
            list = list.Where(d => d.City.Contains(city, StringComparison.OrdinalIgnoreCase)).ToList();

        return list;
    }

    public async Task AddDonorAsync(Donor d)
    {
        var payload = new
        {
            full_name = d.FullName.Trim(),
            cnic = d.CNIC.Trim(),
            phone = d.Phone.Trim(),
            blood_group = d.BloodGroup,
            age = d.Age,
            city = d.City.Trim(),
            hospital_name = d.HospitalName.Trim(),
            health_cleared = d.HealthCleared,
            health_notes = d.HealthNotes,
            offer_type = d.OfferType,
            is_available = d.IsAvailable
        };

        var resp = await _http.PostAsJsonAsync($"{_url}/rest/v1/donors", payload);
        if (!resp.IsSuccessStatusCode)
        {
            var err = await resp.Content.ReadAsStringAsync();
            if (resp.StatusCode == HttpStatusCode.Conflict || err.Contains("23505") || err.Contains("idx_donors_cnic_unique"))
                throw new Exception("Duplicate CNIC! Yeh CNIC pehle se Hospital Blood Bank mein registered hai / یہ شناختی کارڈ نمبر پہلے سے رجسٹرڈ ہے۔");

            throw new Exception($"Save Donor Error ({resp.StatusCode}): {err}");
        }
    }

    public async Task ToggleDonorAvailabilityAsync(Donor d)
    {
        d.IsAvailable = !d.IsAvailable;
        var r = await _http.PatchAsJsonAsync($"{_url}/rest/v1/donors?donor_id=eq.{d.DonorId}", new { is_available = d.IsAvailable });
        if (!r.IsSuccessStatusCode) throw new Exception(await r.Content.ReadAsStringAsync());
    }

    public async Task DeleteDonorAsync(int id)
    {
        var r = await _http.DeleteAsync($"{_url}/rest/v1/donors?donor_id=eq.{id}");
        if (!r.IsSuccessStatusCode) throw new Exception(await r.Content.ReadAsStringAsync());
    }

    public async Task<List<Donation>> GetDonationsAsync()
    {
        var resp = await _http.GetAsync($"{_url}/rest/v1/donations?select=*&order=donation_id.desc");
        if (!resp.IsSuccessStatusCode) return new();
        return await resp.Content.ReadFromJsonAsync<List<Donation>>() ?? new();
    }
}