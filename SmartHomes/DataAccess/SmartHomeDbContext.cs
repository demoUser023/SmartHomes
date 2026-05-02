using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SmartHomes.Models.Domain;

namespace SmartHomes.DataAccess
{
    public class SmartHomeDbContext : IdentityDbContext<AppUser>
    {
        public SmartHomeDbContext(DbContextOptions<SmartHomeDbContext> options) : base(options)
        {          
        }
        public DbSet<Home> Homes { get; set; }
        public DbSet<Rental> Rentals { get; set; }
        public DbSet<Inquiry> Inquiries { get; set; }

    }
}
