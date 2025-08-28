using Microsoft.EntityFrameworkCore;
using System;

namespace Health_Insurance_Claim_Management_System.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Policy> Policies { get; set; }
        public DbSet<Claim> Claims { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<SupportTicket> SupportTickets { get; set; }
        public DbSet<TicketResponse> TicketResponses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.UserId);
                entity.Property(e => e.UserId).HasMaxLength(10).IsRequired();
                entity.Property(e => e.Username).HasMaxLength(50).IsRequired();
                entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Email).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Password).HasMaxLength(255).IsRequired();
                entity.Property(e => e.Role).HasMaxLength(20).IsRequired();
                entity.Property(e => e.CreatedDate).IsRequired();

                entity.HasMany(u => u.Policies)
                      .WithOne(p => p.PolicyHolder)
                      .HasForeignKey(p => p.PolicyHolderId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Only Adjuster-related claims
                entity.HasMany(u => u.Claims)
                      .WithOne(c => c.Adjuster)
                      .HasForeignKey(c => c.AdjusterId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(u => u.SupportTickets)
                      .WithOne(st => st.User)
                      .HasForeignKey(st => st.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Policy
            modelBuilder.Entity<Policy>(entity =>
            {
                entity.HasKey(e => e.PolicyId);
                entity.Property(e => e.PolicyId).HasMaxLength(20).IsRequired();
                entity.Property(e => e.PolicyNumber).HasMaxLength(50).IsRequired();
                entity.Property(e => e.PolicyName).HasMaxLength(100).IsRequired();
                entity.Property(e => e.CoverageAmount).HasPrecision(18, 2).IsRequired();
                entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
                entity.Property(e => e.CreatedDate).IsRequired();
                entity.Property(e => e.PolicyHolderId).HasMaxLength(10).IsRequired();

                entity.HasOne(p => p.PolicyHolder)
          .WithMany(u => u.Policies)
          .HasForeignKey(p => p.PolicyHolderId)
          .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(p => p.Claims)
                      .WithOne(c => c.Policy)
                      .HasForeignKey(c => c.PolicyId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Claim
            modelBuilder.Entity<Claim>(entity =>
            {
                entity.HasKey(e => e.ClaimId);
                entity.Property(e => e.ClaimAmount).HasPrecision(18, 2).IsRequired();
                entity.Property(e => e.AdjustedAmount).HasPrecision(18, 2);
                entity.Property(e => e.ClaimDate).IsRequired();
                entity.Property(e => e.ClaimStatus)
                      .HasConversion<string>()
                      .HasMaxLength(20)
                      .IsRequired();

                entity.Property(e => e.AdjusterId)
                      .HasMaxLength(10)
                      .IsRequired(false);

                entity.HasOne(c => c.Adjuster)
                      .WithMany(u => u.Claims)
                      .HasForeignKey(c => c.AdjusterId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(c => c.Policy)
                      .WithMany(p => p.Claims)
                      .HasForeignKey(c => c.PolicyId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Document
            // Document
            modelBuilder.Entity<Document>(entity =>
            {
                entity.HasKey(d => d.DocumentId);

                entity.Property(d => d.DocumentName)
                      .HasMaxLength(255)
                      .IsRequired();

                entity.Property(d => d.Description)
                      .HasMaxLength(1000)
                      .IsRequired(false);

                entity.Property(d => d.DocumentPath)
                      .HasMaxLength(500)
                      .IsRequired();

                entity.Property(d => d.PolicyNumber)
                      .HasMaxLength(50)
                      .IsRequired(false);

                entity.Property(d => d.Status)
                      .HasMaxLength(50)
                      .HasDefaultValue("Pending");

                entity.Property(d => d.Verified)
                      .HasDefaultValue(false);

                entity.Property(d => d.AgentID)
                      .HasMaxLength(50)
                      .IsRequired(false);

                entity.Property(d => d.UserId)
                      .HasMaxLength(50)
                      .IsRequired(false);

                entity.Property(d => d.UploadedDate)
                      .IsRequired();

                entity.Property(d => d.DocumentType)
                      .HasConversion<string>()
                      .HasMaxLength(20)
                      .IsRequired();

                entity.HasOne(d => d.Claim)
                      .WithMany(c => c.Documents)
                      .HasForeignKey(d => d.ClaimId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.User) // 👈 NEW: Navigation to User
                      .WithMany()
                      .HasForeignKey(d => d.UserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });



            // SupportTicket
            modelBuilder.Entity<SupportTicket>(entity =>
            {
                entity.HasKey(e => e.TicketId);
                entity.Property(e => e.IssueDescription).
                IsRequired();
                entity.Property(e => e.TicketStatus)
                      .HasConversion<string>()
                      .HasMaxLength(20)
                      .IsRequired();
                entity.Property(e => e.CreatedDate).IsRequired();

                entity.HasOne(e => e.User)
         .WithMany(u => u.SupportTickets)
         .HasForeignKey(e => e.UserId)
         .OnDelete(DeleteBehavior.Cascade);

            });

            // TicketResponse
            modelBuilder.Entity<TicketResponse>(entity =>
            {
                entity.HasKey(e => e.ResponseId);
                entity.Property(e => e.TicketId).IsRequired();
                entity.Property(e => e.UserId).IsRequired();
                entity.Property(e => e.Response).IsRequired();
                entity.Property(e => e.CreatedDate).IsRequired();

                entity.HasOne(tr => tr.Ticket)
                      .WithMany(t => t.Responses)
                      .HasForeignKey(tr => tr.TicketId)
                      .OnDelete(DeleteBehavior.Cascade);
                  
                entity.HasOne(tr => tr.User)
                      .WithMany()
                      .HasForeignKey(tr => tr.UserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
