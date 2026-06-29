using GymManagement.Services;
using GymManagement.ViewModels.Auth;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;
        private readonly IEmailService _emailService;

        public AuthController(IAuthService authService, IEmailService emailService)
        {
            _authService = authService;
            _emailService = emailService;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (HttpContext.Session.GetInt32("UserId") != null)
                return RedirectByRole();

            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var user = await _authService.LoginAsync(vm.TenDangNhap, vm.MatKhau);
            if (user == null)
            {
                ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng");
                return View(vm);
            }

            // Store user info in session
            HttpContext.Session.SetInt32("UserId", user.MaNguoiDung);
            HttpContext.Session.SetString("UserName", user.TenDangNhap);
            HttpContext.Session.SetString("HoTen", user.HoTen);
            HttpContext.Session.SetString("VaiTro", user.VaiTro);
            if (!string.IsNullOrEmpty(user.AnhDaiDien))
                HttpContext.Session.SetString("AnhDaiDien", user.AnhDaiDien);

            TempData["Success"] = $"Chào mừng {user.HoTen}!";

            if (!string.IsNullOrEmpty(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl))
                return Redirect(vm.ReturnUrl);

            return RedirectByRole(user.VaiTro);
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (HttpContext.Session.GetInt32("UserId") != null)
                return RedirectByRole();
            return View(new RegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var result = await _authService.RegisterAsync(
                vm.TenDangNhap, vm.MatKhau, vm.HoTen, vm.Email, vm.SoDienThoai);

            if (!result.Success)
            {
                if (result.ErrorMessage.Contains("Tên đăng nhập"))
                    ModelState.AddModelError("TenDangNhap", result.ErrorMessage);
                else if (result.ErrorMessage.Contains("Email"))
                    ModelState.AddModelError("Email", result.ErrorMessage);
                else if (result.ErrorMessage.Contains("Số điện thoại"))
                    ModelState.AddModelError("SoDienThoai", result.ErrorMessage);
                else
                    ModelState.AddModelError("", result.ErrorMessage);

                return View(vm);
            }

            // Send confirmation email
            if (!string.IsNullOrEmpty(vm.Email))
                await _emailService.SendRegistrationConfirmEmailAsync(vm.Email, vm.HoTen);

            TempData["Success"] = "Đăng ký thành công! Vui lòng đăng nhập.";
            return RedirectToAction("Login");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["Success"] = "Đã đăng xuất thành công.";
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult ForgotPassword()
            => View(new ForgotPasswordViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            await _authService.ForgotPasswordAsync(vm.Email);
            TempData["Success"] = "Nếu email tồn tại, hướng dẫn đặt lại mật khẩu đã được gửi.";
            return RedirectToAction("Login");
        }

        public IActionResult AccessDenied()
            => View();

        private IActionResult RedirectByRole(string? vaiTro = null)
        {
            vaiTro ??= HttpContext.Session.GetString("VaiTro");
            return vaiTro == "Admin"
                ? RedirectToAction("Index", "ThongKe")
                : RedirectToAction("Dashboard", "Member");
        }
    }
}
