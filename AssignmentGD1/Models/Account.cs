using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AssignmentGD1.Models
{
    public class Account
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PlayerID { get; set; } // Khóa chính (Primary Key)

        [Required]
        [MaxLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [Range(0, int.MaxValue)]
        public int EXP { get; set; }

        [Required]
        // Thuộc tính cần thiết cho AccountController
        public DateTime RegistrationDate { get; set; }

        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(100)]
        public string PasswordHash { get; set; } = string.Empty;

        // --- KHẮC PHỤC LỖI CS1061: 'CurrentMode' ---

        // 1. Khóa ngoại (Foreign Key): Liên kết đến bảng GameMode
        public int CurrentModeID { get; set; }

        // 2. Thuộc tính Navigation (Navigation Property):
        // Cho phép .Include(a => a.CurrentMode) hoạt động trong AccountController.
        [ForeignKey("CurrentModeID")]
        public GameMode CurrentMode { get; set; } = default!;
    }
}