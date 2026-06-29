using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Services
{
    public class NguoiDungService : INguoiDungService
    {
        private readonly GymDbContext _context;

        public NguoiDungService(GymDbContext context)
        {
            _context = context;
        }

        public async Task<(List<NguoiDung> Items, int TotalCount)> GetListAsync(
            string? search, string? trangThai,
            string? sortBy, bool sortDesc, int page, int pageSize)
        {
            var query = _context.NguoiDungs
                .AsNoTracking()
                .Where(n => n.VaiTro == "Member")
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(n => n.HoTen.Contains(search)
                    || n.TenDangNhap.Contains(search)
                    || (n.SoDienThoai != null && n.SoDienThoai.Contains(search))
                    || (n.Email != null && n.Email.Contains(search)));

            if (!string.IsNullOrWhiteSpace(trangThai) && trangThai != "TatCa")
            {
                if (trangThai == "DangHoatDong")
                {
                    var activeIds = await _context.DangKyGois
                        .Where(d => d.TrangThai == "DangHoatDong")
                        .Select(d => d.MaHoiVien)
                        .Distinct()
                        .ToListAsync();
                    query = query.Where(n => activeIds.Contains(n.MaNguoiDung));
                }
                else if (trangThai == "HetHan")
                {
                    var activeIds = await _context.DangKyGois
                        .Where(d => d.TrangThai == "DangHoatDong")
                        .Select(d => d.MaHoiVien)
                        .Distinct()
                        .ToListAsync();
                    query = query.Where(n => !activeIds.Contains(n.MaNguoiDung));
                }
            }

            var total = await query.CountAsync();

            query = sortBy switch
            {
                "HoTen" => sortDesc ? query.OrderByDescending(n => n.HoTen) : query.OrderBy(n => n.HoTen),
                "NgayTao" => sortDesc ? query.OrderByDescending(n => n.NgayTao) : query.OrderBy(n => n.NgayTao),
                "Email" => sortDesc ? query.OrderByDescending(n => n.Email) : query.OrderBy(n => n.Email),
                _ => query.OrderBy(n => n.MaNguoiDung)
            };

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, total);
        }

        public async Task<NguoiDung?> GetByIdAsync(int id)
        {
            return await _context.NguoiDungs
                .AsNoTracking()
                .FirstOrDefaultAsync(n => n.MaNguoiDung == id);
        }

        public async Task<NguoiDung> CreateAsync(NguoiDung nguoiDung)
        {
            _context.NguoiDungs.Add(nguoiDung);
            await _context.SaveChangesAsync();
            return nguoiDung;
        }

        public async Task<bool> UpdateAsync(NguoiDung nguoiDung)
        {
            var existing = await _context.NguoiDungs.FindAsync(nguoiDung.MaNguoiDung);
            if (existing == null) return false;

            existing.HoTen = nguoiDung.HoTen;
            existing.NgaySinh = nguoiDung.NgaySinh;
            existing.GioiTinh = nguoiDung.GioiTinh;
            existing.SoDienThoai = nguoiDung.SoDienThoai;
            existing.Email = nguoiDung.Email;
            existing.VaiTro = nguoiDung.VaiTro;
            if (!string.IsNullOrEmpty(nguoiDung.AnhDaiDien))
                existing.AnhDaiDien = nguoiDung.AnhDaiDien;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var nguoiDung = await _context.NguoiDungs.FindAsync(id);
            if (nguoiDung == null) return false;

            nguoiDung.DaXoa = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsByUsernameAsync(string tenDangNhap, int? excludeId = null)
        {
            var query = _context.NguoiDungs.IgnoreQueryFilters()
                .Where(n => n.TenDangNhap == tenDangNhap);
            if (excludeId.HasValue)
                query = query.Where(n => n.MaNguoiDung != excludeId.Value);
            return await query.AnyAsync();
        }
    }
}
