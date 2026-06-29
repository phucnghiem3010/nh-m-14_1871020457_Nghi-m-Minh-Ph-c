using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagement.ViewModels.DangKyGoi
{
    public class DangKyGoiListViewModel
    {
        public List<Models.DangKyGoi> Items { get; set; } = [];
        public int TotalCount { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

        public string? Search { get; set; }
        public string? TrangThai { get; set; } = "TatCa";
        public DateTime? TuNgay { get; set; }
        public DateTime? DenNgay { get; set; }
        public string? SortBy { get; set; }
        public bool SortDesc { get; set; }
    }

    public class DangKyGoiFormViewModel
    {
        [Required(ErrorMessage = "Vui lòng chọn hội viên")]
        [Display(Name = "Hội viên")]
        public int MaHoiVien { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn gói tập")]
        [Display(Name = "Gói tập")]
        public int MaGoi { get; set; }

        [Required(ErrorMessage = "Ngày bắt đầu là bắt buộc")]
        [DataType(DataType.Date)]
        [Display(Name = "Ngày bắt đầu")]
        public DateTime NgayBatDau { get; set; } = DateTime.Today;

        public List<SelectListItem> DanhSachHoiVien { get; set; } = [];
        public List<SelectListItem> DanhSachGoiTap { get; set; } = [];
    }
}
