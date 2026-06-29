using System.ComponentModel.DataAnnotations;

namespace GymManagement.ViewModels.NguoiDung
{
    public class NguoiDungFormViewModel
    {
        public int MaNguoiDung { get; set; }

        [Required(ErrorMessage = "Tên đăng nhập là bắt buộc")]
        [StringLength(50, MinimumLength = 3)]
        [Display(Name = "Tên đăng nhập")]
        public string TenDangNhap { get; set; } = string.Empty;

        [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu ít nhất 6 ký tự")]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu mới")]
        public string? MatKhau { get; set; }

        [Required(ErrorMessage = "Họ tên là bắt buộc")]
        [StringLength(100)]
        [Display(Name = "Họ và tên")]
        public string HoTen { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Display(Name = "Ngày sinh")]
        public DateTime? NgaySinh { get; set; }

        [Display(Name = "Giới tính")]
        public string? GioiTinh { get; set; }

        [RegularExpression(@"^\d{10}$", ErrorMessage = "Số điện thoại phải đúng 10 số")]
        [Display(Name = "Số điện thoại")]
        public string? SoDienThoai { get; set; }

        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [Display(Name = "Email")]
        public string? Email { get; set; }

        [Display(Name = "Vai trò")]
        public string VaiTro { get; set; } = "Member";

        [Display(Name = "Ảnh đại diện")]
        public IFormFile? AnhFile { get; set; }

        public string? AnhDaiDienHienTai { get; set; }
        public bool IsEdit => MaNguoiDung > 0;
    }
}
