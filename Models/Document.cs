using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Health_Insurance_Claim_Management_System.Models
{
    public enum DocumentType
    {
        PDF,
        JPG,
        PNG,
        DOC
    }

    public class Document
    {
        [Key]
        public int DocumentId { get; set; }

        [ForeignKey("Claim")]
        public int ClaimId { get; set; }

        [Required]
        [StringLength(255)]
        public string DocumentName { get; set; }

        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string DocumentPath { get; set; }

        [Required]
        public DocumentType DocumentType { get; set; }

        [Required]
        public DateTime UploadedDate { get; set; } = DateTime.UtcNow;

        [StringLength(50)]
        public string PolicyNumber { get; set; } = string.Empty;

        [StringLength(50)]
        public string Status { get; set; } = "Pending";

        public bool Verified { get; set; } = false;

        [StringLength(50)]
        public string AgentID { get; set; } = string.Empty;

        [StringLength(50)]
        public string? UserId { get; set; }

        public virtual Claim Claim { get; set; }

        public virtual User User { get; set; } 
    }
}
