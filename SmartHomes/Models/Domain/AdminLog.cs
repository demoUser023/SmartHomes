namespace SmartHomes.Models.Domain
{
    public class AdminLog
    {
        public int Id { get; set; }
        public string AdminId { get; set; }          // who did it
        public string Action { get; set; }           // "Verified", "Rejected", "Banned"
        public string TargetType { get; set; }       // "Property", "User"
        public int? TargetId { get; set; }           // which property/user
        public string? Notes { get; set; }           // rejection reason etc.
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public AppUser Admin { get; set; }
    }
}
