using GymManagement.Models;

namespace GymManagement.Services
{
    public interface IAuthService
    {
        Task<NguoiDung?> LoginAsync(string tenDangNhap, string matKhau);
        Task<(bool Success, string ErrorMessage)> RegisterAsync(string tenDangNhap, string matKhau, string hoTen, string? email, string? soDienThoai);
        Task<bool> ChangePasswordAsync(int maNguoiDung, string oldPassword, string newPassword);
        Task<bool> ForgotPasswordAsync(string email);
        Task<bool> ResetPasswordAsync(string token, string newPassword);
        string HashPassword(string password);
    }
}
