using Health_Insurance_Claim_Management_System.Models;
using System.Collections.Generic;

namespace Health_Insurance_Claim_Management_System.Services
{
    public interface IAuthService
    {
        bool Register(User user, string rawPassword);
        User Authenticate(string email, string password); // Not nullable if implementation isn’t nullable
        void CreateInitialAdmin();
        string GenerateUserId(string role);

        List<User> GetAllUsers();
        List<User> GetUsersByRole(string role);
        User GetUserById(string userId);
        bool DeleteUser(string userId);
        bool UpdateUser(User user);

        int GetUserCountByRole(string role);
        int GetActivePolicyCount();
        int GetClaimCountByStatus(string status);
        int GetOpenTicketCount();

        Claim GetLatestAdjustedClaim(string userId); // This is your domain model, not System.Security.Claims. Use alias if needed

        (bool Success, string Message) RegisterUser(string username, string email, string password, string role);
    }
}
