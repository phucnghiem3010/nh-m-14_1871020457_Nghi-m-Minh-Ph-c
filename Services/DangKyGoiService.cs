using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Services
{
    public class DangKyGoiService : IDangKyGoiService
    {
        private readonly GymDbContext _context;

        public DangKyGoiService(GymDbContext context)
        {
            _context = context;
        }

        public async Task<(List<DangKyGoi> Items, int TotalCount)> GetListAsync(
            string? search, string? trangThai, DateTime? tuNgay, DateTime? denNgay,
            string? sortBy, bool sortDesc, int page, int pageSize)
        {
            var query = _context.DangKyGois
                .AsNoTracking()
                .Include(d => d.HoiVien)
                .Include(d => d.GoiTap)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(d => d.HoiVien!.HoTen.Contains(search)
                    || d.HoiVien.TenDangNhap.Contains(search));

            if (!string.IsNullOrWhiteSpace(trangThai) && trangThai != "TatCa")
                query = query.Where(d => d.TrangThai == trangThai);

            if (tuNgay.HasValue)
                query = query.Where(d => d.NgayBatDau >= tuNgay.Value);

            if (denNgay.HasValue)
                query = query.Where(d => d.NgayBatDau <= denNgay.Value);

            var total = await query.CountAsync();

            query = sortBy switch
            {
                "NgayBatDau" => sortDesc ? query.OrderByDescending(d => d.NgayBatDau) : query.OrderBy(d => d.NgayBatDau),
                "NgayKetThuc" => sortDesc ? query.OrderByDescending(d => d.NgayKetThuc) : query.OrderBy(d => d.NgayKetThuc),
                "TongTien" => sortDesc ? query.OrderByDescending(d => d.TongTien) : query.OrderBy(d => d.TongTien),
                _ => query.OrderByDescending(d => d.NgayTao)
            };

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, total);
        }

        public async Task<DangKyGoi?> GetByIdAsync(int id)
        {
            return await _context.DangKyGois
                .AsNoTracking()
                .Include(d => d.HoiVien)
                .Include(d => d.GoiTap)
                .FirstOrDefaultAsync(d => d.MaDangKy == id);
        }

        public async Task<DangKyGoi> CreateAsync(int maHoiVien, int maGoi, DateTime ngayBatDau)
        {
            var goiTap = await _context.GoiTaps.FindAsync(maGoi)
                ?? throw new InvalidOperationException("Gói tập không tồn tại");

            // R1+R2: Nếu hội viên đang có gói active, chuyển sang HetHan
            var activePackages = await _context.DangKyGois
                .Where(d => d.MaHoiVien == maHoiVien && d.TrangThai == "DangHoatDong")
                .ToListAsync();

            foreach (var old in activePackages)
                old.TrangThai = "HetHan";

            // R3: NgayKetThuc = NgayBatDau + (ThoiHan × 30)
            var ngayKetThuc = ngayBatDau.AddDays(goiTap.ThoiHan * 30);

            var dangKy = new DangKyGoi
            {
                MaHoiVien = maHoiVien,
                MaGoi = maGoi,
                NgayBatDau = ngayBatDau,
                NgayKetThuc = ngayKetThuc,
                TongTien = goiTap.Gia,  // R4
                TrangThai = "DangHoatDong"
            };

            _context.DangKyGois.Add(dangKy);
            await _context.SaveChangesAsync();
            return dangKy;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var dk = await _context.DangKyGois.FindAsync(id);
            if (dk == null) return false;
            _context.DangKyGois.Remove(dk);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<DangKyGoi?> GetActiveByMemberAsync(int maHoiVien)
        {
            return await _context.DangKyGois
                .AsNoTracking()
                .Include(d => d.GoiTap)
                .Where(d => d.MaHoiVien == maHoiVien && d.TrangThai == "DangHoatDong")
                .FirstOrDefaultAsync();
        }

        public async Task<List<DangKyGoi>> GetHistoryByMemberAsync(int maHoiVien)
        {
            return await _context.DangKyGois
                .AsNoTracking()
                .Include(d => d.GoiTap)
                .Where(d => d.MaHoiVien == maHoiVien)
                .OrderByDescending(d => d.NgayTao)
                .ToListAsync();
        }
    }
}
