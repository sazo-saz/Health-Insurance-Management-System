using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Health_Insurance_Claim_Management_System.Models
{
    public enum ClaimStatus
    {
        PENDING,
        APPROVED,
        REJECTED
    }

    public class Claim
    {
        [Key]
        public int ClaimId { get; set; }

        [Required]
        [MaxLength(20)]
        public string PolicyId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ClaimAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? AdjustedAmount { get; set; }

        public DateTime ClaimDate { get; set; }

        public ClaimStatus ClaimStatus { get; set; }

        [MaxLength(10)]
        public string? AdjusterId { get; set; }



        // Navigation to related Policy (used to access PolicyHolder and other details) d166d87b41ecbea2d0a6eb299066749253b86c36
        [ForeignKey("PolicyId")]
        public virtual Policy Policy { get; set; }

        // Optional: If you want to get Adjuster name, keep it, but make sure AdjusterId exists in DB
        [ForeignKey("AdjusterId")]
        public virtual User? Adjuster { get; set; }

        // Remove this — causes error if UserId doesn't exist in DB
        // public virtual User? User { get; set; }

        public virtual ICollection<Document>? Documents { get; set; }
    }
}
