using System.ComponentModel.DataAnnotations;

namespace AssignmentGD1.Models
{
    public class Item
    {
        [Key]
        public int ItemID { get; set; }

        // BẮT BUỘC: Tên Item
        [Required(ErrorMessage = "Tên Item là bắt buộc.")]
        public string ItemName { get; set; } = string.Empty;

        // BẮT BUỘC: Giá trị EXP
        [Required(ErrorMessage = "Giá trị EXP là bắt buộc.")]
        [Range(0, int.MaxValue, ErrorMessage = "Giá trị EXP phải không âm.")]
        public int Value { get; set; }

        public string ItemType { get; set; } = string.Empty;
    }
}