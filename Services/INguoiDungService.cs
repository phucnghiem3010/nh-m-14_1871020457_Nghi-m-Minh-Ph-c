using GymManagement.Models;

namespace GymManagement.Services
{
    public interface INguoiDungService
    {
        Task<(List<NguoiDung> Items, int TotalCount)> GetListAsync(string? search, string? trangThai,
            string? sortBy, bool sortDesc, int page, int pageSize);
        Task<NguoiDung?> GetByIdAsync(int id);
        Task<NguoiDung> CreateAsync(NguoiDung nguoiDung);
        Task<bool> UpdateAsync(NguoiDung nguoiDung);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsByUsernameAsync(string tenDangNhap, int? excludeId = null);
    }
}
