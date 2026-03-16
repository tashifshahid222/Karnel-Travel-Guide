using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace karnel_travel_guide.Models
{
    public class Resort
    {
        [Key]
        public int Id { get; set; }

        [Column(TypeName = "Varchar(100)")]
        [Required(ErrorMessage = "Resort name is required")]
        [StringLength(100)]
        public string Resort_Name { get; set; }

        [NotMapped]
        public IFormFile? MainImage { get; set; }

        [Column(TypeName = "Varchar(255)")]
        public string MainImage_Url { get; set; } = string.Empty;

        [NotMapped]
        public List<IFormFile> Resort_Images { get; set; }

        [Column(TypeName = "Varchar(1000)")]
        public string Resort_Images_Urls { get; set; } = string.Empty;

        [Column(TypeName = "Varchar(100)")]
        [StringLength(100)]
        public string Category { get; set; } = string.Empty;

        [Column(TypeName = "Varchar(200)")]
        [StringLength(200)]
        public string Location { get; set; } = string.Empty;

        [Column(TypeName = "decimal(10,2)")]
        [Range(0.01, 999999.99, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; } = 0;

        [Column(TypeName = "decimal(3,1)")]
        [Range(0.0, 5.0, ErrorMessage = "Rating must be between 0 and 5")]
        [DisplayFormat(DataFormatString = "{0:0.#}", ApplyFormatInEditMode = true)]
        public decimal Rating { get; set; } = 0;

        [Column(TypeName = "Varchar(500)")]
        [StringLength(500)]
        public string Resort_Description { get; set; } = string.Empty;

        [Column(TypeName = "Varchar(100)")]
        public string RoomType { get; set; } = string.Empty;

        public int MaxGuests { get; set; } = 1;

        [Column(TypeName = "Varchar(50)")]
        public string BedType { get; set; } = string.Empty;

        public int RoomSizeM2 { get; set; } = 0;

        public string Status { get; set; } = "Active";

        [Column(TypeName = "DateTime")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column(TypeName = "DateTime")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}