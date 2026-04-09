using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace projectweb.Controllers
{
    [Authorize(Roles = "Student")] // تأمين الصفحة للطلاب فقط
    public class StudentPortalController : Controller
    {
        public IActionResult Index()
        {
            // ملاحظة: هنا لاحقاً سنقوم بجلب بيانات الطالب من قاعدة البيانات
            // حالياً سنعرض صفحة ثابتة للتأكد من نجاح التوجيه
            return View();
        }
    }
}