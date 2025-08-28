using Health_Insurance_Claim_Management_System.Models;

namespace Health_Insurance_Claim_Management_System.Services
{
    public interface IDocumentService
    {
        Task<List<Document>> GetDocumentsByClaimIdAsync(int claimId);
        Task<Document?> GetDocumentByIdAsync(int id);
        Task SaveDocumentAsync(Document document);
        Task DeleteAsync(int id);
        Task<bool> HasDocumentsForClaimAsync(int claimId); // You were missing this earlier
    }
}
