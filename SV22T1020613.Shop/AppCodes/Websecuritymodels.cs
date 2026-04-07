using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace SV22T1020613.Shop
{
    /// <summary>
    /// Thông tin khách hàng lưu trong cookie đăng nhập
    /// </summary>
    public class CustomerUserData
    {
        public string? UserId { get; set; }       // CustomerID
        public string? UserName { get; set; }     // Email
        public string? DisplayName { get; set; }  // CustomerName
        public string? Email { get; set; }
        public string? ContactName { get; set; }

        private List<Claim> Claims
        {
            get
            {
                return new List<Claim>
                {
                    new Claim(nameof(UserId),      UserId      ?? ""),
                    new Claim(nameof(UserName),    UserName    ?? ""),
                    new Claim(nameof(DisplayName), DisplayName ?? ""),
                    new Claim(nameof(Email),       Email       ?? ""),
                    new Claim(nameof(ContactName), ContactName ?? ""),
                    new Claim(ClaimTypes.Role, "customer")
                };
            }
        }

        public ClaimsPrincipal CreatePrincipal()
        {
            var identity = new ClaimsIdentity(Claims, CookieAuthenticationDefaults.AuthenticationScheme);
            return new ClaimsPrincipal(identity);
        }
    }

    public static class CustomerUserExtensions
    {
        public static CustomerUserData? GetCustomerData(this ClaimsPrincipal principal)
        {
            try
            {
                if (principal == null || principal.Identity == null || !principal.Identity.IsAuthenticated)
                    return null;

                return new CustomerUserData
                {
                    UserId = principal.FindFirstValue(nameof(CustomerUserData.UserId)),
                    UserName = principal.FindFirstValue(nameof(CustomerUserData.UserName)),
                    DisplayName = principal.FindFirstValue(nameof(CustomerUserData.DisplayName)),
                    Email = principal.FindFirstValue(nameof(CustomerUserData.Email)),
                    ContactName = principal.FindFirstValue(nameof(CustomerUserData.ContactName))
                };
            }
            catch { return null; }
        }
    }
}