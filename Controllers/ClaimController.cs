using Health_Insurance_Claim_Management_System.Models;
using Health_Insurance_Claim_Management_System.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
using System.Threading.Tasks;
using Claim = Health_Insurance_Claim_Management_System.Models.Claim;

namespace Health_Insurance_Claim_Management_System.Controllers
{
    public class ClaimController : Controller
    {
        private readonly IClaimService _claimService;
        private readonly IDocumentService _documentService;

        public ClaimController(IClaimService claimService, IDocumentService documentService)
        {
            _claimService = claimService;
            _documentService = documentService;
        }

        // POLICYHOLDER: View My Claims
        public async Task<IActionResult> MyClaims()
        {
            var role = HttpContext.Session.GetString("UserRole");
            var userId = HttpContext.Session.GetString("UserId");

            if (role != "POLICYHOLDER" || userId == null)
                return RedirectToAction("AccessDenied", "Auth");

            var claims = await _claimService.GetClaimsByPolicyHolderAsync(userId);
            return View(claims);
        }

        // POLICYHOLDER: Submit a Claim
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var role = HttpContext.Session.GetString("UserRole");
            var userId = HttpContext.Session.GetString("UserId");

            if (role != "POLICYHOLDER" || string.IsNullOrEmpty(userId))
                return RedirectToAction("AccessDenied", "Auth");

            var policies = await _claimService.GetPoliciesByUserIdAsync(userId);
            ViewBag.Policies = new SelectList(policies, "PolicyId", "PolicyName");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Claim claim)
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId)) return RedirectToAction("Login", "Auth");

            claim.ClaimDate = DateTime.Now;
            claim.ClaimStatus = ClaimStatus.PENDING;
            claim.AdjusterId = null;

            await _claimService.SubmitClaimAsync(claim);
            return RedirectToAction("MyClaims");
        }

        // ADMIN / AGENT / ADJUSTER: View All Claims
        [Authorize(Roles = "ADMIN,AGENT,CLAIM_ADJUSTER")]
        public async Task<IActionResult> Index()
        {
            var claims = await _claimService.GetAllClaimsWithUserAsync();
            ViewData["CardTitle"] = "All Claims";
            return View(claims);
        }

        // ADMIN: Update Claim Status
        [HttpPost]
        public async Task<IActionResult> UpdateClaimStatus(int claimId, ClaimStatus newStatus)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "ADMIN")
                return Unauthorized();

            var success = await _claimService.UpdateClaimStatusAsync(claimId, newStatus);
            if (!success)
                return BadRequest("Unable to update claim status.");

            return RedirectToAction("Index");
        }

        // ADMIN: Assign Adjuster to Claim
        [HttpPost]
        public async Task<IActionResult> UpdateAdjuster(int claimId, string adjusterId)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "ADMIN")
                return Unauthorized();

            var success = await _claimService.AssignAdjusterAsync(claimId, adjusterId);
            if (!success)
                return BadRequest("Unable to assign adjuster.");

            return RedirectToAction("Index");
        }

        // CLAIM_ADJUSTER: View Assigned Claims
        [Authorize(Roles = "CLAIM_ADJUSTER")]
        public async Task<IActionResult> AssignedClaims()
        {
            var adjusterId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var userId = HttpContext.Session.GetString("UserId");

            var claims = await _claimService.GetAssignedClaimsAsync(userId);
            return View(claims);
        }

        // CLAIM_ADJUSTER: Adjust Claim Amount
        [HttpPost]
        public async Task<IActionResult> AdjustClaimAmount(int claimId, decimal adjustedAmount)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "CLAIM_ADJUSTER")
                return Unauthorized();

            var success = await _claimService.AdjustClaimAmountAsync(claimId, adjustedAmount);
            if (!success)
                return BadRequest("Adjustment failed. Only approved claims can be adjusted.");

            return RedirectToAction("AssignedClaims");
        }

        // Claim Details View (Policyholder or Admin/Adjuster)
        public async Task<IActionResult> Details(int id)
        {
            var claim = await _claimService.GetClaimByIdAsync(id);
            if (claim == null)
                return NotFound();

            var role = HttpContext.Session.GetString("UserRole");
            ViewBag.UserRole = role;

            var hasDocs = await _claimService.HasDocumentsAsync(id);

            ViewBag.HasDocuments = hasDocs;

            return View(claim);
        }

        [Authorize(Roles = "CLAIM_ADJUSTER")]
        public async Task<IActionResult> Adjust(int claimId)
        {
            bool isAllowed = await _claimService.CanAdjusterAccessClaimAsync(claimId);
            if (!isAllowed)
            {
                TempData["Error"] = "You can only adjust claims that are approved and have at least one approved document.";
                return RedirectToAction("AssignedClaims");
            }

            var claim = await _claimService.GetClaimByIdAsync(claimId);
            return View(claim);
        }


    }
}
