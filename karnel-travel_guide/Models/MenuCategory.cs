//using karnel_travel_guide.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
//using YourApp.Models;

//namespace YourApp.Models
namespace karnel_travel_guide.Models
{
    public class MenuCategory
    {
        [Key]
        public int MenuCategoryId { get; set; }

        [Required, MaxLength(100)]
        public string CategoryName { get; set; } = string.Empty;  // e.g. "Starters & Appetizers"

        // Foreign Key → Restaurant
        [ForeignKey("Restaurant")]
        public int RestaurantId { get; set; }

        // Navigation property: Many Categories → One Restaurant
        public Restaurant? Restaurant { get; set; }

        // Navigation property: One Category has many MenuItems
        public ICollection<MenuItem> MenuItems { get; set; } = new List<MenuItem>();
    }
}