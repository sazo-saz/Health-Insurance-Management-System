using Health_Insurance_Claim_Management_System.Models;
using Health_Insurance_Claim_Management_System.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Health_Insurance_Claim_Management_System.Controllers
{
    [Authorize]
    public class PolicyController : Controller
    {
        private readonly IPolicyService _policyService;

        public PolicyController(IPolicyService policyService)
        {
            _policyService = policyService;
        }

        // Show All Policies (ADMIN, AGENT, CLAIM_ADJUSTER)
        [Authorize(Roles = "ADMIN,AGENT,CLAIM_ADJUSTER")]
        public async Task<IActionResult> Index()
        {
            var userRole = User.FindFirstValue(ClaimTypes.Role);
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userRole == "POLICYHOLDER")
            {
                var myPolicies = await _policyService.GetPoliciesByUserIdAsync(userId);
                ViewData["CardTitle"] = "My Policies";
                return View("MyPolicies", myPolicies);
            }

            var allPolicies = await _policyService.GetAllPoliciesAsync();
            ViewData["CardTitle"] = "All Policies";
            return View(allPolicies);
        }

        // POLICYHOLDER's own policy list
        [Authorize(Roles = "POLICYHOLDER")]
        public async Task<IActionResult> MyPolicies()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var myPolicies = await _policyService.GetPoliciesByUserIdAsync(userId);
            ViewData["CardTitle"] = "My Policies";
            return View(myPolicies);
        }

        // Create Policy
        [Authorize(Roles = "ADMIN,AGENT")]
        public IActionResult Create()
        {
            ViewData["CardTitle"] = "Create Policy";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "AGENT")]
        public async Task<IActionResult> Create(Policy policy)
        {
            if (!ModelState.IsValid)
                return View(policy);

            await _policyService.AddPolicyAsync(policy);
            return RedirectToAction(nameof(Index));
        }

        // Edit Policy
        [Authorize(Roles = "ADMIN,AGENT")]
        public async Task<IActionResult> Edit(string id)
        {
            var policy = await _policyService.GetPolicyByIdAsync(id);
            if (policy == null)
                return NotFound();

            ViewData["CardTitle"] = "Edit Policy";
            return View(policy);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "ADMIN,AGENT")]
        public async Task<IActionResult> Edit(string id, Policy policy)
        {
            if (id != policy.PolicyId)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(policy);

            await _policyService.UpdatePolicyAsync(policy);
            return RedirectToAction(nameof(Index));
        }

        // GET: Show Delete Confirmation Page
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Delete(string id)
        {
            var policy = await _policyService.GetPolicyByIdAsync(id);
            if (policy == null)
                return NotFound();

            ViewData["CardTitle"] = "Delete Policy";
            return View(policy);
        }

        // POST: Confirm and Perform Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _policyService.DeletePolicyAsync(id);
            return RedirectToAction(nameof(Index));
        }

        [AllowAnonymous] // Anyone can access
        public async Task<IActionResult> AllPolicyDownloads()
        {
            var policies = await _policyService.GetAllPoliciesAsync();
            ViewData["CardTitle"] = "Download Policy Documents";
            return View(policies);
        }


    }
}
