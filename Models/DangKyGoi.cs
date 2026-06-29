using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagement.Models
{
    public class DangKyGoi
    {
        [Key]
        public int MaDangKy { get; set; }

        [Required]
        public int MaHoiVien { get; set; }

        [Required]
        public int MaGoi { get; set; }

        [Required(ErrorMessage = "Ngày bắt đầu là bắt buộc")]
        [DataType(DataType.Date)]
        public DateTime NgayBatDau { get; set; }

        [DataType(DataType.Date)]
        public DateTime NgayKetThuc { get; set; }

        [Column(TypeName = "decimal(18,0)")]
        public decimal TongTien { get; set; }

        [Required]
        [StringLength(20)]
        public string TrangThai { get; set; } = "DangHoatDong";

        public DateTime NgayTao { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("MaHoiVien")]
        public NguoiDung? HoiVien { get; set; }

        [ForeignKey("MaGoi")]
        public GoiTap? GoiTap { get; set; }
    }
}
