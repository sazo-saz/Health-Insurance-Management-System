using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Health_Insurance_Claim_Management_System.Models
{
    public class TicketResponse
    {
        [Key]
        public string ResponseId { get; set; }

        [Required]
        public int TicketId { get; set; }  // 🔁 changed from string ➝ int

        [Required]
        [StringLength(10)]
        public string UserId { get; set; }

        [Required]
        public string Response { get; set; }

        public DateTime CreatedDate { get; set; }

        [ForeignKey("TicketId")]
        public virtual SupportTicket Ticket { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }

}