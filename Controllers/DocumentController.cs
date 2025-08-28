using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Health_Insurance_Claim_Management_System.Models;
using Health_Insurance_Claim_Management_System.Services;
using System.Security.Claims;

namespace Health_Insurance_Claim_Management_System.Controllers
{
    [Authorize]
    public class DocumentController : Controller
    {
        private readonly IDocumentService _documentService;
        private readonly IClaimService _claimService;
        private readonly IWebHostEnvironment _env;

        public DocumentController(IClaimService claimService ,IDocumentService documentService, IWebHostEnvironment env)
        {
            _claimService = claimService;
            _documentService = documentService;
            _env = env;
        }

        // Download Policy PDF by Policy Number (used in static downloads)
        public async Task<IActionResult> DownloadPolicyPdf(string policyNumber)
        {
            string fileName = $"{policyNumber}.pdf";
            string path = Path.Combine(_env.WebRootPath, "policies", fileName);

            if (!System.IO.File.Exists(path))
                return NotFound("Policy PDF not found.");

            var fileBytes = await System.IO.File.ReadAllBytesAsync(path);
            return File(fileBytes, "application/pdf", fileName);
        }

        public async Task<IActionResult> MyDocuments(int? claimId)
        {
            var role = HttpContext.Session.GetString("UserRole");
            ViewBag.UserRole = role;

            if (!claimId.HasValue)
            {
                // Get user ID from session
                var userId = HttpContext.Session.GetString("UserId");

                if (role == "POLICYHOLDER")
                {
                    var claims = await _claimService.GetClaimsByPolicyHolderAsync(userId);
                    return View("SelectClaim", claims);
                }
                else if (role == "AGENT" || role == "ADMIN" || role=="CLAIM_ADJUSTER")
                {
                    var allClaims = await _claimService.GetAllClaimsAsync();
                    return View("SelectClaim", allClaims);
                }

                return RedirectToAction("AccessDenied", "Auth");
            }

            var documents = await _documentService.GetDocumentsByClaimIdAsync(claimId.Value);
            ViewBag.ClaimId = claimId;
            return View("ViewClaimDocuments", documents);
        }




        // GET: Upload page for a claim
        [Authorize(Roles = "POLICYHOLDER")]
        public IActionResult Upload(int claimId)
        {
            ViewBag.ClaimId = claimId;
            return View(claimId);
        }

        // POST: Upload form handler
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "POLICYHOLDER")]
        public async Task<IActionResult> Upload(int claimId, IFormFile file, string Description, string DocumentType, string Status, bool Verified)
        {
            if (file == null || file.Length == 0)
            {
                TempData["Error"] = "No file selected.";
                return View(claimId);
            }

            string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", $"claim_{claimId}");
            Directory.CreateDirectory(uploadsFolder);

            string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var agentId = HttpContext.Session.GetString("UserId") ?? "AGN000";
            var userId = HttpContext.Session.GetString("UserId") ?? "USR000";

            var document = new Document
            {
                ClaimId = claimId,
                DocumentName = file.FileName,
                DocumentPath = $"/uploads/claim_{claimId}/{uniqueFileName}",
                DocumentType = Enum.TryParse<DocumentType>(DocumentType, true, out var docTypeParsed) ? docTypeParsed : Models.DocumentType.PDF,
                Description = Description,
                Status = Status,
                Verified = Verified,
                AgentID = agentId,
                UserId = userId,
                UploadedDate = DateTime.Now
            };

            await _documentService.SaveDocumentAsync(document);
            return RedirectToAction("MyDocuments", new { claimId });
        }


        // Helper method
        private static DocumentType GetDocumentType(string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLower();
            return extension switch
            {
                ".pdf" => DocumentType.PDF,
                ".jpg" or ".jpeg" => DocumentType.JPG,
                ".png" => DocumentType.PNG,
                ".doc" or ".docx" => DocumentType.DOC,
                _ => DocumentType.PDF
            };
        }

        // POLICYHOLDER deletes uploaded document
        [HttpPost]
        [Authorize(Roles = "POLICYHOLDER")]
        public async Task<IActionResult> Delete(int id, int claimId)
        {
            var doc = await _documentService.GetDocumentByIdAsync(id);
            if (doc != null)
            {
                string fullPath = Path.Combine(_env.WebRootPath, doc.DocumentPath.TrimStart('/'));
                if (System.IO.File.Exists(fullPath))
                {
                    System.IO.File.Delete(fullPath);
                }
                await _documentService.DeleteAsync(id);
            }

            return RedirectToAction("MyDocuments", new { claimId });
        }
    }
}
