using Health_Insurance_Claim_Management_System.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Health_Insurance_Claim_Management_System.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<AuthService> _logger;
        private readonly PasswordHasher<User> _hasher = new();

        public AuthService(AppDbContext context, ILogger<AuthService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public Claim? GetLatestAdjustedClaim(string userId)
        {
            return _context.Claims
                .Include(c => c.Policy)
                .Where(c => c.Policy.PolicyHolderId == userId &&
                            c.ClaimStatus == ClaimStatus.APPROVED &&
                            c.AdjustedAmount != null)
                .OrderByDescending(c => c.ClaimDate)
                .FirstOrDefault();
        }


        public bool Register(User user, string rawPassword)
        {
            try
            {
                if (string.IsNullOrEmpty(user.Email) || string.IsNullOrEmpty(rawPassword))
                    return false;

                string trimmedEmail = user.Email.Trim().ToLower();
                if (_context.Users.Any(u => u.Email.ToLower() == trimmedEmail))
                    return false;

                user.Email = trimmedEmail;
                user.Role ??= "POLICYHOLDER";
                user.UserId = GenerateUserId(user.Role);
                user.Password = _hasher.HashPassword(user, rawPassword);
                user.CreatedDate = DateTime.UtcNow;

                _context.Users.Add(user);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Registration error: {ex.Message}");
                return false;
            }
        }

        public User? Authenticate(string email, string password)
        {
            try
            {
                var user = _context.Users.FirstOrDefault(u => u.Email == email);
                if (user == null)
                    return null;

                var result = _hasher.VerifyHashedPassword(user, user.Password, password);
                return result == PasswordVerificationResult.Success ? user : null;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Authentication error: {ex.Message}");
                return null;
            }
        }

        public void CreateInitialAdmin()
        {
            try
            {
                if (!_context.Users.Any(u => u.Role == "ADMIN"))
                {
                    var admin = new User
                    {
                        UserId = "ADMIN001",
                        Username = "Mayank Singh",
                        Email = "mayanksingh6787@gmail.com",
                        Role = "ADMIN",
                        CreatedDate = DateTime.UtcNow,
                        Password = _hasher.HashPassword(null, "Admin@123")
                    };

                    _context.Users.Add(admin);
                    _context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error seeding admin: {ex.Message}");
            }
        }

        public string GenerateUserId(string role)
        {
            string prefix = role switch
            {
                "POLICYHOLDER" => "POL",
                "CLAIM_ADJUSTER" => "ADJ",
                "AGENT" => "AGT",
                "ADMIN" => "ADM",
                _ => "USR"
            };

            var last = _context.Users
                .Where(u => u.UserId.StartsWith(prefix))
                .OrderByDescending(u => u.UserId)
                .FirstOrDefault();

            int next = last != null
                ? int.Parse(last.UserId.Substring(prefix.Length)) + 1
                : 1;

            return $"{prefix}{next:D3}";
        }

        public List<User> GetAllUsers() => [.. _context.Users];

        public List<User> GetUsersByRole(string role) =>
            _context.Users.Where(u => u.Role == role).ToList();

        public User? GetUserById(string userId) =>
            _context.Users.FirstOrDefault(u => u.UserId == userId);

        public bool DeleteUser(string userId)
        {
            var user = _context.Users.FirstOrDefault(u => u.UserId == userId);
            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
                return true;
            }
            return false;
        }

        public bool UpdateUser(User user)
        {
            var existing = _context.Users.FirstOrDefault(u => u.UserId == user.UserId);
            if (existing != null)
            {
                existing.Username = user.Username;
                existing.Email = user.Email;

                if (!string.IsNullOrEmpty(user.Password))
                    existing.Password = _hasher.HashPassword(existing, user.Password);

                _context.SaveChanges();
                return true;
            }
            return false;
        }

        public int GetUserCountByRole(string role)
        {
            return _context.Users.Count(u => u.Role == role);
        }

        public int GetActivePolicyCount()
        {
            return _context.Policies.Count(p => !string.IsNullOrEmpty(p.PolicyHolderId));
        }

        public int GetClaimCountByStatus(string status)
        {
            if (!Enum.TryParse<ClaimStatus>(status, true, out var parsedStatus))
                return 0;

            return _context.Claims.Count(c => c.ClaimStatus == parsedStatus);
        }

        public int GetOpenTicketCount()
        {
            return _context.SupportTickets.Count(t => t.TicketStatus == TicketStatus.OPEN);
        }

        public (bool Success, string Message) RegisterUser(string username, string email, string password, string role)
        {
            if (_context.Users.Any(u => u.Email == email))
                return (false, "Email already exists.");

            var user = new User
            {
                UserId = GenerateUserId(role),
                Username = username,
                Email = email,
                Name = username,
                Role = role,
                CreatedDate = DateTime.Now
            };
            user.Password = _hasher.HashPassword(user, password);

            _context.Users.Add(user);
            _context.SaveChanges();
            return (true, "User created successfully.");
        }
    }
}
