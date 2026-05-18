using SmartHomes.Models.Domain;

namespace SmartHomes.ViewModels.Home
{
    public class HomeDetailsViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public string Province { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;

        public decimal Price { get; set; }
        public int Bedrooms { get; set; }
        public int Bathrooms { get; set; }
        public int AreaSize { get; set; }

        public string? ImagePaths { get; set; }

        public string OwnerName { get; set; } = string.Empty;
        public string? OwnerPhone { get; set; }
        public string? OwnerEmail { get; set; }

        public bool IsForRent { get; set; }
        public bool IsSold { get; set; }

        // Rental status of current active rental if any
        public string RentalStatus { get; set; } = "Available";

        // Current rental period if home is for rent
        public RentPeriod? RentPeriod { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public List<HomeCardViewModel> Recommendations { get; set; } = new();

        // Helpers
        public string PriceDisplay => IsForRent
            ? RentPeriod == SmartHomes.Models.Domain.RentPeriod.Yearly
                ? $"Rs. {Price:N0}/year"
                : $"Rs. {Price:N0}/month"
            : $"Rs. {Price:N0}";

        public string FullLocation => $"{Area}, {District}, {Province}";
    }
}