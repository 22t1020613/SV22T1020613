using SV22T1020613.Models.Partner;

namespace SV22T1020613.Admin.Models
{
    public class CustomerChangePasswordViewModel
    {
        public Customer Customer { get; set; } = new Customer();
        public string NewPassword { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
