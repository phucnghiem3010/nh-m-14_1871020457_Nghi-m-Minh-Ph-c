namespace GymManagement.ViewModels.Member
{
    public class MemberDashboardViewModel
    {
        public Models.NguoiDung NguoiDung { get; set; } = null!;
        public Models.DangKyGoi? GoiHienTai { get; set; }
        public int SoNgayConLai { get; set; }
        public bool SapHetHan => SoNgayConLai > 0 && SoNgayConLai < 7;
        public bool DaHetHan => GoiHienTai != null && GoiHienTai.NgayKetThuc < DateTime.Today;
        public List<Models.DangKyGoi> LichSuDangKy { get; set; } = [];
    }
}
