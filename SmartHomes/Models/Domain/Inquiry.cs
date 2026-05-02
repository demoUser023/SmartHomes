namespace SmartHomes.Models.Domain
{
    public class Inquiry
    {
        public int Id { get; set; }
        public int HomeId { get; set; }
        public Home Home { get; set; }
        public string SenderName { get; set; } = string.Empty;
        public string SenderEmail { get; set; } = string.Empty;
        public string? SenderPhone { get; set; }
        public string Message { get; set; } = string.Empty;
        public bool IsRead { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}