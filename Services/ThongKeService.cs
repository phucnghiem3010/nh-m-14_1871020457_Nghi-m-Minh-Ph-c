using GymManagement.Data;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Services
{
    public class ThongKeService : IThongKeService
    {
        private readonly GymDbContext _context;

        public ThongKeService(GymDbContext context)
        {
            _context = context;
        }

        public async Task<decimal> GetDoanhThuThangAsync(int nam, int thang)
        {
            return await _context.DangKyGois
                .Where(d => d.NgayTao.Year == nam && d.NgayTao.Month == thang)
                .SumAsync(d => (decimal?)d.TongTien) ?? 0;
        }

        public async Task<int> GetSoHoiVienHoatDongAsync()
        {
            return await _context.DangKyGois
                .Where(d => d.TrangThai == "DangHoatDong")
                .Select(d => d.MaHoiVien)
                .Distinct()
                .CountAsync();
        }

        public async Task<int> GetSoHoiVienHetHanAsync()
        {
            var allMembers = await _context.NguoiDungs
                .Where(n => n.VaiTro == "Member")
                .Select(n => n.MaNguoiDung)
                .ToListAsync();

            var activeIds = await _context.DangKyGois
                .Where(d => d.TrangThai == "DangHoatDong")
                .Select(d => d.MaHoiVien)
                .Distinct()
                .ToListAsync();

            return allMembers.Count(id => !activeIds.Contains(id));
        }

        public async Task<List<decimal>> GetDoanhThuTheoThangAsync(int nam)
        {
            var result = new List<decimal>(new decimal[12]);
            var data = await _context.DangKyGois
                .Where(d => d.NgayTao.Year == nam)
                .GroupBy(d => d.NgayTao.Month)
                .Select(g => new { Thang = g.Key, Tong = g.Sum(d => d.TongTien) })
                .ToListAsync();

            foreach (var item in data)
                result[item.Thang - 1] = item.Tong;

            return result;
        }

        public async Task<List<ThongKeGoiTap>> GetTopGoiTapAsync(int top = 5)
        {
            return await _context.DangKyGois
                .Include(d => d.GoiTap)
                .GroupBy(d => new { d.MaGoi, d.GoiTap!.TenGoi })
                .Select(g => new ThongKeGoiTap
                {
                    TenGoi = g.Key.TenGoi,
                    SoLuotDangKy = g.Count(),
                    TongDoanhThu = g.Sum(d => d.TongTien)
                })
                .OrderByDescending(t => t.SoLuotDangKy)
                .Take(top)
                .ToListAsync();
        }
    }
}
