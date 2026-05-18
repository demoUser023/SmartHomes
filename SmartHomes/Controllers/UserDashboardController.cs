using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHomes.DataAccess;
using SmartHomes.Extensions;
using SmartHomes.Models.Domain;
using SmartHomes.Services;
using SmartHomes.ViewModels;

namespace SmartHomes.Controllers
{
    [Authorize]
    public class UserDashboardController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SmartHomeDbContext _context;
        private readonly RentalService _rentalService;

        private readonly HomeService _homeService;

        public UserDashboardController(
            UserManager<AppUser> userManager,
            SmartHomeDbContext context,
            RentalService rentalService,
            HomeService homeService)
        {
            _userManager = userManager;
            _context = context;
            _rentalService = rentalService;
            _homeService = homeService;
        }
        public IActionResult Index()
        {
            // Redirect to MyProfile by default when user clicks dashboard
            return RedirectToAction("MyProfile");
        }

        public async Task<IActionResult> MyProfile()
        {
            var user = await _userManager.GetUserAsync(User);
            if(user == null)
            {
                return NotFound();
            }
            var model = new MyProfileViewModel
            {
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Province = user.Province,
                District = user.District,
                City = user.City,
                ProfileImagePath = user.ProfileImagePath
            };
            return View(model);
        }

        //Post
        //Property
        //[ServiceFilter(typeof(ProfileCompletionFilter))]
        public IActionResult PostProperty()
        {
            return View(new PostHomeViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PostProperty(PostHomeViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (model.Latitude == null || model.Longitude == null)
            {
                ModelState.AddModelError("", "Please select location from map.");
                return View(model);
            }

            string? imagePath = null;

            // Handle Image
            if (model.Images != null && model.Images.Length > 0)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                var extension = Path.GetExtension(model.Images.FileName).ToLower();

                if (!allowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError("", "Only JPG, PNG, WEBP images are allowed.");
                    return View(model);
                }

                if (model.Images.Length > 5 * 1024 * 1024) // 5MB
                {
                    ModelState.AddModelError("", "Image must be less than 5MB.");
                    return View(model);
                }

                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/properties");

                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = Guid.NewGuid().ToString() + extension;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.Images.CopyToAsync(stream);
                }

                imagePath = "/images/properties/" + uniqueFileName;
            }

            await _homeService.CreateHomeAsync(model, User.GetUserId(), imagePath);
            return RedirectToAction("MyProperties");
        }

        [HttpGet]
        public async Task<IActionResult> ReverseGeocode(double lat, double lng)
        {
            using var httpClient = new HttpClient();

            // Required by Nominatim
            httpClient.DefaultRequestHeaders.Add("User-Agent", "SmartHomesApp");

            var url = $"https://nominatim.openstreetmap.org/reverse?lat={lat}&lon={lng}&format=json&accept-language=en";

            var response = await httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return BadRequest("Geocoding failed");

            var json = await response.Content.ReadAsStringAsync();

            return Content(json, "application/json");
        }

        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return NotFound();

            var model = new UserEditProfileViewModel
            {
                FullName = user.FullName,
                Email = user.Email!,
                PhoneNumber = user.PhoneNumber,
                Province = user.Province,
                District = user.District,
                City = user.City,
                ExistingProfileImagePath = user.ProfileImagePath
            };

            return View(model); // ✅ NOT EMPTY
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(UserEditProfileViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Get the currently logged-in user
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return NotFound();

            // Check if the email was changed
            if (!string.Equals(user.Email, model.Email, StringComparison.OrdinalIgnoreCase))
            {
                var existingUser = await _userManager.FindByEmailAsync(model.Email);
                if (existingUser != null)
                {
                    ModelState.AddModelError("Email", "This email is already taken.");
                    return View(model);
                }

                user.Email = model.Email;
            }

            // Update other fields
            user.FullName = model.FullName;
            user.PhoneNumber = model.PhoneNumber;
            user.Province = model.Province;
            user.District = model.District;
            user.City = model.City;

            // Handle profile image upload
            if (model.ProfileImage != null && model.ProfileImage.Length > 0)
            {
                // Generate a unique filename
                var fileName = $"{Guid.NewGuid()}_{model.ProfileImage.FileName}";
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/profiles");

                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await model.ProfileImage.CopyToAsync(stream);
                }

                // Optionally delete old image
                if (!string.IsNullOrEmpty(user.ProfileImagePath))
                {
                    var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", user.ProfileImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                // Save new path
                user.ProfileImagePath = $"/images/profiles/{fileName}";
            }

            // Update user
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);

