using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Health_Insurance_Claim_Management_System.Models
{
    public class Policy
    {
        [Key]
        [MaxLength(20)]
        public string PolicyId { get; set; } = string.Empty;  // e.g., POL20250617001

        [Required]
        [MaxLength(50)]
        public string PolicyNumber { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string PolicyName { get; set; } = string.Empty;

        [Required]
        [Range(1000, double.MaxValue)]
        public decimal CoverageAmount { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "Active"; // Or enum if preferred

        [Required]
        public DateTime CreatedDate { get; set; }

        [ForeignKey("PolicyHolder")]
        [MaxLength(10)]
        public string PolicyHolderId { get; set; } = string.Empty;

        // Navigation Properties
        public virtual User? PolicyHolder { get; set; }
        public virtual ICollection<Claim>? Claims { get; set; }
    }
}
