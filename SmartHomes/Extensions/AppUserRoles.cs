    using global::SmartHomes.Models.Domain;
    using Microsoft.EntityFrameworkCore;
using SmartHomes.DataAccess;
using SmartHomes.Models.Domain;
    using System;

    namespace SmartHomes.Extensions
    {
        public static class AppUserRoles
        {
            // Check if user owns at least one home
            public static async Task<bool> IsOwnerAsync(this AppUser user, SmartHomeDbContext context)
            {
                if (user == null) return false;
                return await context.Homes.AnyAsync(h => h.OwnerId == user.Id);
            }

            // Check if user has any approved rental (active tenant)
            public static async Task<bool> IsTenantAsync(this AppUser user, SmartHomeDbContext context)
            {
                if (user == null) return false;
                return await context.Rentals
                    .AnyAsync(r => r.TenantId == user.Id && r.Status == RentalStatus.Booked);
            }

            // Check if user is a seeker (has pending rental requests)
            public static async Task<bool> IsSeekerAsync(this AppUser user, SmartHomeDbContext context)
            {
                if (user == null) return false;
                return await context.Rentals
                    .AnyAsync(r => r.TenantId == user.Id && r.Status == RentalStatus.Pending);
            }

            // Check if user owns homes that are currently listed for rent or sale (landlord)
            public static async Task<bool> IsLandlordAsync(this AppUser user, SmartHomeDbContext context)
            {
                if (user == null) return false;
                return await context.Homes
                    .AnyAsync(h => h.OwnerId == user.Id && !h.IsSold);
            }

            // Check if user has bought any home
            public static async Task<bool> IsBuyerAsync(this AppUser user, SmartHomeDbContext context)
            {
                if (user == null) return false;
                return await context.Homes
                    .AnyAsync(h => h.BuyerId == user.Id);
            }
        }
    }


