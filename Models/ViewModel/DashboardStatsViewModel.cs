using Health_Insurance_Claim_Management_System.Models;

public class DashboardStatsViewModel
{
    // Existing admin stats
    public int TotalCustomers { get; set; }
    public int ActivePolicies { get; set; }
    public int PendingClaims { get; set; }
    public int OpenTickets { get; set; }

    // For POLICYHOLDER
    public Claim? LatestAdjustedClaim { get; set; }
}
