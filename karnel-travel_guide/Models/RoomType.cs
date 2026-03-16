using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace karnel_travel_guide.Models
{
    public class RoomType
    {
        [Key]
        public int Id { get; set; }

        // ── Hotel Foreign Key ─────────────────────────────────────────
        [ForeignKey("Hotel")]
        public int HotelId { get; set; }
        public Hotel? Hotel { get; set; }

        // ── Room Info ─────────────────────────────────────────────────
        [Required(ErrorMessage = "Room name is required")]
        [Column(TypeName = "Varchar(100)")]
        [StringLength(100)]
        public string RoomName { get; set; } = string.Empty;  // e.g. Deluxe Room, Executive Suite

        [Column(TypeName = "Varchar(500)")]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Column(TypeName = "decimal(10,2)")]
        [Range(0.01, 999999.99, ErrorMessage = "Price must be greater than 0")]
        public decimal PricePerNight { get; set; } = 0;

        [Range(1, 20)]
        public int MaxGuests { get; set; } = 2;

        [Range(1, 1000)]
        public int RoomSizeM2 { get; set; } = 25;           // Size in m²

        [Range(1, 100)]
        public int TotalRooms { get; set; } = 1;             // Total available rooms

        // ── Bed Info ──────────────────────────────────────────────────
        [Column(TypeName = "Varchar(100)")]
        public string BedType { get; set; } = string.Empty;  // e.g. 1 King Bed, 2 Twin Beds

        // ── Features / Amenities ──────────────────────────────────────
        public bool HasWifi { get; set; } = true;
        public bool HasAC { get; set; } = true;
        public bool HasTV { get; set; } = true;
        public bool HasBalcony { get; set; } = false;
        public bool HasJacuzzi { get; set; } = false;
        public bool HasKitchenette { get; set; } = false;
        public bool HasCityView { get; set; } = false;
        public bool HasBreakfast { get; set; } = false;

        // ── Room Image ────────────────────────────────────────────────
        [NotMapped]
        public IFormFile? RoomImage { get; set; }

        [Column(TypeName = "Varchar(255)")]
        public string RoomImage_Url { get; set; } = string.Empty;

        // ── Status ────────────────────────────────────────────────────
        public string Status { get; set; } = "Available";    // Available, Unavailable

        // ── Timestamps ────────────────────────────────────────────────
        [Column(TypeName = "DateTime")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column(TypeName = "DateTime")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}