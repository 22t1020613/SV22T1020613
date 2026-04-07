using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020613.BusinessLayers;
using SV22T1020613.Models.Partner;
using SV22T1020613.Shop;
using SV22T1020613.Shop.Models;

namespace SV22T1020613.Shop.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index(bool edit = false)
        {
            var ud = User.GetCustomerData();
            if (ud == null || !int.TryParse(ud.UserId, out int cid))
                return RedirectToAction("Login", "Account");

            var customer = await PartnerDataService.GetCustomerAsync(cid);
            if (customer == null)
                return RedirectToAction("Login", "Account");

            ViewBag.IsEditing = edit;
            ViewBag.CartCount = ShoppingCartHelper.CartItemCount();
            ViewBag.Provinces = await SelectListHelper.Provinces();

            if (TempData["SuccessMessage"] is string msg)
                ViewBag.SuccessMessage = msg;

            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveProfile(Customer data)
        {
            var ud = User.GetCustomerData();
            if (ud == null || !int.TryParse(ud.UserId, out int cid))
                return RedirectToAction("Login", "Account");

            data.CustomerID = cid;

            if (string.IsNullOrWhiteSpace(data.CustomerName))
                ModelState.AddModelError(nameof(data.CustomerName), "Vui lòng nhập họ tên");
            if (string.IsNullOrWhiteSpace(data.Email))
                ModelState.AddModelError(nameof(data.Email), "Vui lòng nhập email");
            else if (!await PartnerDataService.ValidatelCustomerEmailAsync(data.Email, cid))
                ModelState.AddModelError(nameof(data.Email), "Email đã tồn tại trên hệ thống");

            if (!ModelState.IsValid)
            {
                ViewBag.IsEditing = true;
                ViewBag.CartCount = ShoppingCartHelper.CartItemCount();
                ViewBag.Provinces = await SelectListHelper.Provinces();
                return View("Index", data);
            }

            try
            {
                bool ok = await PartnerDataService.UpdateCustomerAsync(data);
                if (!ok)
                {
                    ModelState.AddModelError("", "Cập nhật thất bại!");
                    ViewBag.IsEditing = true;
                    ViewBag.CartCount = ShoppingCartHelper.CartItemCount();
                    ViewBag.Provinces = await SelectListHelper.Provinces();
                    return View("Index", data);
                }
            }
            catch
            {
                ModelState.AddModelError(nameof(data.Email), "Email đã tồn tại trên hệ thống");
                ViewBag.IsEditing = true;
                ViewBag.CartCount = ShoppingCartHelper.CartItemCount();
                ViewBag.Provinces = await SelectListHelper.Provinces();
                return View("Index", data);
            }

            TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            ViewBag.CartCount = ShoppingCartHelper.CartItemCount();
            return View(new ChangePasswordViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.CartCount = ShoppingCartHelper.CartItemCount();
                return View(model);
            }

            var ud = User.GetCustomerData();
            if (ud == null || !int.TryParse(ud.UserId, out int cid))
                return RedirectToAction("Login", "Account");

            var check = CustomerDataService.Authorize(ud.Email ?? "", model.OldPassword);
            if (check == null)
            {
                ModelState.AddModelError(nameof(model.OldPassword), "Mật khẩu hiện tại không đúng");
                ViewBag.CartCount = ShoppingCartHelper.CartItemCount();
                return View(model);
            }

            if (model.OldPassword == model.NewPassword)
            {
                ModelState.AddModelError(nameof(model.NewPassword), "Mật khẩu mới không được trùng mật khẩu hiện tại");
                ViewBag.CartCount = ShoppingCartHelper.CartItemCount();
                return View(model);
            }

            bool ok = CustomerDataService.ChangePassword(cid, model.NewPassword);
            if (!ok)
            {
                ModelState.AddModelError("", "Đổi mật khẩu thất bại, vui lòng thử lại");
                ViewBag.CartCount = ShoppingCartHelper.CartItemCount();
                return View(model);
            }

            await HttpContext.SignOutAsync();
            TempData["SuccessMessage"] = "Đổi mật khẩu thành công! Vui lòng đăng nhập lại.";
            return RedirectToAction("Login", "Account");
        }
    }
}
