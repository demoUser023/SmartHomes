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
    public class DashboardController : Controller
    {
        private readonly SmartHomeDbContext _context;

        public DashboardController(SmartHomeDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var vm = new AdminDashboardViewModel
            {
                TotalProperties = await _context.Homes.CountAsync(),
                PendingProperties = await _context.Homes.CountAsync(h => h.Status == HomeStatus.Pending),
                ApprovedProperties = await _context.Homes.CountAsync(h => h.Status == HomeStatus.Approved),
                RejectedProperties = await _context.Homes.CountAsync(h => h.Status == HomeStatus.Rejected),
                TotalUsers = await _context.Users.CountAsync()
            };

            ViewData["Title"] = "Dashboard";
            return View(vm);
        }
    }
}