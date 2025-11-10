using Microsoft.AspNetCore.Mvc;
using packing.Data;
using packing.Models;

namespace packing.Controllers
{
    public class CareersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public CareersController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }


        [HttpGet]
        public IActionResult Apply()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Apply(JobApplication model, IFormFile CvFile)
        {
            if (ModelState.IsValid)
            {
                if (CvFile != null && CvFile.Length > 0)
                {
                    var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads/cv");
                    Directory.CreateDirectory(uploadsFolder);

                    var filePath = Path.Combine(uploadsFolder, Path.GetFileName(CvFile.FileName));
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await CvFile.CopyToAsync(stream);
                    }

                    model.CvFilePath = "/uploads/cv/" + Path.GetFileName(CvFile.FileName);
                }

                _context.JobApplications.Add(model);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Your application has been submitted successfully!";
                return RedirectToAction("Apply");
            }

            return View(model);
        }
    }
}
