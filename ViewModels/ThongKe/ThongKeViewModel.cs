using GymManagement.Services;

namespace GymManagement.ViewModels.ThongKe
{
    public class ThongKeViewModel
    {
        public decimal DoanhThuThang { get; set; }
        public int SoHoiVienHoatDong { get; set; }
        public int SoHoiVienHetHan { get; set; }
        public List<decimal> DoanhThuTheoThang { get; set; } = [];
        public List<ThongKeGoiTap> TopGoiTap { get; set; } = [];
        public int Nam { get; set; } = DateTime.Now.Year;
        public int Thang { get; set; } = DateTime.Now.Month;
    }
}
