using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Health_Insurance_Claim_Management_System.Models
{
    public enum TicketStatus
    {
        OPEN,
        RESOLVED
    }

    public class SupportTicket
    {
        [Key]
        public int TicketId { get; set; }

        [BindNever]
        [ForeignKey("User")]
        [MaxLength(10)]
        public string? UserId { get; set; }  // make it nullable so Required doesn't apply

        [Required(ErrorMessage = "Issue description is required.")]
        [DataType(DataType.MultilineText)]
        public string IssueDescription { get; set; }

        public TicketStatus TicketStatus { get; set; }

        public DateTime CreatedDate { get; set; }

        [BindNever]
        public virtual User? User { get; set; } // make it nullable to prevent validation

        public ICollection<TicketResponse>? Responses { get; set; }
    }
}
