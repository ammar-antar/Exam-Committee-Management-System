using System.ComponentModel.DataAnnotations;

namespace projectweb.ViewModel
{
    public class RoleViewModel
    {
        [Required(ErrorMessage = "هذا الحقل مطلوب")]
        public string RoleType { get; set; }
    }
}
