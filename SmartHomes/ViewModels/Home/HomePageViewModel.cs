namespace SmartHomes.ViewModels.Home
{
    public class HomePageViewModel
    {
        public List<HomeCardViewModel> FeaturedRentHomes { get; set; } = new();
        public List<HomeCardViewModel> FeaturedSaleHomes { get; set; } = new();
        public HomeStatsViewModel Stats { get; set; } = new HomeStatsViewModel();
        public string? CurrentFilter { get; set; } // "all", "sale", "rent"
    }

    public class HomeCardViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Province { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Bedrooms { get; set; }
        public int Bathrooms { get; set; }
        public int AreaSize { get; set; }
        public string? CoverImagePath { get; set; }
        public bool IsForRent { get; set; }
        public bool IsSold { get; set; }
        public string OwnerName { get; set; } = string.Empty;
        public string? OwnerAvatarUrl { get; set; }

        // Helper properties
        public string Location => $"{Area}, {District}";
        public string PriceDisplay => IsForRent ? $"Rs. {Price:N0}/month" : $"Rs. {Price:N0}";
        public string PropertyType => IsForRent ? "rent" : "sale";
        public string DefaultImage => "/images/default-home.jpg";
    }

    public class HomeStatsViewModel
    {
        public int TotalProperties { get; set; }
        public int HappyCustomers { get; set; }
        public decimal PropertiesClosed { get; set; }
    }
}
