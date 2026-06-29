using System.ComponentModel.DataAnnotations;

namespace GymManagement.Models
{
    public class NguoiDung
    {
        [Key]
        public int MaNguoiDung { get; set; }

        [Required(ErrorMessage = "Tên đăng nhập là bắt buộc")]
        [StringLength(50, ErrorMessage = "Tên đăng nhập tối đa 50 ký tự")]
        public string TenDangNhap { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mật khẩu là bắt buộc")]
        [StringLength(256)]
        public string MatKhau { get; set; } = string.Empty;

        [Required(ErrorMessage = "Họ tên là bắt buộc")]
        [StringLength(100, ErrorMessage = "Họ tên tối đa 100 ký tự")]
        public string HoTen { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime? NgaySinh { get; set; }

        [StringLength(10)]
        public string? GioiTinh { get; set; }

        [RegularExpression(@"^\d{10}$", ErrorMessage = "Số điện thoại phải đúng 10 số")]
        [StringLength(10)]
        public string? SoDienThoai { get; set; }

        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [StringLength(100)]
        public string? Email { get; set; }

        [StringLength(255)]
        public string? AnhDaiDien { get; set; }

        [Required]
        [StringLength(10)]
        public string VaiTro { get; set; } = "Member";

        public DateTime NgayTao { get; set; } = DateTime.Now;

        public bool DaXoa { get; set; } = false;

        // Navigation properties
        public ICollection<DangKyGoi> DangKyGois { get; set; } = new List<DangKyGoi>();
        public ICollection<YeuThich> YeuThichs { get; set; } = new List<YeuThich>();
    }
}
