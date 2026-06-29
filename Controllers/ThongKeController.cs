using ClosedXML.Excel;
using GymManagement.Services;
using GymManagement.ViewModels.ThongKe;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers
{
    public class ThongKeController : BaseController
    {
        private readonly IThongKeService _thongKeService;

        public ThongKeController(IThongKeService thongKeService)
        {
            _thongKeService = thongKeService;
        }

        public async Task<IActionResult> Index(int? nam, int? thang)
        {
            var check = RequireAdmin();
            if (check != null) return check;

            var selectedNam = nam ?? DateTime.Now.Year;
            var selectedThang = thang ?? DateTime.Now.Month;

            var vm = new ThongKeViewModel
            {
                Nam = selectedNam,
                Thang = selectedThang,
                DoanhThuThang = await _thongKeService.GetDoanhThuThangAsync(selectedNam, selectedThang),
                SoHoiVienHoatDong = await _thongKeService.GetSoHoiVienHoatDongAsync(),
                SoHoiVienHetHan = await _thongKeService.GetSoHoiVienHetHanAsync(),
                DoanhThuTheoThang = await _thongKeService.GetDoanhThuTheoThangAsync(selectedNam),
                TopGoiTap = await _thongKeService.GetTopGoiTapAsync(5)
            };

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> ExportExcel(int? nam)
        {
            var check = RequireAdmin();
            if (check != null) return check;

            var selectedNam = nam ?? DateTime.Now.Year;
            var doanhThu = await _thongKeService.GetDoanhThuTheoThangAsync(selectedNam);
            var topGoi = await _thongKeService.GetTopGoiTapAsync(10);

            using var workbook = new XLWorkbook();

            // Sheet 1: Revenue by month
            var ws1 = workbook.Worksheets.Add("Doanh thu theo tháng");
            ws1.Cell(1, 1).Value = "Tháng";
            ws1.Cell(1, 2).Value = "Doanh thu (VNĐ)";
            ws1.Row(1).Style.Font.Bold = true;

            for (int i = 0; i < 12; i++)
            {
                ws1.Cell(i + 2, 1).Value = $"Tháng {i + 1}";
                ws1.Cell(i + 2, 2).Value = (double)doanhThu[i];
                ws1.Cell(i + 2, 2).Style.NumberFormat.NumberFormatId = 4; // Number with comma
            }
            ws1.Columns().AdjustToContents();

            // Sheet 2: Top packages
            var ws2 = workbook.Worksheets.Add("Top gói tập");
            ws2.Cell(1, 1).Value = "Gói tập";
            ws2.Cell(1, 2).Value = "Số lượt đăng ký";
            ws2.Cell(1, 3).Value = "Tổng doanh thu (VNĐ)";
            ws2.Row(1).Style.Font.Bold = true;

            for (int i = 0; i < topGoi.Count; i++)
            {
                ws2.Cell(i + 2, 1).Value = topGoi[i].TenGoi;
                ws2.Cell(i + 2, 2).Value = topGoi[i].SoLuotDangKy;
                ws2.Cell(i + 2, 3).Value = (double)topGoi[i].TongDoanhThu;
            }
            ws2.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Seek(0, SeekOrigin.Begin);

            return File(stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"ThongKe_{selectedNam}.xlsx");
        }
    }
}
