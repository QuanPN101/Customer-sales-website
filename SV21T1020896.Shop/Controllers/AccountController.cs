using _21T1020896.BusinessLayers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV21T1020896.DomainModels;

namespace SV21T1020896.Shop.Controllers
{
    public class AccountController : Controller
    {
        [Authorize]
        public IActionResult Index()
        {
            var userdata = User.GetUserData();
            int customerID = int.Parse(userdata.UserId);

            var data = CommonDataService.GetCustomer(customerID);
            if (data == null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View(data);
        }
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
            var userAccount = UserAccountService.Authorize(UserTypes.Customer, username, password);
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
                ContactName = userAccount.ContactName,
                Address = userAccount.Address,
                Phone = userAccount.Phone,
                Province = userAccount.Province,
                Photo = userAccount.Photo,
                Roles = userAccount.RoleNames.Split(',').ToList()
            };
            //Ghi nhận trạng thái đăng nhập
            await HttpContext.SignInAsync(userData.CreatePrincipal());

            //Quay về trang chủ
            return RedirectToAction("Index", "Home");
        }
        [Authorize]
        public IActionResult ChangePassword()
        {
            return View();
        }
        [Authorize]
        [HttpPost]
        public IActionResult ChangePassword(string oldPassword, string newPassword, string confirmPassword)
        {
            var userData = User.GetUserData();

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
                
                var userAccount = UserAccountService.Authorize(UserTypes.Customer, userData.UserName, oldPassword);
                if (userAccount == null)
                {
                    ModelState.AddModelError("Error", "Mật khẩu cũ không chính xác");
                    return View();
                }
                else
                {
                    bool result = UserAccountService.ChangedPasswordCustomer(userData.UserName, newPassword);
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
        [Authorize]
        public IActionResult Edit()
        {
            var userdata = User.GetUserData();
            int customerID = int.Parse(userdata.UserId);

            var data = CommonDataService.GetCustomer(customerID);
            if (data == null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View(data);
        }
        [Authorize]
        [HttpPost]
        public IActionResult Save(Customer data)
        {
            //kiem tra dl dau vao
            if (string.IsNullOrWhiteSpace(data.CustomerName))
                ModelState.AddModelError(nameof(data.CustomerName), "Tên của bạn không được để trống");
            if (string.IsNullOrWhiteSpace(data.ContactName))
                ModelState.AddModelError(nameof(data.ContactName), "Liên hệ không được để trống");
            if (string.IsNullOrWhiteSpace(data.Phone))
                ModelState.AddModelError(nameof(data.Phone), "Số điện thoại không được để trống");
            if (string.IsNullOrWhiteSpace(data.Email))
                ModelState.AddModelError(nameof(data.Email), "Email không được để trống");
            if (string.IsNullOrWhiteSpace(data.Address))
                ModelState.AddModelError(nameof(data.Address), "Địa chỉ không được để trống");
            if (string.IsNullOrEmpty(data.Province))
                ModelState.AddModelError(nameof(data.Province), "Tỉnh thành không được để trống");

            //dua vao thuoc tinh IsValid cua modelstate de biet co ton tai loi hay khong?
            if (ModelState.IsValid == false)
            {
                return View("Edit", data);
            }
            try
            {
                //cap nhat
                bool result = CommonDataService.UpdateCustomer(data);
                if (result == false)
                {
                    ModelState.AddModelError(nameof(data.Email), "Số điện thoại hoặc Email đã tồn tại");
                    ModelState.AddModelError(nameof(data.Phone), "Số điện thoại hoặc Email đã tồn tại");
                    return View("Edit", data);
                }
                
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("Error", ex.Message);
                return View("Edit", data);
            }
        }
        public IActionResult Register()
        {
            var data = new Customer()
            {
                CustomerID = 0,
            };
            return View(data);
        }

        [HttpPost]
        public IActionResult SaveRegister(Customer data,string password, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(confirmPassword))
            {
                ModelState.AddModelError("Error", "Vui lòng nhập đầy đủ thông tin.");
                return View("Register", data);
            }
            if (password != confirmPassword)
            {
                ModelState.AddModelError("Error", "Mật khẩu mới không khớp");
                return View("Register", data);
            }
            if (ModelState.IsValid == false)// !ModelState.IsValid
            {
                return View("Register", data);
            }
            try
            {
                
                if(data.CustomerID == 0)
                {
                    int id = UserAccountService.RegisterCustomer(data.CustomerName, data.Email, password);
                    if (id == -1)
                    {
                        ModelState.AddModelError(nameof(data.Email), "Email của bạn đã được sử dụng");
                        return View("Register", data);
                    }
                }
                return RedirectToAction("Login");

            }
            catch (Exception ex)
            {
                ModelState.AddModelError("Error", "Hệ thống tạm thời gián đoạn");
                return View("Register");
            }
        }
    
        public IActionResult ControlSidebar()
        {
            return PartialView();
        }
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

    }
}
