using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;
using Project.Services;

namespace Project.Controllers
{
    public class PrescriptionController : Controller
    {
        private readonly CandidateContext _context;
        private readonly EmailService _emailService;

        public PrescriptionController(CandidateContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        // GET: Prescription/Upload
        public IActionResult Upload()
        {
            return View();
        }

        // POST: Prescription/Upload
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(Prescription prescription, IFormFile prescriptionImage)
        {
            if (ModelState.IsValid)
            {
                // Handle prescription image upload
                if (prescriptionImage != null && prescriptionImage.Length > 0)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "prescriptions");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(prescriptionImage.FileName);
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await prescriptionImage.CopyToAsync(stream);
                    }

                    prescription.PrescriptionImage = "/uploads/prescriptions/" + fileName;
                }

                prescription.Status = "Pending";
                prescription.CreatedAt = DateTime.Now;
                prescription.UpdatedAt = DateTime.Now;

                _context.Prescriptions.Add(prescription);
                await _context.SaveChangesAsync();

                // Send notification email to admin
                await _emailService.SendPrescriptionNotificationToAdminAsync(
                    prescription.CustomerName,
                    prescription.CustomerEmail,
                    prescription.DoctorName,
                    prescription.DoctorLicense,
                    prescription.Id
                );

                TempData["SuccessMessage"] = "Prescription uploaded successfully! We will verify it and contact you soon.";
                return RedirectToAction("Upload");
            }

            return View(prescription);
        }

        // GET: Prescription/Verify/{id}
        public async Task<IActionResult> Verify(int id)
        {
            var prescription = await _context.Prescriptions
                .Include(p => p.PrescriptionItems)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (prescription == null)
            {
                return NotFound();
            }

            return View(prescription);
        }

        // POST: Prescription/Verify
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Verify(int id, string status, string rejectionReason = "")
        {
            var prescription = await _context.Prescriptions.FindAsync(id);
            if (prescription == null)
            {
                return NotFound();
            }

            prescription.Status = status;
            prescription.VerifiedAt = DateTime.Now;
            prescription.UpdatedAt = DateTime.Now;

            if (status == "Rejected")
            {
                prescription.RejectionReason = rejectionReason;
            }
            else if (status == "Verified")
            {
                prescription.VerifiedBy = "Admin"; // In real app, get from session
            }

            await _context.SaveChangesAsync();

            // Send email notification to customer
            await _emailService.SendPrescriptionStatusUpdateEmailAsync(
                prescription.CustomerEmail,
                prescription.CustomerName,
                prescription.Id,
                status,
                rejectionReason
            );

            TempData["SuccessMessage"] = $"Prescription {status.ToLower()} successfully!";
            return RedirectToAction("Index");
        }

        // GET: Prescription/Index (Admin view)
        public async Task<IActionResult> Index()
        {
            var prescriptions = await _context.Prescriptions
                .Include(p => p.PrescriptionItems)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return View(prescriptions);
        }

        // GET: Prescription/Details/{id}
        public async Task<IActionResult> Details(int id)
        {
            var prescription = await _context.Prescriptions
                .Include(p => p.PrescriptionItems)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (prescription == null)
            {
                return NotFound();
            }

            return View(prescription);
        }

        // GET: Prescription/CheckInteractions
        public IActionResult CheckInteractions()
        {
            return View();
        }

        // POST: Prescription/CheckInteractions
        [HttpPost]
        public async Task<IActionResult> CheckInteractions(List<string> medicineNames)
        {
            if (medicineNames == null || medicineNames.Count < 2)
            {
                TempData["ErrorMessage"] = "Please select at least 2 medicines to check interactions.";
                return View();
            }

            var interactions = await _context.MedicineInteractions
                .Where(i => i.IsActive && 
                    (medicineNames.Contains(i.Medicine1Name) && medicineNames.Contains(i.Medicine2Name)))
                .ToListAsync();

            var checkResult = new MedicineInteractionCheck
            {
                MedicineNames = medicineNames,
                Interactions = interactions
            };

            return View("InteractionResults", checkResult);
        }
    }
}
