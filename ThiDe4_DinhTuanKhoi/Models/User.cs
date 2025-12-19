using System.ComponentModel.DataAnnotations;

namespace ThiDe4_DinhTuanKhoi.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Username không được để trống")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Username phải từ 3-50 ký tự")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password không được để trống")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Password phải từ 3-50 ký tự")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public string Role { get; set; } = "User";
    }
}