using GymManagement.Services;
using GymManagement.ViewModels.DangKyGoi;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers
{
    public class DangKyGoiController : BaseController
    {
        private readonly IDangKyGoiService _dangKyGoiService;
        private readonly Data.GymDbContext _context;

        public DangKyGoiController(IDangKyGoiService dangKyGoiService, Data.GymDbContext context)
        {
            _dangKyGoiService = dangKyGoiService;
            _context = context;
        }

        public async Task<IActionResult> Index(string? search, string? trangThai,
            DateTime? tuNgay, DateTime? denNgay, string? sortBy, bool sortDesc = false, int page = 1)
        {
            var check = RequireAdmin();
            if (check != null) return check;

            var (items, total) = await _dangKyGoiService.GetListAsync(search, trangThai, tuNgay, denNgay, sortBy, sortDesc, page, 10);

            return View(new DangKyGoiListViewModel
            {
                Items = items,
                TotalCount = total,
                Page = page,
                Search = search,
                TrangThai = trangThai ?? "TatCa",
                TuNgay = tuNgay,
                DenNgay = denNgay,
                SortBy = sortBy,
                SortDesc = sortDesc
            });
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var check = RequireAdmin();
            if (check != null) return check;

            return View(new DangKyGoiFormViewModel
            {
                NgayBatDau = DateTime.Today,
                DanhSachHoiVien = await GetMemberSelectList(),
                DanhSachGoiTap = await GetGoiTapSelectList()
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DangKyGoiFormViewModel vm)
        {
            var check = RequireAdmin();
            if (check != null) return check;

            if (!ModelState.IsValid)
            {
                vm.DanhSachHoiVien = await GetMemberSelectList();
                vm.DanhSachGoiTap = await GetGoiTapSelectList();
                return View(vm);
            }

            try
            {
                await _dangKyGoiService.CreateAsync(vm.MaHoiVien, vm.MaGoi, vm.NgayBatDau);
                TempData["Success"] = "Đăng ký gói tập thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                vm.DanhSachHoiVien = await GetMemberSelectList();
                vm.DanhSachGoiTap = await GetGoiTapSelectList();
                return View(vm);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var check = RequireAdmin();
            if (check != null) return check;

            var dk = await _dangKyGoiService.GetByIdAsync(id);
            if (dk == null) return NotFound();
            return View(dk);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var check = RequireAdmin();
            if (check != null) return check;

            await _dangKyGoiService.DeleteAsync(id);
            TempData["Success"] = "Đã xóa đăng ký gói.";
            return RedirectToAction(nameof(Index));
        }

        private async Task<List<SelectListItem>> GetMemberSelectList()
        {
            return await _context.NguoiDungs
                .Where(n => n.VaiTro == "Member")
                .OrderBy(n => n.HoTen)
                .Select(n => new SelectListItem { Value = n.MaNguoiDung.ToString(), Text = $"{n.HoTen} ({n.TenDangNhap})" })
                .ToListAsync();
        }

        private async Task<List<SelectListItem>> GetGoiTapSelectList()
        {
            return await _context.GoiTaps
                .OrderBy(g => g.Gia)
                .Select(g => new SelectListItem { Value = g.MaGoi.ToString(), Text = $"{g.TenGoi} - {g.Gia:N0} VNĐ" })
                .ToListAsync();
        }
    }
}
