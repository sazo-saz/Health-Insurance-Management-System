using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;

namespace Health_Insurance_Claim_Management_System.Controllers
{
    [Authorize]
    public class PolicyHolderDashboardController : Controller
    {
        private readonly ILogger<PolicyHolderDashboardController> _logger;

        public PolicyHolderDashboardController(ILogger<PolicyHolderDashboardController> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public IActionResult Index()
        {
            try
            {
                // Check if user is logged in and is a policyholder
                var userRole = HttpContext.Session.GetString("UserRole");
                if (string.IsNullOrEmpty(userRole))
                {
                    _logger.LogWarning("User role not found in session");
                    return RedirectToAction("UserLogin", "Auth");
                }

                if (userRole != "POLICYHOLDER")
                {
                    _logger.LogWarning("Unauthorized access attempt: {UserRole}", userRole);
                    return RedirectToAction("AccessDenied", "Auth");
                }

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in PolicyHolderDashboard Index");
                return View("Error");
            }
        }
    }
} 