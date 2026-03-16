using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace karnel_travel_guide.Models
{
    public class Destination
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Destination name is required")]
        [StringLength(100)]
        [Column(TypeName = "Varchar(100)")]
        public string Destination_Name { get; set; }

        [StringLength(500)]
        [Column(TypeName = "Varchar(500)")]
        public string Description { get; set; } = string.Empty;

        // ✅ Main featured image (single)
        [NotMapped]
        public IFormFile MainImage { get; set; }

        // ✅ Multiple gallery images
        [NotMapped]
        public List<IFormFile> Destination_Images { get; set; }

        // Stored URLs in DB
        [Column(TypeName = "Varchar(1000)")]
        public string Destination_Images_Urls { get; set; } = string.Empty;

        [Column(TypeName = "Varchar(255)")]
        public string MainImage_Url { get; set; } = string.Empty; // URL for main image

        [Range(0.01, 999999.99, ErrorMessage = "Price must be greater than 0")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; } = 0;

        [StringLength(200)]
        [Column(TypeName = "Varchar(200)")]
        public string Location { get; set; } = string.Empty;

        [StringLength(100)]
        [Column(TypeName = "Varchar(100)")]
        public string Province { get; set; } = string.Empty;

        [StringLength(50)]
        [Column(TypeName = "Varchar(50)")]
        public string Duration { get; set; } = string.Empty;

        [StringLength(50)]
        [Column(TypeName = "Varchar(50)")]
        public string GroupSize { get; set; } = string.Empty;

        [StringLength(100)]
        [Column(TypeName = "Varchar(100)")]
        public string Language { get; set; } = string.Empty;

        [StringLength(200)]
        [Column(TypeName = "Varchar(200)")]
        public string Transport { get; set; } = string.Empty;

        [Range(1, 365)]
        public int Days { get; set; }

        // ✅ Admin & real-world controls
        [Column(TypeName = "Varchar(20)")]
        public string Status { get; set; } = "Active"; // Active, Inactive, Pending

        public bool IsFeatured { get; set; } = false; // Show on homepage

        // ✅ Audit fields
        [Column(TypeName = "DateTime")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column(TypeName = "DateTime")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}