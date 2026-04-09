using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using projectweb.ViewModel;
using System.Threading.Tasks;
using System.Linq;

namespace projectweb.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        public AccountController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel account)
        {
            if (ModelState.IsValid)
            {
                // إنشاء المستخدم وتعيين الإيميل كاسم مستخدم (UserName = Email)
                IdentityUser user = new IdentityUser
                {
                    UserName = account.Email,
                    Email = account.Email
                };

                var result = await _userManager.CreateAsync(user, account.Password);

                if (result.Succeeded)
                {
                    // إسناد الدور المختاره (Student أو Staff) فقط
                    if (account.SelectedRole == "Student" || account.SelectedRole == "Staff")
                    {
                        await _userManager.AddToRoleAsync(user, account.SelectedRole);
                    }

                    await _signInManager.SignInAsync(user, isPersistent: false);

                    // التوجيه بناءً على الدور
                    return RedirectAfterLogin(account.SelectedRole);
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
            return View(account);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel login)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(login.Email);
                if (user != null)
                {
                    var result = await _signInManager.PasswordSignInAsync(user, login.Password, login.IsPrisist, false);

                    if (result.Succeeded)
                    {
                        // جلب أدوار المستخدم لتحديد وجهته
                        var roles = await _userManager.GetRolesAsync(user);
                        var userRole = roles.FirstOrDefault();

                        return RedirectAfterLogin(userRole);
                    }
                }
                ModelState.AddModelError("", "البريد الإلكتروني أو كلمة المرور غير صحيحة");
            }
            return View(login);
        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        }

        // دالة التوجيه حسب الأدوار المحددة
        private IActionResult RedirectAfterLogin(string role)
        {
            if (role == "Admin")
            {
                return RedirectToAction("Index", "Home"); // يذهب للأدمن 
            }
            else if (role == "Staff")
            {
                return RedirectToAction("Index", "StaffPortal"); // صفحة الموظف الخاصة
            }
            else if (role == "Student")
            {
                return RedirectToAction("Index", "StudentPortal"); // صفحة الطالب الخاصة
            }

            return RedirectToAction("Index", "Home");
        }
    }
}