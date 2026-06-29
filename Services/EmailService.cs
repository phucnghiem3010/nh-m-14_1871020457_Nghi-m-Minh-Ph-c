using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace GymManagement.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration config, ILogger<EmailService> logger)
        {
            _config = config;
            _logger = logger;
        }

        private async Task SendEmailAsync(string toEmail, string toName, string subject, string htmlBody)
        {
            try
            {
                var emailSettings = _config.GetSection("EmailSettings");
                var host = emailSettings["Host"] ?? "smtp.gmail.com";
                var port = int.Parse(emailSettings["Port"] ?? "587");
                var user = emailSettings["Username"] ?? "";
                var pass = emailSettings["Password"] ?? "";
                var fromName = emailSettings["FromName"] ?? "GYM Management";

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(fromName, user));
                message.To.Add(new MailboxAddress(toName, toEmail));
                message.Subject = subject;
                message.Body = new TextPart("html") { Text = htmlBody };

                using var client = new SmtpClient();
                await client.ConnectAsync(host, port, SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(user, pass);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {Email}", toEmail);
            }
        }

        public async Task SendResetPasswordEmailAsync(string toEmail, string hoTen, string token)
        {
            var subject = "[GYM] Đặt lại mật khẩu";
            var body = $@"
<h2>Xin chào {hoTen},</h2>
<p>Bạn đã yêu cầu đặt lại mật khẩu. Token của bạn là:</p>
<p><strong>{token}</strong></p>
<p>Nếu bạn không yêu cầu điều này, hãy bỏ qua email này.</p>
<br><p>GYM Management Team</p>";
            await SendEmailAsync(toEmail, hoTen, subject, body);
        }

        public async Task SendRegistrationConfirmEmailAsync(string toEmail, string hoTen)
        {
            var subject = "[GYM] Xác nhận đăng ký tài khoản";
            var body = $@"
<h2>Chào mừng {hoTen}!</h2>
<p>Tài khoản của bạn đã được tạo thành công trên GYM Management.</p>
<p>Hãy đăng nhập để xem thông tin gói tập và các dịch vụ của phòng gym.</p>
<br><p>GYM Management Team</p>";
            await SendEmailAsync(toEmail, hoTen, subject, body);
        }

        public async Task SendPackageExpiryReminderAsync(string toEmail, string hoTen, string tenGoi, DateTime ngayHetHan)
        {
            var subject = "[GYM] Gói tập sắp hết hạn";
            var body = $@"
<h2>Xin chào {hoTen},</h2>
<p>Gói tập <strong>{tenGoi}</strong> của bạn sẽ hết hạn vào ngày <strong>{ngayHetHan:dd/MM/yyyy}</strong>.</p>
<p>Vui lòng liên hệ để gia hạn gói tập.</p>
<br><p>GYM Management Team</p>";
            await SendEmailAsync(toEmail, hoTen, subject, body);
        }
    }
}
