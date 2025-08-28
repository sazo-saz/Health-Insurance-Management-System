using Health_Insurance_Claim_Management_System.Models;
using Health_Insurance_Claim_Management_System.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Claim = System.Security.Claims.Claim;

namespace Health_Insurance_Claim_Management_System.Controllers
{
    public class AuthController : Controller
    {
        private readonly AuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(AuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService ?? throw new ArgumentNullException(nameof(authService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _authService.CreateInitialAdmin();
        }

        public IActionResult Index() => View("~/Views/Auth/Main/Index.cshtml");
        public IActionResult UserSignup() => View("~/Views/Auth/User/Signup/UserSignup.cshtml");
        public IActionResult UserLogin() => View("~/Views/Auth/User/Login/UserLogin.cshtml");

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UserLogin([Required] string email, [Required] string password)
        {
            if (!ModelState.IsValid)
                return View("~/Views/Auth/User/Login/UserLogin.cshtml");

            var user = _authService.Authenticate(email, password);
            if (user != null && user.Role == "POLICYHOLDER")
            {
                await SignInUser(user);
                return RedirectToAction("Dashboard", "Auth"); // ✅ Updated
            }

            ViewBag.Error = "Invalid email or password.";
            return View("~/Views/Auth/User/Login/UserLogin.cshtml");
        }

        public IActionResult AdminLogin() => View("~/Views/Auth/Admin/Login/AdminLogin.cshtml");

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdminLogin([Required] string email, [Required] string password)
        {
            var user = _authService.Authenticate(email, password);
            if (user != null && user.Role == "ADMIN")
            {
                await SignInUser(user);
                return RedirectToAction("Dashboard", "Auth"); // ✅ Updated
            }

            ViewBag.Error = "No such admin exists or invalid credentials.";
            return View("~/Views/Auth/Admin/Login/AdminLogin.cshtml");
        }

        public IActionResult AgentLogin() => View("~/Views/Auth/Agent/Login/AgentLogin.cshtml");

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AgentLogin([Required] string email, [Required] string password)
        {
            var user = _authService.Authenticate(email, password);
            if (user != null && user.Role == "AGENT")
            {
                await SignInUser(user);
                return RedirectToAction("Dashboard", "Auth"); // ✅ Updated
            }

            ViewBag.Error = "Invalid email or password.";
            return View("~/Views/Auth/Agent/Login/AgentLogin.cshtml");
        }

        public IActionResult ClaimAdjusterLogin() => View("~/Views/Auth/Claim_Adjuster/Login/ClaimAdjusterLogin.cshtml");

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ClaimAdjusterLogin([Required] string email, [Required] string password)
        {
            var user = _authService.Authenticate(email, password);
            if (user != null && user.Role == "CLAIM_ADJUSTER")
            {
                await SignInUser(user);
                return RedirectToAction("Dashboard", "Auth"); // ✅ Updated
            }

            ViewBag.Error = "Invalid email or password.";
            return View("~/Views/Auth/Claim_Adjuster/Login/ClaimAdjusterLogin.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
       public IActionResult UserSignup(
            [Required] string firstName,
            [Required] string lastName,
            [Required][EmailAddress] string email,
            [Required] string password)
        {
            if (!ModelState.IsValid)
                return View("~/Views/Auth/User/Signup/UserSignup.cshtml");

            var fullName = $"{firstName} {lastName}".Trim();
            var user = new User
            {
                Username = fullName,
                Name = fullName,
                Email = email.Trim().ToLower(),
                Role = "POLICYHOLDER",
                CreatedDate = DateTime.UtcNow
            };

            var registerSuccess = _authService.Register(user, password);

            if (registerSuccess)
            {
                TempData["SuccessMessage"] = "Account created successfully!";
                return RedirectToAction("UserLogin");
            }

            ViewBag.Error = "Email already exists";
            return View("~/Views/Auth/User/Signup/UserSignup.cshtml");
        }

        public IActionResult Error()
        {
            return View("~/Views/Shared/Error.cshtml");
        }

        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index");
        }

        [Authorize]
        public IActionResult Dashboard()
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

        
 if (string.IsNullOrEmpty(role))
                return RedirectToAction("AccessDenied");

            var model = new DashboardStatsViewModel();

            if (role == "ADMIN")
            {
                model.TotalCustomers = _authService.GetUserCountByRole("POLICYHOLDER");
                model.ActivePolicies = _authService.GetActivePolicyCount();
                model.PendingClaims = _authService.GetClaimCountByStatus("PENDING");
                model.OpenTickets = _authService.GetOpenTicketCount();
            }

            if (role == "POLICYHOLDER")
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                model.LatestAdjustedClaim = _authService.GetLatestAdjustedClaim(userId); // ➕ This must return a Claim object or null
            }

            return View("~/Views/Dashboard/Index.cshtml", model);
        }

        public IActionResult AccessDenied()
        {
            return View("~/Views/Shared/AccessDenied.cshtml");
        }

        [Authorize(Roles = "ADMIN")]
        [HttpGet]
        public IActionResult GetAllUsers()
        {
            var users = _authService.GetAllUsers();
            return Json(new { success = true, users });
        }

        private async Task SignInUser(User user)
        {
            var claims = new List<Claim>
    {
        new(ClaimTypes.Email, user.Email),
        new(ClaimTypes.Name, user.Username),
        new(ClaimTypes.Role, user.Role),
        new(ClaimTypes.NameIdentifier, user.UserId) // ✅ Fixes the issue
    };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            HttpContext.Session.SetString("UserRole", user.Role);
            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("UserId", user.UserId); // Optional: still usable for session logic
        }


        [HttpPost]
        public IActionResult CreateAgent(string username, string email, string password)
        {
            var result = _authService.RegisterUser(username, email, password, "AGENT");
            return Json(new { success = result.Success, message = result.Message });
        }

        [HttpPost]
        public IActionResult CreateClaimAdjuster(string username, string email, string password)
        {
            var result = _authService.RegisterUser(username, email, password, "CLAIM_ADJUSTER");
            return Json(new { success = result.Success, message = result.Message });
        }

    }
}
