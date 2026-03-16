using karnel_travel_guide.Models;

namespace karnel_travel_guide.Models
{
    public class SearchResultsViewModel
    {
        public string Query { get; set; } = "";
        public string ActiveFilter { get; set; } = "all";
        public List<Destination> Destinations { get; set; } = new();
        public List<Hotel> Hotels { get; set; } = new();
        public List<Restaurant> Restaurants { get; set; } = new();
        public List<Resort> Resorts { get; set; } = new();
        public int TotalResults => Destinations.Count + Hotels.Count + Restaurants.Count + Resorts.Count;
        public bool HasResults => TotalResults > 0;
        public bool SearchPerformed { get; set; } = false;
    }
}