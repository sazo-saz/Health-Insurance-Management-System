using Health_Insurance_Claim_Management_System.Models;
using Health_Insurance_Claim_Management_System.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Health_Insurance_Claim_Management_System.Controllers
{
    [Authorize]
    public class SupportController : Controller
    {
        private readonly SupportService _supportService;

        public SupportController(SupportService supportService)
        {
            _supportService = supportService;
        }

        // ✅ My Tickets (for non-admin users only)
        [Authorize(Roles = "POLICYHOLDER,AGENT,CLAIM_ADJUSTER")]
        public async Task<IActionResult> MyTickets()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return BadRequest("User ID is missing.");
            }

            ViewBag.UserRole = User.FindFirstValue(ClaimTypes.Role);
            var tickets = await _supportService.GetAllByUserIdAsync(userId);
            return View(tickets);
        }

        // ✅ Create Ticket - GET
        [Authorize(Roles = "POLICYHOLDER,AGENT,CLAIM_ADJUSTER")]
        public IActionResult CreateTicket()
        {
            return View();
        }

        // ✅ Create Ticket - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "POLICYHOLDER,AGENT,CLAIM_ADJUSTER")]
        public async Task<IActionResult> CreateTicket(SupportTicket ticket)
        {
            if (string.IsNullOrEmpty(ticket.IssueDescription))
                ModelState.AddModelError(nameof(ticket.IssueDescription), "Issue description is required.");

            if (!ModelState.IsValid)
            {
                // Debug output for each field that failed
                foreach (var kvp in ModelState)
                {
                    var key = kvp.Key;
                    var errors = kvp.Value.Errors;
                    foreach (var err in errors)
                    {
                        Console.WriteLine($"ModelState Error: {key} => {err.ErrorMessage}");
                    }
                }
            }

            if (ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userId))
                    return BadRequest("User ID is missing.");

                ticket.UserId = userId;
                await _supportService.CreateAsync(ticket);
                return RedirectToAction(nameof(MyTickets));
            }

            return View(ticket);
        }


        // View ticket details and responses
        public async Task<IActionResult> TicketDetails(int id)
        {
            var ticket = await _supportService.GetByIdAsync(id);
            if (ticket == null)
                return NotFound();

            var responses = await _supportService.GetResponsesByTicketIdAsync(id);
            ViewBag.Responses = responses;

            // Set ViewBag values expected by TicketDetails.cshtml
            ViewBag.UserRole = User.FindFirstValue(ClaimTypes.Role);
            ViewBag.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            return View(ticket);
        }


        // Add response to ticket
        [HttpPost]
        public async Task<IActionResult> AddResponse(int ticketId, string response)
        {
            if (string.IsNullOrWhiteSpace(response))
            {
                TempData["Error"] = "Response cannot be empty.";
                return RedirectToAction("TicketDetails", new { id = ticketId });
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return BadRequest("User ID is missing.");
            }

            var ticketResponse = new TicketResponse
            {
                ResponseId = Guid.NewGuid().ToString("N"),
                TicketId = ticketId,
                UserId = userId,
                Response = response
            };

            await _supportService.AddResponseAsync(ticketResponse);
            return RedirectToAction("TicketDetails", new { id = ticketId });
        }

        // Admin only: mark ticket as resolved
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Resolve(int id)
        {
            await _supportService.ResolveAsync(id);
            return RedirectToAction("Index");
        }

        // Admin only: view all tickets
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> Index()
        {
            var allTickets = await _supportService.GetAllAsync();
            return View("RespondToTicket", allTickets);

        }

        // Admin only: delete resolved ticket
        [Authorize(Roles = "ADMIN")]
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var ticket = await _supportService.GetByIdAsync(id);
            if (ticket == null)
                return NotFound();

            if (ticket.TicketStatus != TicketStatus.RESOLVED)
                return Forbid(); // prevent deleting unresolved tickets

            await _supportService.DeleteAsync(id);
            return RedirectToAction("Index");
        }

    }
}
