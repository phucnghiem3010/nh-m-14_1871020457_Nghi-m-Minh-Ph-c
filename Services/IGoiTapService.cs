using GymManagement.Models;

namespace GymManagement.Services
{
    public interface IGoiTapService
    {
        Task<(List<GoiTap> Items, int TotalCount)> GetListAsync(string? search, decimal? giaMin, decimal? giaMax,
            string? sortBy, bool sortDesc, int page, int pageSize);
        Task<GoiTap?> GetByIdAsync(int id);
        Task<GoiTap> CreateAsync(GoiTap goiTap);
        Task<bool> UpdateAsync(GoiTap goiTap);
        Task<bool> DeleteAsync(int id);
        Task<List<GoiTap>> GetAllActiveAsync();
    }
}
