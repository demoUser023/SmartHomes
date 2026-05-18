using SmartHomes.Models.Domain;
using System.ComponentModel.DataAnnotations;

namespace SmartHomes.ViewModels.Rental
{
    // For tenant submitting rental request
    public class RentalRequestViewModel
    {
        public int HomeId { get; set; }
        public string HomeTitle { get; set; } = string.Empty;
        public decimal MonthlyPrice { get; set; }

        [Required]
        public DateTime StartDate { get; set; } = DateTime.SpecifyKind(DateTime.Today.AddDays(7), DateTimeKind.Utc);

        [Required]
        public DateTime? EndDate { get; set; } = DateTime.SpecifyKind(DateTime.Today.AddMonths(6), DateTimeKind.Utc);

        [Required]
        public RentalPurpose Purpose { get; set; } = RentalPurpose.Living;

        public string? OtherPurpose { get; set; }

        [MaxLength(500)]
        public string? Message { get; set; }
    }

    // For displaying rental cards in dashboard
    public class RentalCardViewModel
    {
        public int Id { get; set; }
        public int HomeId { get; set; }
        public string HomeTitle { get; set; } = string.Empty;
        public string HomeLocation { get; set; } = string.Empty;
        public string? HomeCoverImage { get; set; }

        public string TenantName { get; set; } = string.Empty;
        public string TenantEmail { get; set; } = string.Empty;
        public string? TenantPhone { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public decimal Price { get; set; }
        public RentPeriod RentPeriod { get; set; }
        public RentalPurpose Purpose { get; set; }
        public string? Message { get; set; }
        public RentalStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public int AffordabilityScore { get; set; }

        public string PriceDisplay => RentPeriod == RentPeriod.Monthly
    ? $"Rs. {Price:N0}/month"
    : $"Rs. {Price:N0}/year";

        public string DurationDisplay => EndDate.HasValue
    ? $"{StartDate:MMM dd, yyyy} → {EndDate:MMM dd, yyyy}"
    : $"From {StartDate:MMM dd, yyyy} (Open-ended)";

        public string PurposeDisplay => Purpose == RentalPurpose.Other
            ? $"Other: {OtherPurpose}"
            : Purpose.ToString();

        public string? OtherPurpose { get; set; }
    }
}