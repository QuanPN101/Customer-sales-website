using _21T1020896.BusinessLayers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SV21T1020896.Web.Controllers
{
    
    public class AccountController : Controller
    {
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password)
        {
            ViewBag.Username = username;

            //Kiểm tra thông tin đầu vào
            if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(username))
            {
                ModelState.AddModelError("Error", "Tài khoản và mật khẩu không được để trống");
                return View();
            }

            // Kiểm tra thông tin đăng nhập có hợp lệ không
            var userAccount = UserAccountService.Authorize(UserTypes.Employee, username, password);
            if (userAccount == null)
            {
                ModelState.AddModelError("Error", "Đăng nhập thất bại");
                return View();
            }

            // đăng nhập thành công ghi nhận trạng thái
            // tạo ra thông tin của người dùng
            var userData = new WebUserData()
            {
                UserId = userAccount.UserID,
                UserName = userAccount.UserName,
                DisplayName = userAccount.DisplayName,
                Photo = userAccount.Photo,
                Roles = userAccount.RoleNames.Split(',').ToList()
            };
            //Ghi nhận trạng thái đăng nhập
            await HttpContext.SignInAsync(userData.CreatePrincipal());

            //Quay về trang chủ
            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        public IActionResult AccessDenined()
        {
            return View();
        }
        public IActionResult ChangePassword()
        {
            return View();
        }
        [HttpPost]
        public IActionResult ChangePassword(string UserName,string oldPassword, string newPassword, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(oldPassword) || string.IsNullOrWhiteSpace(newPassword) || string.IsNullOrWhiteSpace(confirmPassword))
            {
                ModelState.AddModelError("Error", "Vui lòng nhập đầy đủ thông tin.");
                return View();
            }
            if (newPassword != confirmPassword)
            {
                ModelState.AddModelError("Error", "Mật khẩu mới không khớp");
                return View();
            }
            if (ModelState.IsValid == false)// !ModelState.IsValid
            {
                return View();
            }
            try
            {
                
                var userAccount = UserAccountService.Authorize(UserTypes.Employee, UserName, oldPassword);
                if (userAccount == null)
                {
                    ModelState.AddModelError("Error", "Mật khẩu cũ không chính xác");
                    return View();
                }
                else
                {
                    bool result = UserAccountService.ChangedPassword(UserName, newPassword);
                    if (result)
                    {
                        TempData["ChangedPassword"] = "Đổi mật khẩu thành công!";
                        return View();
                    }
                    else
                    {
                        ModelState.AddModelError("Error", "Đổi mật khẩu thất bại.");
                        return View();
                    }
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("Error", "Hệ thống tạm thời gián đoạn");
                return View();
            }
        }
    }
}
