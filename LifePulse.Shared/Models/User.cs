using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace LifePulse.Shared.Models;

[Table("users")]
public class User : BaseModel
{
    [PrimaryKey("user_id", false)]
    public int UserId { get; set; }

    [Column("full_name")]
    public string FullName { get; set; } = string.Empty;

    [Column("email")]
    public string Email { get; set; } = string.Empty;

    [Column("phone")]
    public string Phone { get; set; } = string.Empty;

    [Column("role")]
    public string Role { get; set; } = "Donor";
}
