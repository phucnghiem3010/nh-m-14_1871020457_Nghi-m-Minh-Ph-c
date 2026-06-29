namespace GymManagement.Services
{
    public interface IEmailService
    {
        Task SendResetPasswordEmailAsync(string toEmail, string hoTen, string token);
        Task SendRegistrationConfirmEmailAsync(string toEmail, string hoTen);
        Task SendPackageExpiryReminderAsync(string toEmail, string hoTen, string tenGoi, DateTime ngayHetHan);
    }
}
