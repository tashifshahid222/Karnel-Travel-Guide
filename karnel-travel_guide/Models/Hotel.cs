using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace karnel_travel_guide.Models
{
    public class Hotel
    {
        [Key]
        public int Id { get; set; }

        [Column(TypeName = "Varchar(100)")]
        [Required(ErrorMessage = "Hotel name is required")]
        [StringLength(100)]
        public string Hotel_Name { get; set; }

        [Column(TypeName = "Varchar(200)")]
        [StringLength(200)]
        public string Location { get; set; } = string.Empty;

        [Column(TypeName = "decimal(3,1)")]
        [Range(0.0, 5.0, ErrorMessage = "Rating must be between 0 and 5")]
        [DisplayFormat(DataFormatString = "{0:0.#}", ApplyFormatInEditMode = true)]
        public decimal Rating { get; set; } = 0;

        [NotMapped]
        public List<IFormFile>? Hotel_Images { get; set; }

        [Column(TypeName = "Varchar(1000)")]
        public string Hotel_Images_Urls { get; set; } = string.Empty;

        [NotMapped]
        public IFormFile? MainImage { get; set; }

        [Column(TypeName = "Varchar(255)")]
        public string MainImage_Url { get; set; } = string.Empty;

        [Column(TypeName = "Varchar(500)")]
        [StringLength(500)]
        public string Hotel_Description { get; set; } = string.Empty;

        public TimeSpan CheckInTime { get; set; }
        public TimeSpan CheckOutTime { get; set; }

        public string Status { get; set; } = "Active";

        [Column(TypeName = "DateTime")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column(TypeName = "DateTime")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // ✅ FIX: plural naam — EF Core navigation property convention
        public List<RoomType> RoomTypes { get; set; } = new();
    }
}