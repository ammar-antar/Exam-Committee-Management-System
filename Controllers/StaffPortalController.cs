using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace projectweb.Controllers
{
    [Authorize(Roles = "Staff")] // تأمين الصفحة للموظفين فقط
    public class StaffPortalController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}