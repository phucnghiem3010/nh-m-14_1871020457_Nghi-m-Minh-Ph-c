namespace GymManagement.Services
{
    public interface IYeuThichService
    {
        Task<bool> IsYeuThichAsync(int maNguoiDung, int maGoi);
        Task ToggleYeuThichAsync(int maNguoiDung, int maGoi);
        Task<List<int>> GetYeuThichGoiIdsAsync(int maNguoiDung);
    }
}
