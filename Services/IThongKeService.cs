namespace GymManagement.Services
{
    public class ThongKeGoiTap
    {
        public string TenGoi { get; set; } = string.Empty;
        public int SoLuotDangKy { get; set; }
        public decimal TongDoanhThu { get; set; }
    }

    public interface IThongKeService
    {
        Task<decimal> GetDoanhThuThangAsync(int nam, int thang);
        Task<int> GetSoHoiVienHoatDongAsync();
        Task<int> GetSoHoiVienHetHanAsync();
        Task<List<decimal>> GetDoanhThuTheoThangAsync(int nam);
        Task<List<ThongKeGoiTap>> GetTopGoiTapAsync(int top = 5);
    }
}
