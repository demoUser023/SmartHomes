
using SmartHomes.Models.Domain;

namespace SmartHomes.ViewModels
    {
        public class MyPropertyViewModel
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string Location { get; set; }
            public decimal Price { get; set; }
            public bool IsForRent { get; set; }
            public HomeStatus Status { get; set; }
            public string? RejectionReason { get; set; }
            public DateTime CreatedAt { get; set; }
            public string? CoverImagePath { get; set; }
        public bool IsSold { get; set; }


            public string PriceDisplay => $"Rs. {Price:N0}";
        }
    }

