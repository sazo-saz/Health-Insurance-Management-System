using Health_Insurance_Claim_Management_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Health_Insurance_Claim_Management_System.Services
{
    public class PolicyService : IPolicyService
    {
        private readonly AppDbContext _context;

        public PolicyService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Policy>> GetAllPoliciesAsync()
        {
            return await _context.Policies
                .Include(p => p.PolicyHolder)
                .ToListAsync();
        }

        public async Task<List<Policy>> GetPoliciesByUserIdAsync(string userId)
        {
            return await _context.Policies
                .Where(p => p.PolicyHolderId == userId)
                .ToListAsync();
        }


        public async Task<Policy?> GetPolicyByIdAsync(string id)
        {
            return await _context.Policies
                .Include(p => p.PolicyHolder)
                .FirstOrDefaultAsync(p => p.PolicyId == id);
        }

        public async Task AddPolicyAsync(Policy policy)
        {
            policy.PolicyId = GeneratePolicyId();
            policy.CreatedDate = DateTime.Now;
            _context.Policies.Add(policy);
            await _context.SaveChangesAsync();
        }

        public async Task UpdatePolicyAsync(Policy policy)
        {
            _context.Policies.Update(policy);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeletePolicyAsync(string policyId)
        {
            var policy = await _context.Policies
                .Include(p => p.Claims)
                .FirstOrDefaultAsync(p => p.PolicyId == policyId);

            if (policy == null)
                return false;

            // Optional: remove claims associated with the policy
            if (policy.Claims != null && policy.Claims.Any())
            {
                _context.Claims.RemoveRange(policy.Claims);
            }

            _context.Policies.Remove(policy);
            await _context.SaveChangesAsync();
            return true;
        }


        public string GeneratePolicyId()
        {
            return $"POL{DateTime.Now:yyyyMMddHHmmssfff}";
        }
    }
}
