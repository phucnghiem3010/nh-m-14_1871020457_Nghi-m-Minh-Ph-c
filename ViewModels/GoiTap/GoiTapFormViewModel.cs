using System.ComponentModel.DataAnnotations;

namespace GymManagement.ViewModels.GoiTap
{
    public class GoiTapFormViewModel
    {
        public int MaGoi { get; set; }

        [Required(ErrorMessage = "Tên gói tập là bắt buộc")]
        [StringLength(100, ErrorMessage = "Tối đa 100 ký tự")]
        [Display(Name = "Tên gói")]
        public string TenGoi { get; set; } = string.Empty;

        [Required(ErrorMessage = "Thời hạn là bắt buộc")]
        [Range(1, 120, ErrorMessage = "Thời hạn từ 1 - 120 tháng")]
        [Display(Name = "Thời hạn (tháng)")]
        public int ThoiHan { get; set; }

        [Required(ErrorMessage = "Giá là bắt buộc")]
        [Range(1000, 100000000, ErrorMessage = "Giá phải lớn hơn 0")]
        [Display(Name = "Giá (VNĐ)")]
        public decimal Gia { get; set; }

        [StringLength(500, ErrorMessage = "Mô tả tối đa 500 ký tự")]
        [Display(Name = "Mô tả")]
        public string? MoTa { get; set; }

        [Display(Name = "Ảnh gói tập")]
        public IFormFile? AnhFile { get; set; }

        public string? AnhGoiTapHienTai { get; set; }
        public bool IsEdit => MaGoi > 0;
    }
}
