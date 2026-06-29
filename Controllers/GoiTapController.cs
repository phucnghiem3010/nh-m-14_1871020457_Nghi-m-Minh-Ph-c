using GymManagement.Services;
using GymManagement.ViewModels.GoiTap;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers
{
    public class GoiTapController : BaseController
    {
        private readonly IGoiTapService _goiTapService;
        private readonly IFileService _fileService;
        private readonly IYeuThichService _yeuThichService;

        public GoiTapController(IGoiTapService goiTapService, IFileService fileService, IYeuThichService yeuThichService)
        {
            _goiTapService = goiTapService;
            _fileService = fileService;
            _yeuThichService = yeuThichService;
        }

        public async Task<IActionResult> Index(string? search, decimal? giaMin, decimal? giaMax,
            string? sortBy, bool sortDesc = false, int page = 1)
        {
            var check = RequireLogin();
            if (check != null) return check;

            var pageSize = 9;
            var (items, total) = await _goiTapService.GetListAsync(search, giaMin, giaMax, sortBy, sortDesc, page, pageSize);

            var vm = new GoiTapListViewModel
            {
                Items = items,
                TotalCount = total,
                Page = page,
                PageSize = pageSize,
                Search = search,
                GiaMin = giaMin,
                GiaMax = giaMax,
                SortBy = sortBy,
                SortDesc = sortDesc
            };

            // Load bookmark IDs if member
            if (IsMember && CurrentUserId.HasValue)
                vm.YeuThichIds = await _yeuThichService.GetYeuThichGoiIdsAsync(CurrentUserId.Value);

            return View(vm);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var check = RequireAdmin();
            if (check != null) return check;
            return View(new GoiTapFormViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GoiTapFormViewModel vm)
        {
            var check = RequireAdmin();
            if (check != null) return check;

            if (!ModelState.IsValid)
                return View(vm);

            var goiTap = new Models.GoiTap
            {
                TenGoi = vm.TenGoi,
                ThoiHan = vm.ThoiHan,
                Gia = vm.Gia,
                MoTa = vm.MoTa
            };

            if (vm.AnhFile != null)
                goiTap.AnhGoiTap = await _fileService.SaveImageAsync(vm.AnhFile, "goitap");

            await _goiTapService.CreateAsync(goiTap);
            TempData["Success"] = "Thêm gói tập thành công!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var check = RequireAdmin();
            if (check != null) return check;

            var goiTap = await _goiTapService.GetByIdAsync(id);
            if (goiTap == null)
            {
                TempData["Error"] = "Không tìm thấy gói tập.";
                return RedirectToAction(nameof(Index));
            }

            var vm = new GoiTapFormViewModel
            {
                MaGoi = goiTap.MaGoi,
                TenGoi = goiTap.TenGoi,
                ThoiHan = goiTap.ThoiHan,
                Gia = goiTap.Gia,
                MoTa = goiTap.MoTa,
                AnhGoiTapHienTai = goiTap.AnhGoiTap
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, GoiTapFormViewModel vm)
        {
            var check = RequireAdmin();
            if (check != null) return check;

            if (!ModelState.IsValid)
                return View(vm);

            var goiTap = new Models.GoiTap
            {
                MaGoi = id,
                TenGoi = vm.TenGoi,
                ThoiHan = vm.ThoiHan,
                Gia = vm.Gia,
                MoTa = vm.MoTa
            };

            if (vm.AnhFile != null)
            {
                _fileService.DeleteImage(vm.AnhGoiTapHienTai);
                goiTap.AnhGoiTap = await _fileService.SaveImageAsync(vm.AnhFile, "goitap");
            }

            await _goiTapService.UpdateAsync(goiTap);
            TempData["Success"] = "Cập nhật gói tập thành công!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var check = RequireAdmin();
            if (check != null) return check;

            await _goiTapService.DeleteAsync(id);
            TempData["Success"] = "Đã xóa gói tập.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleYeuThich(int maGoi)
        {
            var check = RequireLogin();
            if (check != null) return check;

            await _yeuThichService.ToggleYeuThichAsync(CurrentUserId!.Value, maGoi);
            return RedirectToAction(nameof(Index));
        }
    }
}
