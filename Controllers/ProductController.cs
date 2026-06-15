using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MobileVerse.Data;
using MobileVerse.Models;

namespace MobileVerse.Controllers
{
    public class ProductController : Controller
    {
        private readonly MobileVerseDbContext _db;

        public ProductController(MobileVerseDbContext db) => _db = db;

        public async Task<IActionResult> Index(
            string? q,
            int? categoryId,
            [FromQuery(Name = "brand")] List<int>? brandIds,
            decimal? minPrice,
            decimal? maxPrice,
            [FromQuery(Name = "ram")] List<string>? rams,
            [FromQuery(Name = "rom")] List<string>? roms,
            string sort = "popular",
            int page = 1)
        {
            const int pageSize = 20;

            var query = _db.Products
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .Include(p => p.Variants)
                .Where(p => !p.IsDeleted && p.Variants!.Any(v => !v.IsDeleted));

            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(p => p.ProductName.Contains(q));
            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId);
            if (brandIds is { Count: > 0 })
                query = query.Where(p => brandIds.Contains(p.BrandId));
            if (minPrice.HasValue)
                query = query.Where(p => p.Variants!.Any(v => !v.IsDeleted && v.Price >= minPrice));
            if (maxPrice.HasValue)
                query = query.Where(p => p.Variants!.Any(v => !v.IsDeleted && v.Price <= maxPrice));
            if (rams is { Count: > 0 })
                query = query.Where(p => p.Variants!.Any(v => !v.IsDeleted && rams.Contains(v.Ram!)));
            if (roms is { Count: > 0 })
                query = query.Where(p => p.Variants!.Any(v => !v.IsDeleted && roms.Contains(v.Rom!)));

            IQueryable<Product> sorted = sort switch
            {
                "price_asc"  => query.OrderBy(p => p.Variants!.Where(v => !v.IsDeleted).Min(v => v.Price)),
                "price_desc" => query.OrderByDescending(p => p.Variants!.Where(v => !v.IsDeleted).Min(v => v.Price)),
                "newest"     => query.OrderByDescending(p => p.CreatedAt),
                _            => query.OrderByDescending(p => p.ProductId)
            };

            var total = await query.CountAsync();
            var products = await sorted.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            var cards = products.Select(p =>
            {
                var v = (p.Variants ?? []).Where(x => !x.IsDeleted).ToList();
                return new ProductCardVm
                {
                    ProductId    = p.ProductId,
                    ProductName  = p.ProductName,
                    Thumbnail    = p.Thumbnail,
                    BrandName    = p.Brand?.BrandName ?? "",
                    CategoryName = p.Category?.CategoryName ?? "",
                    MinPrice     = v.Count > 0 ? v.Min(x => x.Price) : 0,
                    MaxPrice     = v.Count > 0 ? v.Max(x => x.Price) : 0,
                    TotalStock   = v.Sum(x => x.StockQuantity),
                    VariantCount = v.Count,
                    CreatedAt    = p.CreatedAt
                };
            }).ToList();

            var allCats   = await _db.Categories.Where(c => !c.IsDeleted).OrderBy(c => c.CategoryName).ToListAsync();
            var allBrands = await _db.Brands.Where(b => !b.IsDeleted).OrderBy(b => b.BrandName).ToListAsync();
            var allRams   = (await _db.ProductVariants.Where(v => !v.IsDeleted && v.Ram != null)
                                .Select(v => v.Ram!).Distinct().ToListAsync())
                                .OrderBy(StorageSize).ToList();
            var allRoms   = (await _db.ProductVariants.Where(v => !v.IsDeleted && v.Rom != null)
                                .Select(v => v.Rom!).Distinct().ToListAsync())
                                .OrderBy(StorageSize).ToList();

            return View(new ProductListVm
            {
                Products         = cards,
                Categories       = allCats,
                Brands           = allBrands,
                AllRams          = allRams,
                AllRoms          = allRoms,
                Query            = q,
                CategoryId       = categoryId,
                SelectedBrandIds = brandIds ?? [],
                MinPrice         = minPrice,
                MaxPrice         = maxPrice,
                SelectedRams     = rams ?? [],
                SelectedRoms     = roms ?? [],
                Sort             = sort,
                TotalCount       = total,
                Page             = page,
                PageSize         = pageSize
            });
        }

        [HttpGet]
        public async Task<IActionResult> SearchSuggestions(string? q)
        {
            if (string.IsNullOrWhiteSpace(q) || q.Trim().Length < 2)
                return Json(Array.Empty<object>());

            var term = q.Trim();
            var products = await _db.Products
                .Include(p => p.Variants)
                .Where(p => !p.IsDeleted && p.ProductName.Contains(term) && p.Variants!.Any(v => !v.IsDeleted))
                .Take(20)
                .ToListAsync();

            var result = products
                .Select(p =>
                {
                    var v = (p.Variants ?? []).Where(x => !x.IsDeleted).ToList();
                    return new
                    {
                        product  = p,
                        score    = Relevance(p.ProductName, term),
                        minPrice = v.Count > 0 ? v.Min(x => x.Price) : 0m
                    };
                })
                .OrderByDescending(x => x.score)
                .ThenBy(x => x.product.ProductName.Length)
                .ThenBy(x => x.product.ProductName)
                .Take(8)
                .Select(x => new
                {
                    id        = x.product.ProductId,
                    name      = x.product.ProductName,
                    thumbnail = x.product.Thumbnail,
                    minPrice  = x.minPrice
                });

            return Json(result);
        }

        private static int Relevance(string name, string query)
        {
            var n = name.ToLower();
            var q = query.ToLower();
            if (n == q) return 100;
            if (n.StartsWith(q)) return 80;
            if (n.Split(' ').Any(w => w.StartsWith(q))) return 60;
            if (n.Contains(q)) return 40;
            int i = 0;
            foreach (char c in n) if (i < q.Length && c == q[i]) i++;
            return i == q.Length ? 20 : 0;
        }

        private static long StorageSize(string s)
        {
            var u = s.ToUpper().Trim();
            if (u.EndsWith("TB") && long.TryParse(u[..^2].Trim(), out var tb)) return tb * 1024L * 1024;
            if (u.EndsWith("GB") && long.TryParse(u[..^2].Trim(), out var gb)) return gb * 1024L;
            if (u.EndsWith("MB") && long.TryParse(u[..^2].Trim(), out var mb)) return mb;
            return long.TryParse(u, out var n) ? n : 0;
        }
    }
}
