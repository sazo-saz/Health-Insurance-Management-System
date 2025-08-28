using Health_Insurance_Claim_Management_System.Models;

namespace Health_Insurance_Claim_Management_System.Services
{
    public interface IPolicyService
    {
        Task<List<Policy>> GetAllPoliciesAsync();
        Task<List<Policy>> GetPoliciesByUserIdAsync(string userId);

        

        Task<Policy?> GetPolicyByIdAsync(string id);
        Task AddPolicyAsync(Policy policy);
        Task UpdatePolicyAsync(Policy policy);
        Task<bool> DeletePolicyAsync(string policyId);

        string GeneratePolicyId();
    }
}