                return View(model);
            }

            TempData["Success"] = "Profile updated successfully!";
            return RedirectToAction("MyProfile");
        }

        public async Task<IActionResult> MyProperties()
        {
            var userId = User.GetUserId();

            var properties = await _context.Homes
                .Where(h => h.OwnerId == userId)
                .OrderByDescending(h => h.CreatedAt)
                .Select(h => new MyPropertyViewModel
                {
                    Id = h.Id,
                    Title = h.Title,
                    Location = $"{h.Area}, {h.District}",
                    Price = h.Price,
                    IsForRent = h.IsForRent,
                    Status = h.Status,
                    RejectionReason = h.RejectionReason,
                    CreatedAt = h.CreatedAt,
                    CoverImagePath = h.CoverImagePath,
                    IsSold = h.IsSold,
                })
                .ToListAsync();

            return View(properties);
        }

        public async Task<IActionResult> MyInquiries()
        {
            var userId = User.GetUserId();

            // Get all inquiries for properties owned by this user
            var inquiries = await _context.Inquiries
                .Include(i => i.Home)
                .Where(i => i.Home.OwnerId == userId)
                .OrderByDescending(i => i.CreatedAt)
                .Select(i => new InquiryCardViewModel
                {
                    Id = i.Id,
                    HomeId = i.HomeId,
                    HomeTitle = i.Home.Title,
                    SenderName = i.SenderName,
                    SenderEmail = i.SenderEmail,
                    SenderPhone = i.SenderPhone,
                    Message = i.Message,
                    IsRead = i.IsRead,
                    CreatedAt = i.CreatedAt
                })
                .ToListAsync();

            // Mark all as read
            var unread = await _context.Inquiries
                .Where(i => i.Home.OwnerId == userId && !i.IsRead)
                .ToListAsync();

            unread.ForEach(i => i.IsRead = true);
            await _context.SaveChangesAsync();

            return View(inquiries);
        }
        public async Task<IActionResult> MySentInquiries()
        {
            // Match by email since sender might not be logged in
            var userEmail = User.Identity?.Name;

            var inquiries = await _context.Inquiries
                .Include(i => i.Home)
                .Where(i => i.SenderEmail == userEmail)
                .OrderByDescending(i => i.CreatedAt)
                .Select(i => new InquiryCardViewModel
                {
                    Id = i.Id,
                    HomeId = i.HomeId,
                    HomeTitle = i.Home.Title,
                    Message = i.Message,
                    IsRead = i.IsRead,
                    CreatedAt = i.CreatedAt
                })
                .ToListAsync();

            return View(inquiries);
        }
        // Owner sees incoming rental requests
        public async Task<IActionResult> MyRentalRequests()
        {
            var userId = User.GetUserId();
            var rentals = await _rentalService.GetOwnerRentalsAsync(userId);
            return View(rentals);
        }

        [HttpPost]
        public async Task<IActionResult> MarkAsSold(int id)
        {
            var userId = User.GetUserId();
            var home = await _context.Homes
                .FirstOrDefaultAsync(h => h.Id == id && h.OwnerId == userId);

            if (home == null) return NotFound();

            home.IsSold = true;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"'{home.Title}' marked as sold!";
            return RedirectToAction("MyProperties");
        }
        // Add more actions here easily:
        // public IActionResult MyProperties() => View();
        // public IActionResult Favorites() => View();
        // public IActionResult Settings() => View();
    }
}
