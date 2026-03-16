using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;  // ← yeh add karo

namespace karnel_travel_guide.Models
{
    [NotMapped]  // ← yeh add karo — EF ko batata hai ke yeh DB table nahi hai
    public class MenuCategoryWithItemViewModel
    {
        public int RestaurantId { get; set; }
        public string RestaurantName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category name is required")]
        [MaxLength(100)]
        public string CategoryName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Item name is required")]
        [MaxLength(150)]
        public string Item_Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Item_Description { get; set; } = string.Empty;

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Item_Price { get; set; }

        public bool IsVegetarian { get; set; } = false;
        public bool IsChefSpecial { get; set; } = false;
        public bool IsMostOrdered { get; set; } = false;
        public bool IsAvailable { get; set; } = true;

        [MaxLength(50)]
        public string SpiceLevel { get; set; } = string.Empty;

        [Column(TypeName = "DateTime")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column(TypeName = "DateTime")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}