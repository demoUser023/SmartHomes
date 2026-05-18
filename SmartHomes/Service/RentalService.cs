using Microsoft.EntityFrameworkCore;
using SmartHomes.DataAccess;
using SmartHomes.Models.Domain;
using SmartHomes.ViewModels.Rental;

namespace SmartHomes.Services
{
    public class RentalService
    {
        private readonly SmartHomeDbContext _context;

        public RentalService(SmartHomeDbContext context)
        {
            _context = context;
        }

        // Tenant requests rental
        public async Task<bool> RequestRentalAsync(RentalRequestViewModel model, string tenantId)
        {
            var home = await _context.Homes.FindAsync(model.HomeId);
            if (home == null || !home.IsForRent || home.IsSold)
                return false;

            var conflict = await _context.Rentals.AnyAsync(r =>
                r.HomeId == model.HomeId &&
                (r.Status == RentalStatus.Pending || r.Status == RentalStatus.Booked));

            if (conflict) return false;

            var rental = new Rental
            {
                HomeId = model.HomeId,
                TenantId = tenantId,
                StartDate = DateTime.SpecifyKind(model.StartDate, DateTimeKind.Utc),
                EndDate = model.EndDate.HasValue
    ? (DateTime?)DateTime.SpecifyKind(model.EndDate.Value, DateTimeKind.Utc)
    : null,
                Price = model.MonthlyPrice,
                RentPeriod = home.RentPeriod ?? RentPeriod.Monthly, // from home, not tenant
                Purpose = model.Purpose,
                OtherPurpose = model.OtherPurpose,
                Message = model.Message,
                Status = RentalStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };
            var tenant = await _context.Users.FindAsync(tenantId);
            rental.AffordabilityScore = ComputeAffordabilityScore(rental, tenant!, home);
            _context.Rentals.Add(rental);
            await _context.SaveChangesAsync();
            return true;
        }

        // Owner approves rental
        public async Task<bool> ApproveRentalAsync(int rentalId, string ownerId)
        {
            var rental = await _context.Rentals
                .Include(r => r.Home)
                .FirstOrDefaultAsync(r => r.Id == rentalId);

            if (rental == null || rental.Home.OwnerId != ownerId)
                return false;

            rental.Status = RentalStatus.Booked;
            rental.ApprovedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        // Owner rejects rental
        public async Task<bool> RejectRentalAsync(int rentalId, string ownerId)
        {
            var rental = await _context.Rentals
                .Include(r => r.Home)
                .FirstOrDefaultAsync(r => r.Id == rentalId);

            if (rental == null || rental.Home.OwnerId != ownerId)
                return false;

            rental.Status = RentalStatus.Rejected;
            await _context.SaveChangesAsync();
            return true;
        }

        // Tenant cancels rental
        public async Task<bool> CancelRentalAsync(int rentalId, string tenantId)
        {
            var rental = await _context.Rentals
                .FirstOrDefaultAsync(r => r.Id == rentalId && r.TenantId == tenantId);

            if (rental == null || rental.Status == RentalStatus.Booked)
                return false;

            rental.Status = RentalStatus.Cancelled;
            await _context.SaveChangesAsync();
            return true;
        }

        // Get all rentals for properties owned by this user
        public async Task<List<RentalCardViewModel>> GetOwnerRentalsAsync(string ownerId)
        {
            return await _context.Rentals
                .Include(r => r.Home)
                .Include(r => r.Tenant)
                .Where(r => r.Home.OwnerId == ownerId)
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new RentalCardViewModel
                {
                    Id = r.Id,
                    HomeId = r.HomeId,
                    HomeTitle = r.Home.Title,
                    HomeLocation = $"{r.Home.Area}, {r.Home.District}",
                    HomeCoverImage = r.Home.CoverImagePath,
                    TenantName = r.Tenant.FullName,
                    TenantEmail = r.Tenant.Email,
                    TenantPhone = r.Tenant.PhoneNumber,
                    StartDate = r.StartDate,
                    EndDate = r.EndDate,
                    Price = r.Price,
                    RentPeriod = r.RentPeriod,
                    Purpose = r.Purpose,
                    OtherPurpose = r.OtherPurpose,
                    Message = r.Message,
                    Status = r.Status,
                    CreatedAt = r.CreatedAt,
                    AffordabilityScore = r.AffordabilityScore
                })
                .ToListAsync();
        }

        // Get all rentals for this tenant
        public async Task<List<RentalCardViewModel>> GetTenantRentalsAsync(string tenantId)
        {
            return await _context.Rentals
                .Include(r => r.Home)
                .Include(r => r.Tenant)
                .Where(r => r.TenantId == tenantId)
                .OrderByDescending(r => r.CreatedAt)
                .Select(r => new RentalCardViewModel
                {
                    Id = r.Id,
                    HomeId = r.HomeId,
                    HomeTitle = r.Home.Title,
                    HomeLocation = $"{r.Home.Area}, {r.Home.District}",
                    HomeCoverImage = r.Home.CoverImagePath,
                    TenantName = r.Tenant.FullName,
                    TenantEmail = r.Tenant.Email,
                    TenantPhone = r.Tenant.PhoneNumber,
                    StartDate = r.StartDate,
                    EndDate = r.EndDate,
                    Price = r.Price,
                    RentPeriod = r.RentPeriod,
                    Purpose = r.Purpose,
                    OtherPurpose = r.OtherPurpose,
                    Message = r.Message,
                    Status = r.Status,
                    CreatedAt = r.CreatedAt,
                    AffordabilityScore = r.AffordabilityScore
                })
                .ToListAsync();
        }
        public int ComputeAffordabilityScore(Rental rental, AppUser tenant, Home home)
        {
            int score = 0;

            // Purpose Fit (max 35)
            score += rental.Purpose switch
            {
                RentalPurpose.Living => 35,
                RentalPurpose.Office => 26,
                RentalPurpose.Sublet => 14,
                RentalPurpose.Other => 5,
                _ => 0
            };

            // Message Quality (max 35)
            var message = (rental.Message ?? "").ToLower();

            if (!string.IsNullOrWhiteSpace(message))
            {
                // Baseline for writing anything
                score += 3;

                // Intent keywords (+8)
                var intentWords = new[] { "looking for", "need", "require", "interested", "searching" };
                if (intentWords.Any(w => message.Contains(w)))
                    score += 8;

                // Duration keywords (+8)
                var durationWords = new[] { "long term", "short term", "months", "years", "permanent" };
                if (durationWords.Any(w => message.Contains(w)))
                    score += 8;

                // Personal info keywords (+8)
                var personalWords = new[] { "family", "couple", "working", "job", "office", "student" };
                if (personalWords.Any(w => message.Contains(w)))
                    score += 8;

                // Responsibility keywords (+8)
                var responsibilityWords = new[] { "maintain", "clean", "careful", "responsible", "quiet", "peaceful" };
                if (responsibilityWords.Any(w => message.Contains(w)))
                    score += 8;
            }

            // Location Proximity (max 30)
            if (tenant.District == home.District)
                score += 30;
            else if (tenant.Province == home.Province)
                score += 15;

            return score;
        }
    }
}