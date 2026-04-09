using System.ComponentModel.DataAnnotations;

namespace projectweb.ViewModel
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "هذا الحقل مطلوب")]
        [EmailAddress(ErrorMessage = "البريد الإلكتروني غير صالح")]
        public string Email { get; set; }

        [Required(ErrorMessage = "هذا الحقل مطلوب")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        public bool IsPrisist { get; set; }

    }
}
