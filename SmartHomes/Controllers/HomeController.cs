using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHomes.DataAccess;
using SmartHomes.Models;
using SmartHomes.ViewModels;
using System.Diagnostics;

namespace SmartHomes.Controllers
{
    public class HomeController : Controller
    {
        private readonly SmartHomeDbContext _context;

        public HomeController(SmartHomeDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = new HomePageViewModel();

            var homes = await _context.Homes
                .Include(h => h.Owner)
                .OrderByDescending(h => h.CreatedAt)
                .Take(6)
                .ToListAsync();

            viewModel.FeaturedHomes = homes.Select(h => new HomeCardViewModel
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
                CoverImagePath = h.CoverImagePath,
                IsForRent = h.IsForRent,
                IsSold = h.IsSold,
                OwnerName = h.Owner?.UserName ?? "Unknown",
                OwnerAvatarUrl = h.Owner?.ProfileImagePath
            }).ToList();

            viewModel.Stats = new HomeStatsViewModel
            {
                TotalProperties = await _context.Homes.CountAsync(),
                HappyCustomers = await _context.Users.CountAsync(),
                AverageRating = 4.8m
            };

            return View(viewModel);
        }


        public async Task<IActionResult> Details(int id)
        {
            var home = await _context.Homes
                .Include(h => h.Owner)
                .FirstOrDefaultAsync(h => h.Id == id);

            if (home == null)
            {
                return NotFound();
            }

            return View(home);
        }

        public IActionResult Search(string location, string propertyType, string priceRange,
                                    int? bedrooms, int? bathrooms, int? minArea, int? maxArea, bool isForRent = false)
        {
            // Implement search logic here
            // This will be used when the search form is submitted
            return RedirectToAction("SearchResults", new
            {
                location,
                propertyType,
                priceRange,
                bedrooms,
                bathrooms,
                minArea,
                maxArea,
                isForRent
            });
        }

        public async Task<IActionResult> SearchResults(string location, string propertyType, string priceRange,
                                                       int? bedrooms, int? bathrooms, int? minArea, int? maxArea, bool isForRent = false)
        {
            var query = _context.Homes
                .Include(h => h.Owner)
                .Where(h => h.IsVerified && !h.IsSold)
                .AsQueryable();

            // Apply filters
            query = query.Where(h => h.IsForRent == isForRent);

            if (!string.IsNullOrEmpty(location))
            {
                query = query.Where(h =>
                    h.Province.Contains(location) ||
                    h.District.Contains(location) ||
                    h.Area.Contains(location));
            }

            if (bedrooms.HasValue)
            {
                query = query.Where(h => h.Bedrooms >= bedrooms.Value);
            }

            if (bathrooms.HasValue)
            {
                query = query.Where(h => h.Bathrooms >= bathrooms.Value);
            }

            if (minArea.HasValue)
            {
                query = query.Where(h => h.AreaSize >= minArea.Value);
            }

            if (maxArea.HasValue)
            {
                query = query.Where(h => h.AreaSize <= maxArea.Value);
            }

            var results = await query.ToListAsync();
            return View(results);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
