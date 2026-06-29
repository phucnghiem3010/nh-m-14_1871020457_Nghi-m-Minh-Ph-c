using System.ComponentModel.DataAnnotations;

namespace GymManagement.Models
{
    public class GoiTap
    {
        [Key]
        public int MaGoi { get; set; }

        [Required(ErrorMessage = "Tên gói tập là bắt buộc")]
        [StringLength(100, ErrorMessage = "Tên gói tối đa 100 ký tự")]
        public string TenGoi { get; set; } = string.Empty;

        [Required(ErrorMessage = "Thời hạn là bắt buộc")]
        [Range(1, int.MaxValue, ErrorMessage = "Thời hạn phải lớn hơn 0")]
        public int ThoiHan { get; set; }

        [Required(ErrorMessage = "Giá là bắt buộc")]
        [Range(1, double.MaxValue, ErrorMessage = "Giá phải lớn hơn 0")]
        public decimal Gia { get; set; }

        [StringLength(500)]
        public string? MoTa { get; set; }

        [StringLength(255)]
        public string? AnhGoiTap { get; set; }

        public DateTime NgayTao { get; set; } = DateTime.Now;

        public bool DaXoa { get; set; } = false;

        // Navigation properties
        public ICollection<DangKyGoi> DangKyGois { get; set; } = new List<DangKyGoi>();
        public ICollection<YeuThich> YeuThichs { get; set; } = new List<YeuThich>();
    }
}
