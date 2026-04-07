using System.ComponentModel.DataAnnotations;

namespace SV22T1020613.Shop.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email không được để trống")]
        public string UserName { get; set; } = "";

        [Required(ErrorMessage = "Mật khẩu không được để trống")]
        public string Password { get; set; } = "";
    }
}