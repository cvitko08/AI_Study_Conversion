using Microsoft.AspNetCore.Identity;

namespace BRS_API.Data;

public class BrsUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public int? CustomerId { get; set; }
    public bool Active { get; set; } = true;
    public string? PartnerToken { get; set; }
    public int SkinId { get; set; }
    public DateTime CreateDate { get; set; } = DateTime.UtcNow;
    public DateTime? MadeInactive { get; set; }

    // Permission flags
    public bool CanEditAddresses { get; set; }
    public bool CanEditProfile { get; set; }
    public bool CanGenerateReports { get; set; }
    public bool CanReorderInventory { get; set; }
    public bool CanSubmitOrders { get; set; }
    public bool CanViewInventoryActivity { get; set; }
    public bool CanViewOrderSummary { get; set; }

    // Legacy ID for backward compatibility with existing tables
    public int LegacyUserId { get; set; }

    public string FullName => $"{FirstName} {LastName}";
}
