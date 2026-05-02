using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using SmartHomes.Models.Domain;
using System.Threading.Tasks;

namespace SmartHomes
{
    public class ProfileCompletionFilter : IAsyncActionFilter
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly ITempDataDictionaryFactory _tempDataFactory;

        public ProfileCompletionFilter(
            UserManager<AppUser> userManager,
            ITempDataDictionaryFactory tempDataFactory)
        {
            _userManager = userManager;
            _tempDataFactory = tempDataFactory;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Get current user
            var user = await _userManager.GetUserAsync(context.HttpContext.User);

            if (user != null)
            {
                // Check profile completeness
                bool isComplete = !string.IsNullOrWhiteSpace(user.FullName)
                               && !string.IsNullOrWhiteSpace(user.Email)
                               && !string.IsNullOrWhiteSpace(user.PhoneNumber)
                               && !string.IsNullOrWhiteSpace(user.Province)
                               && !string.IsNullOrWhiteSpace(user.District)
                               && !string.IsNullOrWhiteSpace(user.City);

                if (!isComplete)
                {
                    // Create TempData instance
                    var tempData = _tempDataFactory.GetTempData(context.HttpContext);

                    // Set message
                    tempData["Error"] = "You need to complete your profile before posting a property.";

                    // Redirect to Edit Profile
                    context.Result = new RedirectToActionResult("EditProfile", "UserDashboard", null);
                    return;
                }
            }

            // Continue if profile is complete
            await next();
        }
    }
}