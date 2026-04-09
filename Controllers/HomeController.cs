using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace projectweb.Controllers
{
    [Authorize] // هذا السطر يجعل الصفحة لا تفتح إلا للمسجلين، ويوجه غير المسجل للـ Login تلقائياً
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // حماية إضافية: لو الطالب حاول يدخل على الـ Home (التي هي لوحة الأدمن)
            // نوجهه فوراً لمكانه الصحيح بناءً على دوره
            if (User.IsInRole("Student"))
            {
                return RedirectToAction("Index", "StudentPortal");
            }
            else if (User.IsInRole("Staff"))
            {
                return RedirectToAction("Index", "StaffPortal");
            }

            // فقط الـ Admin سيكمل ليرى صفحة الـ Home (Dashboard)
            return View();
        }
    }
}