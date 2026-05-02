using SmartHomes.Models.Domain;

namespace SmartHomes.Areas.Admin.ViewModels
{
    public class AdminPropertyViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Province { get; set; }
        public string District { get; set; }
        public string Area { get; set; }
        public decimal Price { get; set; }
        public int Bedrooms { get; set; }
        public int Bathrooms { get; set; }
        public int AreaSize { get; set; }
        public bool IsForRent { get; set; }
        public HomeStatus Status { get; set; }
        public string? RejectionReason { get; set; }
        public DateTime? VerifiedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public string OwnerName { get; set; }
        public string OwnerEmail { get; set; }
        public string? CoverImagePath { get; set; }

        public string PriceDisplay => $"Rs. {Price:N0}";
        public string Location => $"{Area}, {District}, {Province}";
    }

    public class AdminPropertyListViewModel
    {
        public List<AdminPropertyViewModel> Properties { get; set; } = new();
        public int TotalCount { get; set; }
        public string Filter { get; set; } = "all";
    }
}