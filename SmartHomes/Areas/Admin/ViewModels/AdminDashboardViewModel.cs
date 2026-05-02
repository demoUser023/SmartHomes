namespace SmartHomes.Areas.Admin.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalProperties { get; set; }
        public int PendingProperties { get; set; }
        public int ApprovedProperties { get; set; }
        public int RejectedProperties { get; set; }
        public int TotalUsers { get; set; }
    }
}