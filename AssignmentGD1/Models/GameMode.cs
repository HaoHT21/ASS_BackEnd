using System.ComponentModel.DataAnnotations;

namespace AssignmentGD1.Models
{
    /// <summary>
    /// Model đại diện cho các chế độ chơi của game (Survival, Creative, Hardcore).
    /// </summary>
    public class GameMode
    {
        [Key]
        public int GameModeID { get; set; }

        [Required]
        [MaxLength(50)]
        public string ModeName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
    }
}