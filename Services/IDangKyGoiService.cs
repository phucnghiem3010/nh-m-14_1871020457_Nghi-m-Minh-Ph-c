using GymManagement.Models;

namespace GymManagement.Services
{
    public interface IDangKyGoiService
    {
        Task<(List<DangKyGoi> Items, int TotalCount)> GetListAsync(
            string? search, string? trangThai, DateTime? tuNgay, DateTime? denNgay,
            string? sortBy, bool sortDesc, int page, int pageSize);
        Task<DangKyGoi?> GetByIdAsync(int id);
        Task<DangKyGoi> CreateAsync(int maHoiVien, int maGoi, DateTime ngayBatDau);
        Task<bool> DeleteAsync(int id);
        Task<DangKyGoi?> GetActiveByMemberAsync(int maHoiVien);
        Task<List<DangKyGoi>> GetHistoryByMemberAsync(int maHoiVien);
    }
}
