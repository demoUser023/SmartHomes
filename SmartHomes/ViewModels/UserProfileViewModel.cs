using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace SmartHomes.ViewModels
{
    public class UserEditProfileViewModel
    {
        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [RegularExpression(@"^[a-zA-Z\s\-]+$")]
        public string Province { get; set; }

        [Required]
        [StringLength(50)]
        [RegularExpression(@"^[a-zA-Z\s\-]+$")]
        public string District { get; set; }

        [Required]
        [StringLength(50)]
        [RegularExpression(@"^[a-zA-Z\s\-]+$")]
        public string City { get; set; }


        public string? ExistingProfileImagePath { get; set; }

        [DataType(DataType.Upload)]
        public IFormFile? ProfileImage { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Phone]
        [StringLength(15)]
        public string PhoneNumber { get; set; 
    }

}
}
