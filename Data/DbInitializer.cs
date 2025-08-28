using Health_Insurance_Claim_Management_System.Models;
using Microsoft.AspNetCore.Identity;
using System;

public static class DbInitializer
{
    public static void Seed(AppDbContext context)
    {
        if (!context.Users.Any())
        {
            var hasher = new PasswordHasher<User>();

            var users = new List<User>
            {
                new User
                {
                    UserId = "POL001",
                    Username = "alex.jones",
                    Name = "Alex Jones",
                    Email = "alex.jones@healthcare.com",
                    Role = "POLICYHOLDER",
                    CreatedDate = DateTime.UtcNow
                },
                new User
                {
                    UserId = "ADM001",
                    Username = "admin.user",
                    Name = "System Admin",
                    Email = "admin@healthcare.com",
                    Role = "ADMIN",
                    CreatedDate = DateTime.UtcNow
                },
                new User
                {
                    UserId = "AGT001",
                    Username = "agent.smith",
                    Name = "Agent Smith",
                    Email = "agent@healthcare.com",
                    Role = "AGENT",
                    CreatedDate = DateTime.UtcNow
                },
                new User
                {
                    UserId = "CLM001",
                    Username = "adjuster.jane",
                    Name = "Jane Adjuster",
                    Email = "adjuster@healthcare.com",
                    Role = "CLAIM_ADJUSTER",
                    CreatedDate = DateTime.UtcNow
                }
            };

            foreach (var user in users)
            {
                user.Password = hasher.HashPassword(user, "User@123");
                context.Users.Add(user);
            }

            context.SaveChanges();

            // ✅ Add policy for POLICYHOLDER
            var policy = new Policy
            {
                PolicyId = "POL2025001",
                PolicyNumber = "HC-INIT-001",
                PolicyName = "Corporate Health Start Plan",
                CoverageAmount = 500000,
                Status = "Active",
                CreatedDate = DateTime.UtcNow,
                PolicyHolderId = "POL001"
            };

            context.Policies.Add(policy);
            context.SaveChanges();
        }
    }
}
