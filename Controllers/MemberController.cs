using GymManagement.Services;
using GymManagement.ViewModels.Member;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers
{
    public class MemberController : BaseController
    {
        private readonly IDangKyGoiService _dangKyGoiService;
        private readonly Data.GymDbContext _context;

        public MemberController(IDangKyGoiService dangKyGoiService, Data.GymDbContext context)
        {
            _dangKyGoiService = dangKyGoiService;
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            var check = RequireLogin();
            if (check != null) return check;

            if (IsAdmin) return RedirectToAction("Index", "ThongKe");

            var userId = CurrentUserId!.Value;
            var nguoiDung = await _context.NguoiDungs.FindAsync(userId);
            if (nguoiDung == null) return RedirectToAction("Login", "Auth");

            var goiHienTai = await _dangKyGoiService.GetActiveByMemberAsync(userId);
            var lichSu = await _dangKyGoiService.GetHistoryByMemberAsync(userId);

            var soNgayConLai = 0;
            if (goiHienTai != null)
                soNgayConLai = (int)(goiHienTai.NgayKetThuc - DateTime.Today).TotalDays;

            return View(new MemberDashboardViewModel
            {
                NguoiDung = nguoiDung,
                GoiHienTai = goiHienTai,
                SoNgayConLai = soNgayConLai,
                LichSuDangKy = lichSu
            });
        }

        public async Task<IActionResult> LichSu()
        {
            var check = RequireLogin();
            if (check != null) return check;

            if (IsAdmin) return RedirectToAction("Index", "ThongKe");

            var lichSu = await _dangKyGoiService.GetHistoryByMemberAsync(CurrentUserId!.Value);
            return View(lichSu);
        }
    }
}
