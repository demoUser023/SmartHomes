namespace SmartHomes.Models.Domain
{
    public class Home
    {
        public int Id { get; set; }

        public string OwnerId { get; set; } = string.Empty;
        public AppUser Owner { get; set; } = null!;

        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public string Province { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;

        public decimal Price { get; set; }  // sale OR monthly rent

        public int Bedrooms { get; set; }
        public int Bathrooms { get; set; }
        public int AreaSize { get; set; }
        public string? CoverImagePath { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public bool IsSold { get; set; } = false;
        public string? BuyerId { get; set; } // FK to AppUser who bought
        public AppUser? Buyer { get; set; }

        public bool IsForRent { get; set; } // true = rent, false = sale
        public HomeStatus Status { get; set; } = HomeStatus.Pending;
        public string? RejectionReason { get; set; }
        public DateTime? VerifiedAt { get; set; }


        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public RentPeriod? RentPeriod { get; set; }
        public ICollection<Rental> RentalHomes { get; set; } = new List<Rental>();
    }
    public enum HomeStatus
    {
        Pending,
        Approved,
        Rejected
    }

}
