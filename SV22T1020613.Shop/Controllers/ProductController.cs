using Microsoft.AspNetCore.Mvc;
using SV22T1020613.BusinessLayers;
using SV22T1020613.Models.Catalog;
using SV22T1020613.Models.Common;
using SV22T1020613.Shop;

namespace SV22T1020613.Shop.Controllers
{
    public class ProductController : Controller
    {
        private const int PAGE_SIZE = 12;
        private const string SEARCH_KEY = "ShopProductSearch";

        // ─── DANH SÁCH + TÌM KIẾM ─────────────────────────────────────────────
        public async Task<IActionResult> Index(
    int page = 1,
    string searchValue = "",
    int categoryId = 0,
    decimal minPrice = 0,
    decimal maxPrice = 0)
        {
            var input = new ProductSearchInput
            {
                Page = page,
                PageSize = PAGE_SIZE,
                SearchValue = searchValue ?? "",
                CategoryID = categoryId,
                MinPrice = minPrice,
                MaxPrice = maxPrice
            };

            var products = await CatalogDataService.ListProductsAsync(input);

            var categories = await CatalogDataService.ListCategoriesAsync(
                new PaginationSearchInput { Page = 1, PageSize = 1000 });
            ApplicationContext.SetSessionData(SEARCH_KEY, input);
            ViewBag.Input = input;
            ViewBag.Categories = categories.DataItems;
            ViewBag.CartCount = ShoppingCartHelper.CartItemCount();

            return View(products);
        }

        // ─── GỢI Ý TÌM KIẾM (AJAX) ───────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> Suggest(string q = "")
        {
            if (string.IsNullOrWhiteSpace(q) || q.Length < 2)
                return Json(new object[0]);
            var results = await CatalogDataService.ListProductsAsync(new ProductSearchInput
            {
                Page = 1, PageSize = 6, SearchValue = q.Trim()
            });
            var items = results.DataItems?.Select(p => new {
                p.ProductID, p.ProductName, p.Price, p.Photo
            });
            return Json(items);
        }

        // ─── CHI TIẾT SẢN PHẨM ────────────────────────────────────────────────
        public async Task<IActionResult> Detail(int id)
        {
            var product = await CatalogDataService.GetProductAsync(id);
            if (product == null)
                return RedirectToAction(nameof(Index));

            var photos = await CatalogDataService.ListPhotosAsync(id);
            var attributes = await CatalogDataService.ListAttributesAsync(id);
            var input = ApplicationContext.GetSessionData<ProductSearchInput>(SEARCH_KEY)
                             ?? new ProductSearchInput { Page = 1, PageSize = PAGE_SIZE };

            ViewBag.Photos = photos;
            ViewBag.Attributes = attributes;
            ViewBag.SearchInput = input;
            ViewBag.CartCount = ShoppingCartHelper.CartItemCount();
            return View(product); // Product
        }

    }
}