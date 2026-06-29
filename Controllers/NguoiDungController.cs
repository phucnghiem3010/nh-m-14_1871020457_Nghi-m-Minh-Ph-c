using GymManagement.Services;
using GymManagement.ViewModels.NguoiDung;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers
{
    public class NguoiDungController : BaseController
    {
        private readonly INguoiDungService _nguoiDungService;
        private readonly IAuthService _authService;
        private readonly IFileService _fileService;
        private readonly IDangKyGoiService _dangKyGoiService;
        private readonly Data.GymDbContext _context;

        public NguoiDungController(INguoiDungService nguoiDungService, IAuthService authService,
            IFileService fileService, IDangKyGoiService dangKyGoiService, Data.GymDbContext context)
        {
            _nguoiDungService = nguoiDungService;
            _authService = authService;
            _fileService = fileService;
            _dangKyGoiService = dangKyGoiService;
            _context = context;
        }

        public async Task<IActionResult> Index(string? search, string? trangThai,
            string? sortBy, bool sortDesc = false, int page = 1)
        {
            var check = RequireAdmin();
            if (check != null) return check;

            var pageSize = 10;
            var (items, total) = await _nguoiDungService.GetListAsync(search, trangThai ?? "TatCa", sortBy, sortDesc, page, pageSize);

            // Build active package info dictionaries
            var memberIds = items.Select(m => m.MaNguoiDung).ToList();
            var activePackages = await _context.DangKyGois
                .Include(d => d.GoiTap)
                .Where(d => d.TrangThai == "DangHoatDong" && memberIds.Contains(d.MaHoiVien))
                .ToListAsync();

            var vm = new NguoiDungListViewModel
            {
                Items = items,
                TotalCount = total,
                Page = page,
                PageSize = pageSize,
                Search = search,
                TrangThai = trangThai ?? "TatCa",
                SortBy = sortBy,
                SortDesc = sortDesc
            };

            foreach (var m in items)
            {
                var pkg = activePackages.FirstOrDefault(d => d.MaHoiVien == m.MaNguoiDung);
                vm.TrangThaiGoiDict[m.MaNguoiDung] = pkg != null ? "DangHoatDong" : "HetHan";
                vm.TenGoiDict[m.MaNguoiDung] = pkg?.GoiTap?.TenGoi;
                vm.NgayHetHanDict[m.MaNguoiDung] = pkg?.NgayKetThuc;
            }

            return View(vm);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var check = RequireAdmin();
            if (check != null) return check;
            return View(new NguoiDungFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NguoiDungFormViewModel vm)
        {
            var check = RequireAdmin();
            if (check != null) return check;

            if (!ModelState.IsValid)
                return View(vm);

            if (string.IsNullOrEmpty(vm.MatKhau))
            {
                ModelState.AddModelError("MatKhau", "Mật khẩu là bắt buộc khi tạo mới");
                return View(vm);
            }

            if (await _nguoiDungService.ExistsByUsernameAsync(vm.TenDangNhap))
            {
                ModelState.AddModelError("TenDangNhap", "Tên đăng nhập đã tồn tại");
                return View(vm);
            }

            var nguoiDung = new Models.NguoiDung
            {
                TenDangNhap = vm.TenDangNhap,
                MatKhau = _authService.HashPassword(vm.MatKhau),
                HoTen = vm.HoTen,
                NgaySinh = vm.NgaySinh,
                GioiTinh = vm.GioiTinh,
                SoDienThoai = vm.SoDienThoai,
                Email = vm.Email,
                VaiTro = vm.VaiTro
            };

            if (vm.AnhFile != null)
                nguoiDung.AnhDaiDien = await _fileService.SaveImageAsync(vm.AnhFile, "nguoidung");

            await _nguoiDungService.CreateAsync(nguoiDung);
            TempData["Success"] = "Thêm hội viên thành công!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var check = RequireAdmin();
            if (check != null) return check;

            var nd = await _nguoiDungService.GetByIdAsync(id);
            if (nd == null) return NotFound();

            return View(new NguoiDungFormViewModel
            {
                MaNguoiDung = nd.MaNguoiDung,
                TenDangNhap = nd.TenDangNhap,
                HoTen = nd.HoTen,
                NgaySinh = nd.NgaySinh,
                GioiTinh = nd.GioiTinh,
                SoDienThoai = nd.SoDienThoai,
                Email = nd.Email,
                VaiTro = nd.VaiTro,
                AnhDaiDienHienTai = nd.AnhDaiDien
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, NguoiDungFormViewModel vm)
        {
            var check = RequireAdmin();
            if (check != null) return check;

            // Remove MatKhau from ModelState validation for edit
            ModelState.Remove("MatKhau");

            if (!ModelState.IsValid)
                return View(vm);

            var nguoiDung = new Models.NguoiDung
            {
                MaNguoiDung = id,
                TenDangNhap = vm.TenDangNhap,
                HoTen = vm.HoTen,
                NgaySinh = vm.NgaySinh,
                GioiTinh = vm.GioiTinh,
                SoDienThoai = vm.SoDienThoai,
                Email = vm.Email,
                VaiTro = vm.VaiTro
            };

            if (vm.AnhFile != null)
            {
                _fileService.DeleteImage(vm.AnhDaiDienHienTai);
                nguoiDung.AnhDaiDien = await _fileService.SaveImageAsync(vm.AnhFile, "nguoidung");
            }

            await _nguoiDungService.UpdateAsync(nguoiDung);
            TempData["Success"] = "Cập nhật hội viên thành công!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var check = RequireAdmin();
            if (check != null) return check;

            await _nguoiDungService.DeleteAsync(id);
            TempData["Success"] = "Đã xóa hội viên.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var check = RequireAdmin();
            if (check != null) return check;

            var nd = await _nguoiDungService.GetByIdAsync(id);
            if (nd == null) return NotFound();
            return View(nd);
        }
    }
}
