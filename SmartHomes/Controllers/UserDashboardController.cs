using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartHomes.DataAccess;
using SmartHomes.Extensions;
using SmartHomes.Models.Domain;
using SmartHomes.ViewModels;

namespace SmartHomes.Controllers
{
    [Authorize]
    public class UserDashboardController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SmartHomeDbContext _context;

        public UserDashboardController(UserManager<AppUser> userManager,
                                        SmartHomeDbContext context)
        {
            _userManager = userManager;
            _context = context;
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

            var home = new Home
            {
                Title = model.Title,
                Description = model.Description,
                Province = model.Province,
                District = model.District,
                Area = model.Area,
                Price = model.Price,
                Bedrooms = model.Bedrooms,
                Bathrooms = model.Bathrooms,
                AreaSize = model.AreaSize,
                IsForRent = model.IsForRent,
                IsVerified = false,
                IsSold = false,
                CreatedAt = DateTime.UtcNow,
                OwnerId = User.GetUserId(),
                CoverImagePath = imagePath
            };

            _context.Homes.Add(home);
            await _context.SaveChangesAsync();

            return RedirectToAction("MyProfile");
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


        // Add more actions here easily:
        // public IActionResult MyProperties() => View();
        // public IActionResult Favorites() => View();
        // public IActionResult Settings() => View();
    }
}
