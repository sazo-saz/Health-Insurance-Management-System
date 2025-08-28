using Health_Insurance_Claim_Management_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Health_Insurance_Claim_Management_System.Services
{
    public class ClaimService : IClaimService
    {
        private readonly AppDbContext _context;

        public ClaimService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CanAdjusterAccessClaimAsync(int claimId)
        {
            var claim = await _context.Claims
                .Include(c => c.Documents)
                .FirstOrDefaultAsync(c => c.ClaimId == claimId);

            if (claim == null || claim.ClaimStatus != ClaimStatus.APPROVED)
                return false;

            // Check if any document is approved
            bool hasApprovedDoc = claim.Documents.Any(d => d.Status.ToLower() == "approved");

            return hasApprovedDoc;
        }


        // Submit a new claim
        public async Task SubmitClaimAsync(Claim claim)
        {
            _context.Claims.Add(claim);
            await _context.SaveChangesAsync();
        }

        // Get all claims (Admin & Agent)
        public async Task<List<Claim>> GetAllClaimsAsync()
        {
            return await _context.Claims
                .Include(c => c.Policy)
                    .ThenInclude(p => p.PolicyHolder)
                .Include(c => c.Adjuster)
                .Include(c => c.Documents)
                .ToListAsync();
        }

        public async Task<List<Claim>> GetAllClaimsWithUserAsync()
        {
            return await _context.Claims
                .Include(c => c.Policy)
                    .ThenInclude(p => p.PolicyHolder)
                .Include(c => c.Adjuster)
                .ToListAsync();
        }

        // Get claims by PolicyHolder (POLICYHOLDER only)
        public async Task<List<Claim>> GetClaimsByPolicyHolderAsync(string userId)
        {
            return await _context.Claims
                .Include(c => c.Policy)
                .ThenInclude(p=> p.PolicyHolder)
                .Include(c => c.Documents)
                .Where(c => c.Policy.PolicyHolderId == userId)
                .ToListAsync();
        }

        public async Task<List<Policy>> GetPoliciesByUserIdAsync(string userId)
        {
            return await _context.Policies
                .Where(p => p.PolicyHolderId == userId)
                .ToListAsync();
        }

        // Get claim by ID
        public async Task<Claim?> GetClaimByIdAsync(int claimId)
        {
            return await _context.Claims
                .Include(c => c.Policy)
                    .ThenInclude(p => p.PolicyHolder)
                .Include(c => c.Adjuster)
                .Include(c => c.Documents)
                .FirstOrDefaultAsync(c => c.ClaimId == claimId);
        }

        // Update claim status (Admin only)
        public async Task<bool> UpdateClaimStatusAsync(int claimId, ClaimStatus newStatus)
        {
            var claim = await _context.Claims.FindAsync(claimId);
            if (claim == null) return false;

            claim.ClaimStatus = newStatus;
            await _context.SaveChangesAsync();
            return true;
        }

        // Adjust claim amount (Adjuster only)
        public async Task<bool> AdjustClaimAmountAsync(int claimId, decimal amount)
        {
            var claim = await _context.Claims.FindAsync(claimId);
            if (claim == null || claim.ClaimStatus != ClaimStatus.APPROVED)
                return false;

            claim.AdjustedAmount = amount;
            await _context.SaveChangesAsync();
            return true;
        }

        // Assign a claim to an adjuster (Admin only)
        public async Task<bool> AssignAdjusterAsync(int claimId, string adjusterId)
        {
            var claim = await _context.Claims.FindAsync(claimId);
            if (claim == null) return false;

            claim.AdjusterId = adjusterId;
            await _context.SaveChangesAsync();
            return true;
        }

        // Check if documents exist for a claim
        public async Task<bool> HasDocumentsAsync(int claimId)
        {
            return await _context.Documents.AnyAsync(d => d.ClaimId == claimId);
        }

        // Get documents associated with a claim
        public async Task<List<Document>> GetDocumentsByClaimIdAsync(int claimId)
        {
            return await _context.Documents
                .Where(d => d.ClaimId == claimId)
                .ToListAsync();
        }

        // Get assigned claims for a specific claim adjuster
        public async Task<List<Claim>> GetAssignedClaimsAsync(string adjusterId)
        {
            return await _context.Claims
                .Include(c => c.Policy)
                    .ThenInclude(p => p.PolicyHolder)
                .Include(c => c.Adjuster)
                .Include(c => c.Documents)
                .Where(c => c.AdjusterId == adjusterId)
                .ToListAsync();
        }
    }
}
