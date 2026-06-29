using System.ComponentModel.DataAnnotations;

namespace GymManagement.ViewModels.NguoiDung
{
    public class NguoiDungListViewModel
    {
        public List<Models.NguoiDung> Items { get; set; } = [];
        public int TotalCount { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

        public string? Search { get; set; }
        public string? TrangThai { get; set; } = "TatCa";
        public string? SortBy { get; set; }
        public bool SortDesc { get; set; }

        // To show active package status per member
        public Dictionary<int, string> TrangThaiGoiDict { get; set; } = [];
        public Dictionary<int, string?> TenGoiDict { get; set; } = [];
        public Dictionary<int, DateTime?> NgayHetHanDict { get; set; } = [];
    }
}
