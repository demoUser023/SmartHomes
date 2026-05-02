using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHomes.Areas.Admin.ViewModels;
using SmartHomes.DataAccess;
using SmartHomes.Models.Domain;

namespace SmartHomes.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class PropertiesController : Controller
    {
        private readonly SmartHomeDbContext _context;

        public PropertiesController(SmartHomeDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string filter = "all")
        {
            var query = _context.Homes.Include(h => h.Owner).AsQueryable();

            query = filter switch
            {
                "pending" => query.Where(h => h.Status == HomeStatus.Pending),
                "approved" => query.Where(h => h.Status == HomeStatus.Approved),
                "rejected" => query.Where(h => h.Status == HomeStatus.Rejected),
                _ => query
            };

            var properties = await query
                .OrderByDescending(h => h.CreatedAt)
                .Select(h => new AdminPropertyViewModel
                {
                    Id = h.Id,
                    Title = h.Title,
                    Province = h.Province,
                    District = h.District,
                    Area = h.Area,
                    Price = h.Price,
                    Bedrooms = h.Bedrooms,
                    Bathrooms = h.Bathrooms,
                    AreaSize = h.AreaSize,
                    IsForRent = h.IsForRent,
                    Status = h.Status,
                    RejectionReason = h.RejectionReason,
                    VerifiedAt = h.VerifiedAt,
                    CreatedAt = h.CreatedAt,
                    OwnerName = h.Owner.FullName,
                    OwnerEmail = h.Owner.Email,
                    CoverImagePath = h.CoverImagePath
                }).ToListAsync();

            var vm = new AdminPropertyListViewModel
            {
                Properties = properties,
                TotalCount = properties.Count,
                Filter = filter
            };

            ViewData["Title"] = "Properties";
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            var home = await _context.Homes.FindAsync(id);
            if (home == null) return NotFound();

            home.Status = HomeStatus.Approved;
            home.RejectionReason = null;
            home.VerifiedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            TempData["Success"] = $"'{home.Title}' has been approved.";
            return RedirectToAction("Index", new { filter = "pending" });
        }

        [HttpPost]
        public async Task<IActionResult> Reject(int id, string reason)
        {
            var home = await _context.Homes.FindAsync(id);
            if (home == null) return NotFound();

            home.Status = HomeStatus.Rejected;
            home.RejectionReason = reason;
            home.VerifiedAt = null;

            await _context.SaveChangesAsync();
            TempData["Error"] = $"'{home.Title}' has been rejected.";
            return RedirectToAction("Index", new { filter = "pending" });
        }
    }
}