using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Identity;
using SmartHomes.Models.Domain;
using System.Threading.Tasks;
namespace SmartHomes;
public class ProfileCompletionFilter : IAsyncActionFilter
{
    private readonly UserManager<AppUser> _userManager;

    public ProfileCompletionFilter(UserManager<AppUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        // Get current user
        var user = await _userManager.GetUserAsync(context.HttpContext.User);

        if (user != null)
        {
            // Compute profile completeness
            bool isComplete = !string.IsNullOrWhiteSpace(user.FullName)
                            && !string.IsNullOrWhiteSpace(user.Email)
                            && !string.IsNullOrWhiteSpace(user.PhoneNumber)
                            && !string.IsNullOrWhiteSpace(user.Province)
                            && !string.IsNullOrWhiteSpace(user.District)
                            && !string.IsNullOrWhiteSpace(user.City);

            if (!isComplete)
            {
                context.Result = new RedirectToActionResult("EditProfile", "UserDashboard", null);
                return;
            }

        }

        // Continue to the action
        await next();
    }
}
