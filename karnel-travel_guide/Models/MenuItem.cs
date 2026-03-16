using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace karnel_travel_guide.Models
{
    public class MenuItem
    {
        [Key]
        public int MenuItemId { get; set; }

        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;           // e.g. "Bruschetta Classica"

        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;    // e.g. "Toasted bread with fresh tomatoes..."

        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }                          // e.g. 12.00

        public bool IsVegetarian { get; set; } = false;            // 🌱 badge

        public bool IsChefSpecial { get; set; } = false;           // Chef's Special badge

        public bool IsMostOrdered { get; set; } = false;           // ⭐ Most Ordered badge

        [MaxLength(50)]
        public string SpiceLevel { get; set; } = string.Empty;     // "Medium Spicy" / "Very Spicy" / ""

        public bool IsAvailable { get; set; } = true;

        [Column(TypeName = "DateTime")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column(TypeName = "DateTime")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Foreign Key → MenuCategory
        [ForeignKey("MenuCategory")]
        public int MenuCategoryId { get; set; }

        // Navigation property: Many MenuItems → One Category
        public MenuCategory? MenuCategory { get; set; }
    }
}