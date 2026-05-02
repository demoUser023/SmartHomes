using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHomes.DataAccess;
using SmartHomes.Models.Domain;
using SmartHomes.ViewModels;

namespace SmartHomes.Controllers
{
    public class InquiryController : Controller
    {
        private readonly SmartHomeDbContext _context;

        public InquiryController(SmartHomeDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(InquiryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["InquiryError"] = "Please fill in all required fields correctly.";
                return RedirectToAction("Details", "Home", new { id = model.HomeId });
            }

            var inquiry = new Inquiry
            {
                HomeId = model.HomeId,
                SenderName = model.SenderName,
                SenderEmail = model.SenderEmail,
                SenderPhone = model.SenderPhone,
                Message = model.Message,
                CreatedAt = DateTime.UtcNow
            };

            _context.Inquiries.Add(inquiry);
            await _context.SaveChangesAsync();

            TempData["InquirySuccess"] = "Your inquiry has been sent to the owner!";
            return RedirectToAction("Details", "Home", new { id = model.HomeId });
        }
    }
}