using Microsoft.AspNetCore.Mvc;
using SV22T1020613.BusinessLayers;
using SV22T1020613.Models.Catalog;
using SV22T1020613.Models.Common;
using SV22T1020613.Shop;

namespace SV22T1020613.Shop.Controllers
{
    public class HomeController : Controller
    {
        public async Task<IActionResult> Index()
        {
            var input = new ProductSearchInput { Page = 1, PageSize = 8, SearchValue = "" };
            var products = await CatalogDataService.ListProductsAsync(input);

            var catInput = new PaginationSearchInput { Page = 1, PageSize = 10_000 };
            var categories = await CatalogDataService.ListCategoriesAsync(catInput);

            ViewBag.Categories = categories.DataItems;
            ViewBag.CartCount = ShoppingCartHelper.CartItemCount();
            return View(products.DataItems); // List<Product>
        }

        public IActionResult Error() => View();
    }
}