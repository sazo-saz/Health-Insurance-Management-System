using Microsoft.AspNetCore.Mvc;

namespace Health_Insurance_Claim_Management_System.Services
{
    public class UserService : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
