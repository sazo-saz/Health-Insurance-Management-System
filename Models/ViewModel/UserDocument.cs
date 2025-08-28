namespace Health_Insurance_Claim_Management_System.ViewModels
{
    public class UserDocument
    {
        public int DocumentId { get; set; }
        public string PolicyNumber { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty; // Represents DocumentName
        public string DocumentType { get; set; } = string.Empty;
        public DateTime UploadDate { get; set; }
        public string Status { get; set; } = "Pending";
        public bool Verified { get; set; }

        public string DocumentPath { get; set; }  // ✅ Add this line

        public string PolicyHolderName { get; set; }
    }
}
