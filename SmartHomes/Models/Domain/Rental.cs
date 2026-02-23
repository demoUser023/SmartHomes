namespace SmartHomes.Models.Domain
{
    using SmartHomes.Models.Domain;

    public class Rental
    {
        public int Id { get; set; }

        // FK to the home being rented
        public int HomeId { get; set; }
        public Home Home { get; set; } = null!;

        // FK to the tenant
        public string TenantId { get; set; } = string.Empty;
        public AppUser Tenant { get; set; } = null!;

        // Rental period
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // Price and time unit
        public decimal Price { get; set; }
        public RentPeriod? RentPeriod { get; set; } // Monthly/Nightly, nullable for Sale homes

        // Why is this rental happening
        public RentalPurpose Purpose { get; set; } = RentalPurpose.Living;

        public string? OtherPurpose { get; set; } // Only if Purpose = Other
        public RentalStatus Status { get; set; } = RentalStatus.Pending;
    }
    public enum RentalPurpose
    {
        Living = 1,
        Office = 2,
        Sublet = 3,
        Other = 4
    }
    public enum RentPeriod
    {
        Monthly = 1,
        Nightly = 2
    }
    public enum RentalStatus
    {
        Available = 1,
        Pending = 2,
        Booked = 3
    }

}