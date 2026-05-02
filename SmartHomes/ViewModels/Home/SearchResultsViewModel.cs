namespace SmartHomes.ViewModels.Home
{
    public class SearchResultsViewModel
    {
        public List<HomeCardViewModel> SearchResults { get; set; } = new();
        public string? SearchLocation { get; set; }
        public string? SearchPriceRange { get; set; }
        public int? SearchBedrooms { get; set; }
        public int? SearchBathrooms { get; set; }
        public int? SearchMinArea { get; set; }
        public int? SearchMaxArea { get; set; }
        public bool IsForRent { get; set; }
        public int ResultCount { get; set; }
        public int? SearchRentPeriod { get; set; }
        public bool? SearchAvailableOnly { get; set; }

        public string PropertyTypeDisplay => IsForRent ? "Rent" : "Sale";
        public string NoResultsMessage => $"No properties found for {PropertyTypeDisplay}" +
            (!string.IsNullOrEmpty(SearchLocation) ? $" in {SearchLocation}" : "");
    }
}