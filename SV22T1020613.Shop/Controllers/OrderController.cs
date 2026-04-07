using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020613.BusinessLayers;
using SV22T1020613.Models.Sales;
using SV22T1020613.Shop;
using SV22T1020613.Shop.Models;

namespace SV22T1020613.Shop.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private const int PAGE_SIZE = 10;

        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            var cart = ShoppingCartHelper.GetCart();
            if (!cart.Any())
            {
                TempData["WarningMessage"] = "Giỏ hàng trống, vui lòng chọn sản phẩm trước.";
                return RedirectToAction("Index", "Cart");
            }

            var ud = User.GetCustomerData();
            var customer = (ud != null && int.TryParse(ud.UserId, out int cid))
                           ? await PartnerDataService.GetCustomerAsync(cid)
                           : null;

            var model = new PlaceOrderViewModel
            {
                CustomerID = customer?.CustomerID ?? 0,
                CustomerName = customer?.CustomerName ?? "",
                Phone = customer?.Phone ?? "",
                DeliveryAddress = customer?.Address ?? "",
                DeliveryProvince = customer?.Province ?? "",
                CartItems = cart,
                TotalPrice = cart.Sum(x => x.TotalPrice)
            };

            ViewBag.Cart = cart;
            ViewBag.Total = model.TotalPrice;
            ViewBag.CartCount = ShoppingCartHelper.CartItemCount();
            ViewBag.Provinces = await SelectListHelper.Provinces();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(PlaceOrderViewModel model)
        {
            var cart = ShoppingCartHelper.GetCart();
            if (!cart.Any())
                return RedirectToAction("Index", "Cart");

            var ud = User.GetCustomerData();
            if (ud == null || !int.TryParse(ud.UserId, out int customerId))
                return RedirectToAction("Login", "Account");

            if (string.IsNullOrWhiteSpace(model.CustomerName))
                ModelState.AddModelError(nameof(model.CustomerName), "Vui lòng nhập họ tên");

            if (string.IsNullOrWhiteSpace(model.Phone))
                ModelState.AddModelError(nameof(model.Phone), "Vui lòng nhập số điện thoại");

            if (string.IsNullOrWhiteSpace(model.DeliveryAddress))
                ModelState.AddModelError(nameof(model.DeliveryAddress), "Vui lòng nhập địa chỉ giao hàng");

            if (string.IsNullOrWhiteSpace(model.DeliveryProvince))
                ModelState.AddModelError(nameof(model.DeliveryProvince), "Vui lòng chọn tỉnh/thành");

            if (!ModelState.IsValid)
            {
                model.CartItems = cart;
                model.TotalPrice = cart.Sum(x => x.TotalPrice);

                ViewBag.Cart = cart;
                ViewBag.Total = model.TotalPrice;
                ViewBag.CartCount = ShoppingCartHelper.CartItemCount();
                ViewBag.Provinces = await SelectListHelper.Provinces();

                return View("Checkout", model);
            }

            int orderId = await SalesDataService.AddOrderAsync(
                customerId,
                model.DeliveryAddress.Trim(),
                model.DeliveryProvince.Trim());

            if (orderId <= 0)
            {
                ModelState.AddModelError("", "Đặt hàng thất bại, vui lòng thử lại.");

                model.CartItems = cart;
                model.TotalPrice = cart.Sum(x => x.TotalPrice);

                ViewBag.Cart = cart;
                ViewBag.Total = model.TotalPrice;
                ViewBag.CartCount = ShoppingCartHelper.CartItemCount();
                ViewBag.Provinces = await SelectListHelper.Provinces();

                return View("Checkout", model);
            }

            foreach (var item in cart)
            {
                await SalesDataService.AddDetailAsync(new OrderDetail
                {
                    OrderID = orderId,
                    ProductID = item.ProductID,
                    Quantity = item.Quantity,
                    SalePrice = item.SalePrice
                });
            }

            ShoppingCartHelper.ClearCart();

            TempData["SuccessMessage"] = $"Đặt hàng thành công! Mã đơn hàng: #{orderId}";
            return RedirectToAction(nameof(Detail), new { id = orderId });
        }

        [HttpGet]
        public async Task<IActionResult> History(int page = 1, int status = 0)
        {
            var ud = User.GetCustomerData();
            if (ud == null || !int.TryParse(ud.UserId, out int customerId))
                return RedirectToAction("Login", "Account");

            var input = new OrderSearchInput
            {
                Page = page,
                PageSize = PAGE_SIZE,
                SearchValue = "",
                Status = (OrderStatusEnum)status
            };

            var orders = await SalesDataService.ListOrdersByCustomerAsync(customerId, input);

            ViewBag.Input = input;
            ViewBag.CartCount = ShoppingCartHelper.CartItemCount();
            ViewBag.Statuses = SelectListHelper.OrderStatusList();

            return View(orders);
        }

        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            var ud = User.GetCustomerData();
            if (ud == null || !int.TryParse(ud.UserId, out int customerId))
                return RedirectToAction("Login", "Account");

            var order = await SalesDataService.GetOrderByCustomerAsync(customerId, id);
            if (order == null)
            {
                TempData["WarningMessage"] = "Không tìm thấy đơn hàng hoặc bạn không có quyền xem.";
                return RedirectToAction(nameof(History));
            }

            var details = await SalesDataService.ListDetailsAsync(id);

            if (TempData["SuccessMessage"] is string msg)
                ViewBag.SuccessMessage = msg;

            ViewBag.Details = details;
            ViewBag.CartCount = ShoppingCartHelper.CartItemCount();

            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmReceived(int id)
        {
            var ud = User.GetCustomerData();
            if (ud == null || !int.TryParse(ud.UserId, out int customerId))
                return Json(new { success = false, message = "Chưa đăng nhập" });

            var order = await SalesDataService.GetOrderByCustomerAsync(customerId, id);
            if (order == null)
                return Json(new { success = false, message = "Không tìm thấy đơn hàng" });

            if (order.Status != OrderStatusEnum.Shipping)
                return Json(new { success = false, message = "Chỉ xác nhận khi đơn hàng đang giao" });

            if (order.FinishedTime.HasValue)
                return Json(new { success = false, message = "Đơn hàng đã được xác nhận nhận hàng trước đó" });

            bool ok = await SalesDataService.ConfirmReceivedAsync(id, customerId);

            return Json(new
            {
                success = ok,
                message = ok
                    ? "Bạn đã xác nhận nhận hàng thành công. Đơn hàng đã hoàn tất."
                    : "Xác nhận nhận hàng thất bại"
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelOrder(int id)
        {
            var ud = User.GetCustomerData();
            if (ud == null || !int.TryParse(ud.UserId, out int customerId))
                return Json(new { success = false, message = "Chưa đăng nhập" });

            var order = await SalesDataService.GetOrderByCustomerAsync(customerId, id);
            if (order == null)
                return Json(new { success = false, message = "Không tìm thấy đơn hàng" });

            if (order.Status != OrderStatusEnum.New)
                return Json(new { success = false, message = "Chỉ có thể hủy đơn hàng đang chờ xác nhận" });

            bool ok = await SalesDataService.CancelOrderAsync(id);

            return Json(new
            {
                success = ok,
                message = ok ? "Đã hủy đơn hàng thành công" : "Hủy đơn hàng thất bại"
            });
        }
    }
}
