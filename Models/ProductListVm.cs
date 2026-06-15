namespace MobileVerse.Models
{
    public class ProductListVm
    {
        public List<ProductCardVm> Products { get; set; } = [];
        public List<Category> Categories { get; set; } = [];
        public List<Brand> Brands { get; set; } = [];
        public List<string> AllRams { get; set; } = [];
        public List<string> AllRoms { get; set; } = [];

        public string? Query { get; set; }
        public int? CategoryId { get; set; }
        public List<int> SelectedBrandIds { get; set; } = [];
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public List<string> SelectedRams { get; set; } = [];
        public List<string> SelectedRoms { get; set; } = [];
        public string Sort { get; set; } = "popular";

        public int TotalCount { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

        public bool HasActiveFilters =>
            !string.IsNullOrWhiteSpace(Query) ||
            CategoryId.HasValue ||
            SelectedBrandIds.Count > 0 ||
            MinPrice.HasValue ||
            MaxPrice.HasValue ||
            SelectedRams.Count > 0 ||
            SelectedRoms.Count > 0;
    }
}
