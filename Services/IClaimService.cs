using Health_Insurance_Claim_Management_System.Models;

namespace Health_Insurance_Claim_Management_System.Services
{
    public interface IClaimService
    {
        Task SubmitClaimAsync(Claim claim);
        Task<List<Claim>> GetAllClaimsAsync();

        Task<List<Claim>> GetAllClaimsWithUserAsync();
        Task<List<Policy>> GetPoliciesByUserIdAsync(string userId);

        Task<bool> CanAdjusterAccessClaimAsync(int claimId);

        Task<List<Claim>> GetClaimsByPolicyHolderAsync(string userId);
        Task<Claim?> GetClaimByIdAsync(int claimId);
        Task<bool> UpdateClaimStatusAsync(int claimId, ClaimStatus newStatus);
        Task<bool> AdjustClaimAmountAsync(int claimId, decimal amount);
        Task<bool> AssignAdjusterAsync(int claimId, string adjusterId);
        Task<bool> HasDocumentsAsync(int claimId);
        Task<List<Document>> GetDocumentsByClaimIdAsync(int claimId);
        Task<List<Claim>> GetAssignedClaimsAsync(string adjusterId);
    }
}
