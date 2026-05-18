using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHomes.DataAccess;
using SmartHomes.Models;
using SmartHomes.Models.Domain;
using SmartHomes.ViewModels.Home;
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

            var rentHomes = await _context.Homes
                .Include(h => h.Owner)
                .Where(h => h.Status == HomeStatus.Approved && h.IsForRent && !h.IsSold
                && !_context.Rentals.Any(r => r.HomeId == h.Id && r.Status == RentalStatus.Booked))
                .OrderByDescending(h => h.CreatedAt)
                .Take(4)
                .ToListAsync();

            viewModel.FeaturedRentHomes = rentHomes.Select(MapToCard).ToList();

            var saleHomes = await _context.Homes
                .Include(h => h.Owner)
                .Where(h => h.Status == HomeStatus.Approved && !h.IsForRent && !h.IsSold
                && !_context.Rentals.Any(r => r.HomeId == h.Id && r.Status == RentalStatus.Booked))
                .OrderByDescending(h => h.CreatedAt)
                .Take(4)
                .ToListAsync();

            viewModel.FeaturedSaleHomes = saleHomes.Select(MapToCard).ToList();

            viewModel.Stats = new HomeStatsViewModel
            {
                TotalProperties = await _context.Homes.CountAsync(h => h.Status == HomeStatus.Approved),
                HappyCustomers = await _context.Users.CountAsync(),
                PropertiesClosed = await _context.Homes
    .CountAsync(h => h.IsSold && h.Status == HomeStatus.Approved)
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Rent()
        {
            var homes = await _context.Homes
                .Include(h => h.Owner)
                .Where(h => h.Status == HomeStatus.Approved && h.IsForRent && !h.IsSold
                && !_context.Rentals.Any(r => r.HomeId == h.Id && r.Status == RentalStatus.Booked))
                .OrderByDescending(h => h.CreatedAt)
                .ToListAsync();

            return View(homes.Select(MapToCard).ToList());
        }

        public async Task<IActionResult> Sale()
        {
            var homes = await _context.Homes
                .Include(h => h.Owner)
                .Where(h => h.Status == HomeStatus.Approved && !h.IsForRent && !h.IsSold)
                .OrderByDescending(h => h.CreatedAt)
                .ToListAsync();

            return View(homes.Select(MapToCard).ToList());
        }

        public async Task<IActionResult> Details(int id)
        {
            var home = await _context.Homes
                .Include(h => h.Owner)
                .FirstOrDefaultAsync(h => h.Id == id);

            if (home == null)
                return NotFound();

            var rental = await _context.Rentals
                .Where(r => r.HomeId == id)
                .OrderByDescending(r => r.StartDate)
                .FirstOrDefaultAsync();
            var recommendations = await _context.Homes
    .Include(h => h.Owner)
    .Where(h => h.Id != id
             && h.Status == HomeStatus.Approved
             && !h.IsSold
             && h.IsForRent == home.IsForRent
             && (h.District == home.District
                 || (h.Price >= home.Price * 0.7m
                     && h.Price <= home.Price * 1.3m)))
    .OrderBy(h => h.District == home.District ? 0 : 1)
    .Take(4)
    .ToListAsync();

            var vm = new HomeDetailsViewModel
            {
                Id = home.Id,
                Title = home.Title,
                Description = home.Description,
                Province = home.Province,
                District = home.District,
                Area = home.Area,
                Price = home.Price,
                Bedrooms = home.Bedrooms,
                Bathrooms = home.Bathrooms,
                AreaSize = home.AreaSize,
                OwnerName = home.Owner.FullName,
                OwnerPhone = home.Owner.PhoneNumber,
                OwnerEmail = home.Owner.Email,
                IsForRent = home.IsForRent,
                IsSold = home.IsSold,
                ImagePaths = home.CoverImagePath,
                RentPeriod = home.RentPeriod,
                RentalStatus = rental?.Status.ToString() ?? "Available",
                Recommendations = recommendations.Select(MapToCard).ToList(),
                Latitude = home.Latitude,
                Longitude = home.Longitude,
            };

            return View(vm);
        }

        public IActionResult Search(string location, string priceRange,
                                    int? bedrooms, int? bathrooms, int? minArea, int? maxArea, bool isForRent = false)
        {
            return RedirectToAction("SearchResults", new
            {
                location,
                priceRange,
                bedrooms,
                bathrooms,
                minArea,
                maxArea,
                isForRent
            });
        }

        public async Task<IActionResult> SearchResults(string location, string priceRange,
                                                       int? bedrooms, int? bathrooms, int? minArea, int? maxArea,
                                                       bool isForRent = false, int? rentPeriod = null, bool? availableOnly = true)
        {
            var query = _context.Homes
                .Include(h => h.Owner)
                .Where(h => h.Status == HomeStatus.Approved && !h.IsSold)
                .AsQueryable();

            query = query.Where(h => h.IsForRent == isForRent);

            if (!string.IsNullOrWhiteSpace(location))
            {
                var loc = location.Trim().ToLower();
                query = query.Where(h =>
                    h.Province.ToLower().Contains(loc) ||
                    h.District.ToLower().Contains(loc) ||
                    h.Area.ToLower().Contains(loc));
            }

            if (!string.IsNullOrEmpty(priceRange))
            {
                query = priceRange switch
                {
                    "1" => query.Where(h => h.Price < 5000000),
                    "2" => query.Where(h => h.Price >= 5000000 && h.Price < 10000000),
                    "3" => query.Where(h => h.Price >= 10000000 && h.Price < 20000000),
                    "4" => query.Where(h => h.Price >= 20000000),
                    _ => query
                };
            }

            if (bedrooms.HasValue && bedrooms.Value > 0)
                query = query.Where(h => h.Bedrooms >= bedrooms.Value);

            if (bathrooms.HasValue && bathrooms.Value > 0)
                query = query.Where(h => h.Bathrooms >= bathrooms.Value);

            if (minArea.HasValue && minArea.Value > 0)
                query = query.Where(h => h.AreaSize >= minArea.Value);

            if (maxArea.HasValue && maxArea.Value > 0)
                query = query.Where(h => h.AreaSize <= maxArea.Value);

            if (isForRent && rentPeriod.HasValue)
            {
                query = query.Where(h => (int)h.RentPeriod == rentPeriod.Value);
            }
            if (isForRent)
            {
                var bookedHomeIds = await _context.Rentals
                    .Where(r => r.Status == RentalStatus.Pending
                             || r.Status == RentalStatus.Booked)
                    .Select(r => r.HomeId)
                    .ToListAsync();

                query = query.Where(h => !bookedHomeIds.Contains(h.Id));
            }

            var homes = await query.OrderByDescending(h => h.CreatedAt).ToListAsync();
            var results = homes.Select(MapToCard).ToList();

            var viewModel = new SearchResultsViewModel
            {
                SearchResults = results,
                SearchLocation = location,
                SearchPriceRange = priceRange,
                SearchBedrooms = bedrooms,
                SearchBathrooms = bathrooms,
                SearchMinArea = minArea,
                SearchMaxArea = maxArea,
                IsForRent = isForRent,
                ResultCount = results.Count
            };

            return View(viewModel);
        }
        public IActionResult About() => View();
        public IActionResult Contact() => View();

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        private HomeCardViewModel MapToCard(Home home)
        {
            return new HomeCardViewModel
            {
                Id = home.Id,
                Title = home.Title,
                Price = home.Price,
                District = home.District,
                Area = home.Area,
                AreaSize = home.AreaSize,
                CoverImagePath = home.CoverImagePath,
                IsForRent = home.IsForRent,
                IsSold = home.IsSold,
                OwnerName = home.Owner?.FullName ?? "Unknown",
                OwnerAvatarUrl = home.Owner?.ProfileImagePath
            };
        }

        // Remove this in production!
        public async Task<IActionResult> SearchDebug()
        {
            var all = await _context.Homes.Include(h => h.Owner).ToListAsync();
            var summary = all.Select(h => new
            {
                h.Id,
                h.Title,
                h.Status,
                h.IsSold,
                h.IsForRent,
                h.Province,
                h.District,
                h.Area,
                h.Price,
                h.Bedrooms,
                h.Bathrooms,
                h.AreaSize
            });
            return Json(summary);
        }
    }
}