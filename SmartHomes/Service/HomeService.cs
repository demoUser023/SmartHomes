using Microsoft.EntityFrameworkCore;
using SmartHomes.DataAccess;
using SmartHomes.Models.Domain;
using SmartHomes.ViewModels;
using SmartHomes.ViewModels.Home;

public class HomeService
{
    private readonly SmartHomeDbContext _context;

    public HomeService(SmartHomeDbContext context)
    {
        _context = context;
    }

    public async Task CreateHomeAsync(PostHomeViewModel model, string ownerId, string? imagePath)
    {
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
            RentPeriod = model.IsForRent ? model.RentPeriod : null,

            Latitude = model.Latitude,
            Longitude = model.Longitude,

            CoverImagePath = imagePath,
            OwnerId = ownerId,

            Status = HomeStatus.Pending,
            IsSold = false,
            CreatedAt = DateTime.UtcNow
        };

        _context.Homes.Add(home);
        await _context.SaveChangesAsync();
    }

    public async Task<HomeDetailsViewModel?> GetHomeDetailsAsync(int id)
    {
        var home = await _context.Homes
            .Include(h => h.Owner)
            .FirstOrDefaultAsync(h => h.Id == id);

        if (home == null) return null;

        return new HomeDetailsViewModel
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

            ImagePaths = home.CoverImagePath,

            OwnerName = home.Owner?.FullName ?? "",
            OwnerPhone = home.Owner?.PhoneNumber,
            OwnerEmail = home.Owner?.Email,

            IsForRent = home.IsForRent,
            IsSold = home.IsSold,

            Latitude = home.Latitude,
            Longitude = home.Longitude,

            RentPeriod = home.RentPeriod
        };
    }
}