using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartHomes.Extensions;
using SmartHomes.Services;
using SmartHomes.ViewModels.Rental;

namespace SmartHomes.Controllers
{
    [Authorize]
    public class RentalController : Controller
    {
        private readonly RentalService _rentalService;

        public RentalController(RentalService rentalService)
        {
            _rentalService = rentalService;
        }

        // Show rental request form
        [HttpGet]
        public IActionResult Request(int homeId, string homeTitle, decimal price)
        {
            var model = new RentalRequestViewModel
            {
                HomeId = homeId,
                HomeTitle = homeTitle,
                MonthlyPrice = price
            };
            return View(model);
        }

        // Submit rental request
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Request(RentalRequestViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var tenantId = User.GetUserId();
            var success = await _rentalService.RequestRentalAsync(model, tenantId);

            if (!success)
            {
                TempData["Error"] = "This property is not available or already has a pending request.";
                return RedirectToAction("Details", "Home", new { id = model.HomeId });
            }

            TempData["Success"] = "Rental request sent! The owner will review it shortly.";
            return RedirectToAction("MyRental");
        }

        // Tenant's rentals
        public async Task<IActionResult> MyRental()
        {
            var tenantId = User.GetUserId();
            var rentals = await _rentalService.GetTenantRentalsAsync(tenantId);
            return View(rentals);
        }

        // Owner approves
        [HttpPost]
        public async Task<IActionResult> Approve(int rentalId)
        {
            var ownerId = User.GetUserId();
            var success = await _rentalService.ApproveRentalAsync(rentalId, ownerId);
            TempData[success ? "Success" : "Error"] = success
                ? "Rental approved successfully!"
                : "Could not approve this rental.";
            return RedirectToAction("MyRentalRequests", "UserDashboard");
        }

        // Owner rejects
        [HttpPost]
        public async Task<IActionResult> Reject(int rentalId)
        {
            var ownerId = User.GetUserId();
            var success = await _rentalService.RejectRentalAsync(rentalId, ownerId);
            TempData[success ? "Success" : "Error"] = success
                ? "Rental rejected."
                : "Could not reject this rental.";
            return RedirectToAction("MyRentalRequests", "UserDashboard");
        }

        // Tenant cancels
        [HttpPost]
        public async Task<IActionResult> Cancel(int rentalId)
        {
            var tenantId = User.GetUserId();
            var success = await _rentalService.CancelRentalAsync(rentalId, tenantId);
            TempData[success ? "Success" : "Error"] = success
                ? "Rental cancelled."
                : "Cannot cancel an already booked rental.";
            return RedirectToAction("MyRentals");
        }
    }
}