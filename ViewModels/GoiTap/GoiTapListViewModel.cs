using GymManagement.Models;

namespace GymManagement.ViewModels.GoiTap
{
    public class GoiTapListViewModel
    {
        public List<Models.GoiTap> Items { get; set; } = [];
        public int TotalCount { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

        public string? Search { get; set; }
        public decimal? GiaMin { get; set; }
        public decimal? GiaMax { get; set; }
        public string? SortBy { get; set; }
        public bool SortDesc { get; set; }

        // For member: which packages are bookmarked
        public List<int> YeuThichIds { get; set; } = [];
    }
}
