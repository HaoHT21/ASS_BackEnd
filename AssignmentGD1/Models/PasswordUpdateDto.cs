using System.ComponentModel.DataAnnotations;

namespace AssignmentGD1.Models
{
    public class PasswordUpdateDto
    {
        [Required(ErrorMessage = "PasswordHash là bắt buộc.")]
        [MinLength(6, ErrorMessage = "PasswordHash phải có ít nhất 6 ký tự.")]
        public string NewPasswordHash { get; set; }
    }
}