using Microsoft.AspNetCore.Identity;

namespace SmartHomes.Models.Domain
{
    public class AppUser : IdentityUser
    {
            public string FullName { get; set; } =string.Empty;
            public string? ProfileImagePath { get; set; }
              public string? Province { get;set;  }
            public string? District { get; set; }
            public string? City { get; set; }
            public bool IsActive { get; set; } = true;
    }
}