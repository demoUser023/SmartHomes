using System.ComponentModel.DataAnnotations;

namespace SmartHomes.ViewModels
{
    public class InquiryViewModel
    {
        public int HomeId { get; set; }
        public string HomeTitle { get; set; } = string.Empty;

        [Required]
        public string SenderName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string SenderEmail { get; set; } = string.Empty;

        public string? SenderPhone { get; set; }

        [Required, MinLength(10, ErrorMessage = "Message must be at least 10 characters.")]
        public string Message { get; set; } = string.Empty;
    }

    public class InquiryCardViewModel
    {
        public int Id { get; set; }
        public string HomeTitle { get; set; } = string.Empty;
        public int HomeId { get; set; }
        public string SenderName { get; set; } = string.Empty;
        public string SenderEmail { get; set; } = string.Empty;
        public string? SenderPhone { get; set; }
        public string Message { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}