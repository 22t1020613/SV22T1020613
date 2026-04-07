using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using SV22T1020613.BusinessLayers;
using SV22T1020613.Shop.Models;

namespace SV22T1020613.Shop.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            ViewBag.ReturnUrl = returnUrl;
            ViewBag.SuccessMessage = TempData["SuccessMessage"];
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;

            if (!ModelState.IsValid)
                return View(model);

            var customer = CustomerDataService.Authorize(model.UserName, model.Password);

            if (customer == null)
            {
                ModelState.AddModelError("", "Email hoặc mật khẩu không đúng");
                return View(model);
            }

            var userData = new CustomerUserData
            {
                UserId = customer.CustomerID.ToString(),
                UserName = customer.Email,
                DisplayName = customer.CustomerName,
                Email = customer.Email
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                userData.CreatePrincipal());

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModel model)
        {
            if (!string.IsNullOrWhiteSpace(model.Password) && model.Password.Length < 6)
                ModelState.AddModelError(nameof(model.Password), "Mật khẩu tối thiểu 6 ký tự");

            if (!ModelState.IsValid)
                return View(model);

            if (CustomerDataService.EmailExists(model.Email))
            {
                ModelState.AddModelError("Email", "Email đã tồn tại");
                return View(model);
            }

            bool ok = CustomerDataService.AddCustomer(
                model.FullName,
                model.Email,
                model.Password
            );

            if (!ok)
            {
                ModelState.AddModelError("", "Đăng ký thất bại");
                return View(model);
            }

            TempData["SuccessMessage"] = "Đăng ký thành công!";
            return RedirectToAction("Login");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            ViewBag.Step = TempData["STEP"] ?? 1;
            ViewBag.OTP = TempData["OTP"];
            ViewBag.Error = TempData["Error"];
            return View();
        }

        [HttpPost]
        public IActionResult ForgotPassword(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                TempData["Error"] = "Vui lòng nhập email";
                return RedirectToAction("ForgotPassword");
            }

            if (!CustomerDataService.EmailExists(email))
            {
                TempData["Error"] = "Email không tồn tại";
                return RedirectToAction("ForgotPassword");
            }

            string otp = new Random().Next(100000, 999999).ToString();

            HttpContext.Session.SetString("RESET_EMAIL", email);
            HttpContext.Session.SetString("RESET_OTP", otp);

            TempData["STEP"] = 2;
            TempData["OTP"] = otp;

            return RedirectToAction("ForgotPassword");
        }

        [HttpPost]
        public IActionResult VerifyOtp(string otp)
        {
            var savedOtp = HttpContext.Session.GetString("RESET_OTP");

            if (string.IsNullOrEmpty(otp) || otp != savedOtp)
            {
                TempData["STEP"] = 2;
                TempData["Error"] = "Sai mã xác nhận";
                TempData["OTP"] = savedOtp;
                return RedirectToAction("ForgotPassword");
            }

            TempData["STEP"] = 3;
            return RedirectToAction("ForgotPassword");
        }

        [HttpPost]
        public IActionResult ResetPassword(string newPassword)
        {
            var email = HttpContext.Session.GetString("RESET_EMAIL");
            var savedOtp = HttpContext.Session.GetString("RESET_OTP");

            if (email == null)
                return RedirectToAction("ForgotPassword");

            if (string.IsNullOrEmpty(newPassword) || newPassword.Length < 6)
            {
                TempData["STEP"] = 3;
                TempData["Error"] = "Mật khẩu tối thiểu 6 ký tự";
                TempData["OTP"] = savedOtp;
                return RedirectToAction("ForgotPassword");
            }

            CustomerDataService.ResetPassword(email, newPassword);

            HttpContext.Session.Clear();

            TempData["SuccessMessage"] = "Đổi mật khẩu thành công";
            return RedirectToAction("Login");
        }
    }
}
