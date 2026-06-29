using GymManagement.Data;
using GymManagement.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace GymManagement.Services
{
    public class AuthService : IAuthService
    {
        private readonly GymDbContext _context;
        private readonly IEmailService _emailService;

        public AuthService(GymDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        public async Task<NguoiDung?> LoginAsync(string tenDangNhap, string matKhau)
        {
            var hashedPass = HashPassword(matKhau);
            return await _context.NguoiDungs
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.TenDangNhap == tenDangNhap && u.MatKhau == hashedPass);
        }

        public async Task<(bool Success, string ErrorMessage)> RegisterAsync(string tenDangNhap, string matKhau, string hoTen, string? email, string? soDienThoai)
        {
            try
            {
                var exists = await _context.NguoiDungs
                    .IgnoreQueryFilters()
                    .AnyAsync(u => u.TenDangNhap == tenDangNhap);
                if (exists) return (false, "Tên đăng nhập đã tồn tại");

                if (!string.IsNullOrEmpty(email))
                {
                    var emailExists = await _context.NguoiDungs
                        .IgnoreQueryFilters()
                        .AnyAsync(u => u.Email == email);
                    if (emailExists) return (false, "Email đã tồn tại / không hợp lệ");
                }

                if (!string.IsNullOrEmpty(soDienThoai))
                {
                    var phoneExists = await _context.NguoiDungs
                        .IgnoreQueryFilters()
                        .AnyAsync(u => u.SoDienThoai == soDienThoai);
                    if (phoneExists) return (false, "Số điện thoại đã tồn tại / không hợp lệ");
                }

                var nguoiDung = new NguoiDung
                {
                    TenDangNhap = tenDangNhap,
                    MatKhau = HashPassword(matKhau),
                    HoTen = hoTen,
                    Email = email,
                    SoDienThoai = soDienThoai,
                    VaiTro = "Member"
                };
                _context.NguoiDungs.Add(nguoiDung);
                await _context.SaveChangesAsync();
                return (true, string.Empty);
            }
            catch (Exception)
            {
                return (false, "Thông tin không hợp lệ hoặc đã tồn tại trên hệ thống");
            }
        }

        public async Task<bool> ChangePasswordAsync(int maNguoiDung, string oldPassword, string newPassword)
        {
            var user = await _context.NguoiDungs.FindAsync(maNguoiDung);
            if (user == null || user.MatKhau != HashPassword(oldPassword))
                return false;

            user.MatKhau = HashPassword(newPassword);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ForgotPasswordAsync(string email)
        {
            var user = await _context.NguoiDungs
                .FirstOrDefaultAsync(u => u.Email == email);
            if (user == null) return false;

            // Store reset token in a simple way (production should use a separate table)
            var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
            // For demo: just send email with token
            await _emailService.SendResetPasswordEmailAsync(email, user.HoTen, token);
            return true;
        }

        public async Task<bool> ResetPasswordAsync(string token, string newPassword)
        {
            // Simplified implementation for demo
            await Task.CompletedTask;
            return false;
        }

        public string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}
