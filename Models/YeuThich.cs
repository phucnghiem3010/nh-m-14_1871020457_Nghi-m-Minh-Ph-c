using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagement.Models
{
    public class YeuThich
    {
        [Key]
        public int MaYeuThich { get; set; }

        [Required]
        public int MaNguoiDung { get; set; }

        [Required]
        public int MaGoi { get; set; }

        public DateTime NgayTao { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey("MaNguoiDung")]
        public NguoiDung? NguoiDung { get; set; }

        [ForeignKey("MaGoi")]
        public GoiTap? GoiTap { get; set; }
    }
}
