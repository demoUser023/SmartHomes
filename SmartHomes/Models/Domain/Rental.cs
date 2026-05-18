namespace SmartHomes.Models.Domain
{
    public class Rental
    {
        public int Id { get; set; }

        public int HomeId { get; set; }
        public Home Home { get; set; } = null!;

        public string TenantId { get; set; } = string.Empty;
        public AppUser Tenant { get; set; } = null!;

        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public decimal Price { get; set; }
        public RentPeriod RentPeriod { get; set; } = RentPeriod.Monthly;

        public RentalPurpose Purpose { get; set; } = RentalPurpose.Living;
        public string? OtherPurpose { get; set; }

        public string? Message { get; set; }
        public RentalStatus Status { get; set; } = RentalStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ApprovedAt { get; set; }
        public int AffordabilityScore { get; set; }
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
        Yearly = 2
    }

    public enum RentalStatus
    {
        Pending = 1,
        Booked = 2,
        Rejected = 3,
        Expired = 4,
        Cancelled = 5
    }
}