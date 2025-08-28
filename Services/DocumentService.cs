using Health_Insurance_Claim_Management_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Health_Insurance_Claim_Management_System.Services
{
    public class DocumentService : IDocumentService
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public DocumentService(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<bool> HasDocumentsForClaimAsync(int claimId)
        {
            return await _context.Documents.AnyAsync(d => d.ClaimId == claimId);
        }


        public async Task<List<Document>> GetDocumentsByClaimIdAsync(int claimId)
        {
            return await _context.Documents
                .Include(d => d.User)
                .Where(d => d.ClaimId == claimId)
                .OrderByDescending(d => d.UploadedDate)
                .ToListAsync();
        }

        public async Task<Document?> GetDocumentByIdAsync(int id)
        {
            return await _context.Documents.FindAsync(id);
        }

        public async Task SaveDocumentAsync(Document doc)
        {
            _context.Documents.Add(doc);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var doc = await _context.Documents.FindAsync(id);
            if (doc != null)
            {
                var path = Path.Combine(_env.WebRootPath, doc.DocumentPath.TrimStart('/'));
                if (System.IO.File.Exists(path))
                {
                    System.IO.File.Delete(path);
                }

                _context.Documents.Remove(doc);
                await _context.SaveChangesAsync();
            }
        }
    }
}
