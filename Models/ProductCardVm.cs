namespace MobileVerse.Models
{
    public class ProductCardVm
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = "";
        public string? Thumbnail { get; set; }
        public string BrandName { get; set; } = "";
        public string CategoryName { get; set; } = "";
        public decimal MinPrice { get; set; }
        public decimal MaxPrice { get; set; }
        public int TotalStock { get; set; }
        public int VariantCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsNew => (DateTime.Now - CreatedAt).TotalDays <= 30;
    }
}
