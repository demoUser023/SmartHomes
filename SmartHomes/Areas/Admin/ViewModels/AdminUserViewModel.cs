namespace SmartHomes.Areas.Admin.ViewModels
{
    public class AdminUserViewModel
    {
        public string Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public int PropertyCount { get; set; }
    }

    public class AdminUserListViewModel
    {
        public List<AdminUserViewModel> Users { get; set; } = new();
        public int TotalCount { get; set; }
    }
}