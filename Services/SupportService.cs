using Health_Insurance_Claim_Management_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Health_Insurance_Claim_Management_System.Services
{
    public class SupportService
    {
        private readonly AppDbContext _context;

        public SupportService(AppDbContext context)
        {
            _context = context;
        }

        // Get tickets created by a specific user
        public async Task<List<SupportTicket>> GetAllByUserIdAsync(string userId) =>
            await _context.SupportTickets
                          .Where(t => t.UserId == userId)
                          .OrderByDescending(t => t.CreatedDate)
                          .ToListAsync();

        // Get all tickets (Admin only)
        public async Task<List<SupportTicket>> GetAllAsync() =>
     await _context.SupportTickets
                   .Include(t => t.User) // 👈 Eagerly load the User (Policy Holder)
                   .OrderByDescending(t => t.CreatedDate)
                   .ToListAsync();

        // Get ticket by id
        public async Task<SupportTicket?> GetByIdAsync(int ticketId) =>
            await _context.SupportTickets.FindAsync(ticketId);

        // Create new ticket
        public async Task CreateAsync(SupportTicket ticket)
        {
            ticket.CreatedDate = DateTime.Now;
            ticket.TicketStatus = TicketStatus.OPEN;
            _context.SupportTickets.Add(ticket);
            await _context.SaveChangesAsync();
        }

        // Mark ticket as resolved
        public async Task ResolveAsync(int ticketId)
        {
            var ticket = await _context.SupportTickets.FindAsync(ticketId);
            if (ticket != null)
            {
                ticket.TicketStatus = TicketStatus.RESOLVED;
                await _context.SaveChangesAsync();
            }
        }

        // Add a response to a ticket
        public async Task AddResponseAsync(TicketResponse response)
        {
            response.CreatedDate = DateTime.Now;
            _context.TicketResponses.Add(response);
            await _context.SaveChangesAsync();
        }

        // Get all responses for a ticket
        public async Task<List<TicketResponse>> GetResponsesByTicketIdAsync(int ticketId)
        {
            return await _context.TicketResponses
                                 .Where(r => r.TicketId == ticketId)
                                 .Include(r => r.User)
                                 .OrderBy(r => r.CreatedDate)
                                 .ToListAsync();
        }

        public async Task DeleteAsync(int ticketId)
        {
            var ticket = await _context.SupportTickets.FindAsync(ticketId);
            if (ticket != null)
            {
                _context.SupportTickets.Remove(ticket);
                await _context.SaveChangesAsync();
            }
        }

    }
}
