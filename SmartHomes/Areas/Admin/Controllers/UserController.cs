using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHomes.Areas.Admin.ViewModels;
using SmartHomes.DataAccess;

namespace SmartHomes.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly SmartHomeDbContext  _context;

        public UsersController(SmartHomeDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _context.Users
                .Select(u => new AdminUserViewModel
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email,
                    PropertyCount = _context.Homes.Count(h => h.OwnerId == u.Id)
                })
                .OrderBy(u => u.FullName)
                .ToListAsync();

            var vm = new AdminUserListViewModel
            {
                Users = users,
                TotalCount = users.Count
            };

            ViewData["Title"] = "Users";
            return View(vm);
        }
    }
}