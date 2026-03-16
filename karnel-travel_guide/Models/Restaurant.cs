using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
//using YourApp.Models;

//namespace YourApp.Models
namespace karnel_travel_guide.Models
{
    public class Restaurant
    {
        [Key]
        public int RestaurantId { get; set; }

        [Required, MaxLength(100)]
        public string Restaurant_Name { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string CuisineType { get; set; } = string.Empty;  // e.g. "Italian Cuisine"

        [MaxLength(200)]
        public string Location { get; set; } = string.Empty;     // e.g. "Makati City, Manila"

        [MaxLength(50)]
        public string OpeningTime { get; set; } = string.Empty;  // e.g. "2:30 PM"

        [MaxLength(50)]
        public string ClosingTime { get; set; } = string.Empty;  // e.g. "11:30 PM"

        [Column(TypeName = "decimal(3,1)")]
        public decimal Rating { get; set; } = 5.0m;             // e.g. 4.8

        // Single image — NotMapped, only used during form submission
        [NotMapped]
        public IFormFile? Restaurant_Image { get; set; }

        // Saved path in DB e.g. "/uploads/restaurants/img.jpg"
        [Column(TypeName = "Varchar(500)")]
        public string Restaurant_Image_Url { get; set; } = string.Empty;

        [Column(TypeName = "Varchar(20)")]
        public string Status { get; set; } = "Active";
        // Active | Inactive | Pending

        [Column(TypeName = "DateTime")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column(TypeName = "DateTime")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        // Navigation property
        public ICollection<MenuCategory> MenuCategories { get; set; } = new List<MenuCategory>();
    }
}