using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace karnel_travel_guide.Models
{
    [Index(nameof(Email), IsUnique = true)]
    public class User
    {
        [Key]
        public int User_id { get; set; }

        [Required(ErrorMessage = "Username is required")]
        [Column(TypeName = "Varchar(100)")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid email address")]  // 🔴 IMPORTANT
        [Column(TypeName = "Varchar(100)")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [Column(TypeName = "Varchar(200)")]
        public string Password { get; set; }

        [NotMapped]
        public string Confirm_Password { get; set; }

        [Column(TypeName = "Varchar(200)")]
        public string User_Type { get; set; } = "user";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        [Column(TypeName = "DateTime")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}