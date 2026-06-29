using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Services
{
    public class GoiTapService : IGoiTapService
    {
        private readonly GymDbContext _context;

        public GoiTapService(GymDbContext context)
        {
            _context = context;
        }

        public async Task<(List<GoiTap> Items, int TotalCount)> GetListAsync(
            string? search, decimal? giaMin, decimal? giaMax,
            string? sortBy, bool sortDesc, int page, int pageSize)
        {
            var query = _context.GoiTaps.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(g => g.TenGoi.Contains(search) || (g.MoTa != null && g.MoTa.Contains(search)));

            if (giaMin.HasValue)
                query = query.Where(g => g.Gia >= giaMin.Value);

            if (giaMax.HasValue)
                query = query.Where(g => g.Gia <= giaMax.Value);

            var total = await query.CountAsync();

            query = sortBy switch
            {
                "TenGoi" => sortDesc ? query.OrderByDescending(g => g.TenGoi) : query.OrderBy(g => g.TenGoi),
                "Gia" => sortDesc ? query.OrderByDescending(g => g.Gia) : query.OrderBy(g => g.Gia),
                "ThoiHan" => sortDesc ? query.OrderByDescending(g => g.ThoiHan) : query.OrderBy(g => g.ThoiHan),
                _ => query.OrderBy(g => g.MaGoi)
            };

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, total);
        }

        public async Task<GoiTap?> GetByIdAsync(int id)
        {
            return await _context.GoiTaps.AsNoTracking().FirstOrDefaultAsync(g => g.MaGoi == id);
        }

        public async Task<GoiTap> CreateAsync(GoiTap goiTap)
        {
            _context.GoiTaps.Add(goiTap);
            await _context.SaveChangesAsync();
            return goiTap;
        }

        public async Task<bool> UpdateAsync(GoiTap goiTap)
        {
            var existing = await _context.GoiTaps.FindAsync(goiTap.MaGoi);
            if (existing == null) return false;

            existing.TenGoi = goiTap.TenGoi;
            existing.ThoiHan = goiTap.ThoiHan;
            existing.Gia = goiTap.Gia;
            existing.MoTa = goiTap.MoTa;
            if (!string.IsNullOrEmpty(goiTap.AnhGoiTap))
                existing.AnhGoiTap = goiTap.AnhGoiTap;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var goiTap = await _context.GoiTaps.FindAsync(id);
            if (goiTap == null) return false;

            goiTap.DaXoa = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<GoiTap>> GetAllActiveAsync()
        {
            return await _context.GoiTaps.AsNoTracking()
                .Where(g => !g.DaXoa)
                .OrderBy(g => g.Gia)
                .ToListAsync();
        }
    }
}
