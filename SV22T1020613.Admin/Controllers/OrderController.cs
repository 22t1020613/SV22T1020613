using Microsoft.AspNetCore.Mvc;
using SV22T1020613.BusinessLayers;
using SV22T1020613.Models.Catalog;
using SV22T1020613.Models.Sales;

namespace SV22T1020613.Admin.Controllers
{
    public class OrderController : Controller
    {
        private const int PAGESIZE = 10;
        private const string ORDER_SEARCH = "OrderSearchInput";
        private const string SEARCH_PRODUCT = "SearchProductToSale";

        public IActionResult Index()
        {
            ViewBag.Title = "Quan ly don hang";

            var input = ApplicationContext.GetSessionData<OrderSearchInput>(ORDER_SEARCH);
            if (input == null)
            {
                input = new OrderSearchInput()
                {
                    Page = 1,
                    PageSize = PAGESIZE,
                    SearchValue = "",
                    Status = (OrderStatusEnum)0,
                    DateFrom = null,
                    DateTo = null
                };
            }

            return View(input);
        }

        [HttpPost]
        public IActionResult Search(OrderSearchInput input)
        {
            if (input == null)
            {
                input = new OrderSearchInput()
                {
                    Page = 1,
                    PageSize = PAGESIZE,
                    SearchValue = "",
                    Status = (OrderStatusEnum)0,
                    DateFrom = null,
                    DateTo = null
                };
            }

            if (input.Page <= 0)
                input.Page = 1;

            if (input.PageSize <= 0)
                input.PageSize = PAGESIZE;

            if (input.SearchValue == null)
                input.SearchValue = "";

            ApplicationContext.SetSessionData(ORDER_SEARCH, input);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> SearchResult(int page = 1, string searchValue = "", OrderStatusEnum status = (OrderStatusEnum)0, string dateFrom = "", string dateTo = "")
        {
            var input = ApplicationContext.GetSessionData<OrderSearchInput>(ORDER_SEARCH);
            if (input == null)
            {
                input = new OrderSearchInput()
                {
                    Page = page,
                    PageSize = PAGESIZE,
                    SearchValue = searchValue ?? "",
                    Status = status,
                    DateFrom = ParseDateString(dateFrom),
                    DateTo = ParseDateString(dateTo)
                };
            }

            input.Page = page;
            if (input.PageSize <= 0)
                input.PageSize = PAGESIZE;

            input.SearchValue = searchValue ?? "";
            input.Status = status;
            input.DateFrom = ParseDateString(dateFrom);
            input.DateTo = ParseDateString(dateTo);

            ApplicationContext.SetSessionData(ORDER_SEARCH, input);

            var result = await SalesDataService.ListOrdersAsync(input);
            return View(result);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var data = await SalesDataService.GetOrderAsync(id);
            if (data == null)
                return RedirectToAction("Index");

            var orderDetails = await SalesDataService.ListDetailsAsync(id);
            if (orderDetails != null)
                ViewBag.OrderDetails = orderDetails;

            if (TempData["SuccessMessage"] is string successMessage)
                ViewBag.SuccessMessage = successMessage;

            if (TempData["ErrorMessage"] is string errorMessage)
                ViewBag.ErrorMessage = errorMessage;

            ViewBag.Title = "Chi tiet don hang";
            return View(data);
        }

        public IActionResult Create()
        {
            var input = ApplicationContext.GetSessionData<ProductSearchInput>(SEARCH_PRODUCT);
            if (input == null)
            {
                input = new ProductSearchInput()
                {
                    Page = 1,
                    PageSize = 3,
                    SearchValue = "",
                    CategoryID = 0,
                    SupplierID = 0,
                    MinPrice = 0,
                    MaxPrice = 0
                };
            }

            return View(input);
        }

        public async Task<IActionResult> SearchProduct(ProductSearchInput input)
        {
            if (input == null)
            {
                input = new ProductSearchInput()
                {
                    Page = 1,
                    PageSize = 3,
                    SearchValue = "",
                    CategoryID = 0,
                    SupplierID = 0,
                    MinPrice = 0,
                    MaxPrice = 0
                };
            }

            if (input.Page <= 0)
                input.Page = 1;

            if (input.PageSize <= 0)
                input.PageSize = 3;

            if (input.SearchValue == null)
                input.SearchValue = "";

            var result = await CatalogDataService.ListProductsAsync(input);
            ApplicationContext.SetSessionData(SEARCH_PRODUCT, input);
            return View(result);
        }

        public IActionResult ShowCart()
        {
            var cart = ShoppingCartHelper.GetShoppingCart();
            return View(cart);
        }

        public async Task<IActionResult> AddCartItem(int productId = 0, int quantity = 0, decimal price = 0)
        {
            if (productId <= 0)
                return Json(new ApiResult(0, "Ma mat hang khong hop le"));

            if (quantity <= 0)
                return Json(new ApiResult(0, "So luong phai lon hon 0"));

            if (price < 0)
                return Json(new ApiResult(0, "Gia ban khong hop le"));

            var product = await CatalogDataService.GetProductAsync(productId);
            if (product == null)
                return Json(new ApiResult(0, "Mat hang khong ton tai"));

            if (!product.IsSelling)
                return Json(new ApiResult(0, "Mat hang nay da ngung ban"));

            var item = new OrderDetailViewInfo()
            {
                ProductID = productId,
                ProductName = product.ProductName,
                Unit = product.Unit,
                Photo = product.Photo ?? "",
                Quantity = quantity,
                SalePrice = price
            };

            ShoppingCartHelper.AddItemToCart(item);
            return Json(new ApiResult(1, ""));
        }

        public IActionResult Delete(int id)
        {
            TempData["ErrorMessage"] = "He thong khong cho phep xoa don hang da dat.";
            return RedirectToAction("Detail", new { id });
        }

        [HttpPost]
        public IActionResult Delete(int orderID, string returnUrl = "")
        {
            TempData["ErrorMessage"] = "He thong khong cho phep xoa don hang da dat.";
            return RedirectToAction("Detail", new { id = orderID });
        }

        public IActionResult EditCartItem(int productId)
        {
            var item = ShoppingCartHelper.GetCartItem(productId);
            return PartialView(item);
        }

        [HttpPost]
        public IActionResult UpdateCartItem(int productID, int quantity, decimal salePrice)
        {
            if (productID <= 0)
                return Json(new ApiResult(0, "Ma mat hang khong hop le"));

            if (quantity <= 0)
                return Json(new ApiResult(0, "So luong phai lon hon 0"));

            if (salePrice < 0)
                return Json(new ApiResult(0, "Gia ban khong hop le"));

            ShoppingCartHelper.UpdateCartItem(productID, quantity, salePrice);
            return Json(new ApiResult(1, ""));
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(int customerID = 0, string province = "", string address = "")
        {
            var cart = ShoppingCartHelper.GetShoppingCart();
            if (cart == null || cart.Count == 0)
                return Json(new ApiResult(0, "Gio hang dang trong"));

            if (string.IsNullOrWhiteSpace(province))
                return Json(new ApiResult(0, "Vui long chon tinh/thanh giao hang"));

            if (string.IsNullOrWhiteSpace(address))
                return Json(new ApiResult(0, "Vui long nhap dia chi giao hang"));

            try
            {
                int orderID = await SalesDataService.AddOrderAsync(customerID, address, province);

                foreach (var item in cart)
                {
                    await SalesDataService.AddDetailAsync(new OrderDetail()
                    {
                        OrderID = orderID,
                        ProductID = item.ProductID,
                        Quantity = item.Quantity,
                        SalePrice = item.SalePrice
                    });
                }

                ShoppingCartHelper.ClearCart();
                return Json(new ApiResult(orderID, ""));
            }
            catch
            {
                return Json(new ApiResult(0, "Loi khi tao don hang"));
            }
        }

        public IActionResult DeleteCartItem(int productId)
        {
            if (Request.Method == "POST")
            {
                ShoppingCartHelper.RemoveItemFromCart(productId);
                return Json(new ApiResult(1, ""));
            }

            ViewBag.ProductID = productId;
            return PartialView();
        }

        public IActionResult ClearCart()
        {
            if (Request.Method == "POST")
            {
                ShoppingCartHelper.ClearCart();
                return Json(new ApiResult(1, ""));
            }

            return PartialView();
        }

        public IActionResult Accept(int id)
        {
            ViewBag.OrderID = id;
            return PartialView();
        }

        [HttpPost]
        public async Task<IActionResult> Accept(int id, string returnUrl = "")
        {
            bool ok = await SalesDataService.AcceptOrderAsync(id, GetCurrentEmployeeId());
            TempData[ok ? "SuccessMessage" : "ErrorMessage"] = ok
                ? "Da duyet don hang thanh cong."
                : "Khong the duyet don hang o trang thai hien tai.";
            return RedirectToAction("Detail", new { id });
        }

        public IActionResult Reject(int id)
        {
            ViewBag.OrderID = id;
            return PartialView();
        }

        [HttpPost]
        public async Task<IActionResult> Reject(int id, string returnUrl = "")
        {
            bool ok = await SalesDataService.RejectOrderAsync(id, GetCurrentEmployeeId());
            TempData[ok ? "SuccessMessage" : "ErrorMessage"] = ok
                ? "Da tu choi don hang."
                : "Khong the tu choi don hang o trang thai hien tai.";
            return RedirectToAction("Detail", new { id });
        }

        public IActionResult Cancel(int id)
        {
            ViewBag.OrderID = id;
            return PartialView();
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int id, string returnUrl = "")
        {
            bool ok = await SalesDataService.CancelOrderAsync(id);
            TempData[ok ? "SuccessMessage" : "ErrorMessage"] = ok
                ? "Da huy don hang."
                : "Khong the huy don hang o trang thai hien tai.";
            return RedirectToAction("Detail", new { id });
        }

        public async Task<IActionResult> Shipping(int id, int shipperId = 0)
        {
            ViewBag.OrderID = id;
            ViewBag.SelectedShipperID = shipperId;
            ViewBag.Shippers = await SelectListHelper.Shippers();
            return PartialView();
        }

        [HttpPost]
        public async Task<IActionResult> Shipping(int id, int shipperId, string returnUrl = "")
        {
            if (shipperId <= 0)
            {
                ViewBag.OrderID = id;
                ViewBag.SelectedShipperID = shipperId;
                ViewBag.Shippers = await SelectListHelper.Shippers();
                ViewBag.ErrorMessage = "Vui long chon nguoi giao hang.";
                return PartialView();
            }

            bool ok = await SalesDataService.ShipOrderAsync(id, shipperId);
            TempData[ok ? "SuccessMessage" : "ErrorMessage"] = ok
                ? "Don hang da chuyen sang trang thai dang giao."
                : "Khong the chuyen giao don hang o trang thai hien tai.";
            return RedirectToAction("Detail", new { id });
        }

        public IActionResult Finish(int id)
        {
            ViewBag.OrderID = id;
            return PartialView();
        }

        [HttpPost]
        public async Task<IActionResult> Finish(int id, string returnUrl = "")
        {
            bool ok = await SalesDataService.CompleteOrderAsync(id);
            TempData[ok ? "SuccessMessage" : "ErrorMessage"] = ok
                ? "Da hoan tat don hang."
                : "Khong the hoan tat don hang khi khach chua xac nhan nhan hang.";
            return RedirectToAction("Detail", new { id });
        }

        private DateTime? ParseDateString(string dateString)
        {
            if (string.IsNullOrWhiteSpace(dateString))
                return null;

            if (DateTime.TryParse(dateString, out var result))
                return result;

            return null;
        }

        private int GetCurrentEmployeeId()
        {
            var userData = User.GetUserData();
            if (userData != null && int.TryParse(userData.UserId, out int employeeId) && employeeId > 0)
                return employeeId;

            return 1;
        }
    }
}

