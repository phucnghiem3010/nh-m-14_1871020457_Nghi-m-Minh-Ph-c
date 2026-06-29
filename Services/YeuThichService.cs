using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Services
{
    public class YeuThichService : IYeuThichService
    {
        private readonly GymDbContext _context;

        public YeuThichService(GymDbContext context)
        {
            _context = context;
        }

        public async Task<bool> IsYeuThichAsync(int maNguoiDung, int maGoi)
            => await _context.YeuThichs.AnyAsync(y => y.MaNguoiDung == maNguoiDung && y.MaGoi == maGoi);

        public async Task ToggleYeuThichAsync(int maNguoiDung, int maGoi)
        {
            var existing = await _context.YeuThichs
                .FirstOrDefaultAsync(y => y.MaNguoiDung == maNguoiDung && y.MaGoi == maGoi);

            if (existing != null)
                _context.YeuThichs.Remove(existing);
            else
                _context.YeuThichs.Add(new YeuThich { MaNguoiDung = maNguoiDung, MaGoi = maGoi });

            await _context.SaveChangesAsync();
        }

        public async Task<List<int>> GetYeuThichGoiIdsAsync(int maNguoiDung)
            => await _context.YeuThichs
                .Where(y => y.MaNguoiDung == maNguoiDung)
                .Select(y => y.MaGoi)
                .ToListAsync();
    }
}
