using Health_Insurance_Claim_Management_System.Models;
using Health_Insurance_Claim_Management_System.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace Health_Insurance_Claim_Management_System.Controllers
{
    [Authorize(Roles = "ADMIN")]
    public class AdminDocumentController : Controller
    {
        private readonly AppDbContext _context;

     
        public AdminDocumentController(AppDbContext context)
        {
            _context = context;
        }

        // GET: AdminDocument
        public async Task<IActionResult> Index()
        {
            var documents = await _context.Documents
                .Include(d => d.User)  // ✅ Include the User (PolicyHolder)
                .Include(d => d.Claim)
                    .ThenInclude(c => c.Policy)
                .Select(doc => new UserDocument
                {
                    DocumentId = doc.DocumentId,
                    PolicyNumber = doc.Claim.Policy.PolicyNumber,
                    PolicyHolderName = doc.User != null ? doc.User.Username : "N/A",
                    Name = doc.DocumentName,
                    DocumentType = doc.DocumentType.ToString(),
                    UploadDate = doc.UploadedDate,
                    Status = doc.Status,
                    Verified = doc.Verified,
                    DocumentPath = "/" + doc.DocumentPath
                })
                .ToListAsync();

            return View(documents);
        }


        [HttpPost]
        public async Task<IActionResult> ToggleVerified(int documentId)
        {
            var doc = await _context.Documents.FindAsync(documentId);
            if (doc != null)
            {
                doc.Verified = !doc.Verified;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Document verification status updated.";
            }
            return RedirectToAction("Index");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "ADMIN")]
        public async Task<IActionResult> UpdateStatus(int DocumentId, string Status)
        {
            var document = await _context.Documents.FindAsync(DocumentId);
            if (document == null)
            {
                TempData["ErrorMessage"] = "Document not found.";
                return RedirectToAction("Index");
            }

            document.Status = Status;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Document status updated successfully.";
            return RedirectToAction("Index");
        }


        // GET: AdminDocument/EditStatus/5
        public async Task<IActionResult> EditStatus(int id)
        {
            var doc = await _context.Documents.FindAsync(id);
            if (doc == null)
                return NotFound();

            var viewModel = new UserDocument
            {
                DocumentId = doc.DocumentId,
                Name = doc.DocumentName,
                Status = doc.Status,
                Verified = doc.Verified
            };

            return View(viewModel);
        }

        // POST: AdminDocument/EditStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditStatus(int id, UserDocument model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var doc = await _context.Documents.FindAsync(id);
            if (doc == null)
                return NotFound();

            doc.Status = model.Status;
            doc.Verified = model.Verified;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Document status updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // POST: AdminDocument/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var doc = await _context.Documents.FindAsync(id);
            if (doc == null)
            {
                TempData["ErrorMessage"] = "Document not found.";
                return RedirectToAction(nameof(Index));
            }

            _context.Documents.Remove(doc);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Document deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}