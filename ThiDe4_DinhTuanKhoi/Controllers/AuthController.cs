using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using ThiDe4_DinhTuanKhoi.DAL;
using ThiDe4_DinhTuanKhoi.Models;

namespace ThiDe4_DinhTuanKhoi.Controllers
{
    public class AuthController : Controller
    {
        private readonly UserDAL _dal;

        public AuthController(UserDAL dal)
        {
            _dal = dal;
        }

        // ================= LOGIN =================

        public IActionResult Login()
        {
            // Nếu đã login thì điều hướng theo quyền
            if (HttpContext.Session.GetString("USERNAME") != null)
            {
                var role = HttpContext.Session.GetString("ROLE");

                if (role == "Admin")
                    return RedirectToAction("Index", "Admin");

                return RedirectToAction("Create", "Order");
            }

            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            var user = _dal.Login(username, password);
            if (user != null)
            {
                HttpContext.Session.SetString("USERNAME", user.Username);
                HttpContext.Session.SetString("ROLE", user.Role);

                if (user.Role == "Admin")
                    return RedirectToAction("Index", "Admin");
                else
                    return RedirectToAction("Create", "Order"); // Đưa thẳng vào đặt hàng
            }

            ViewBag.Error = "Sai tài khoản hoặc mật khẩu";
            return View();
        }

        // ================= REGISTER =================

        public IActionResult Register()
        {
            // Nếu đã login thì không cho đăng ký
            if (HttpContext.Session.GetString("USERNAME") != null)
                return RedirectToAction("Login");

            return View();
        }

        [HttpPost]
        public IActionResult Register(User model)
        {
            if (!ModelState.IsValid)
                return View(model);

            model.Role = "User";
            try
            {
                _dal.Register(model);

                // TỰ ĐỘNG LOGIN SAU KHI ĐĂNG KÝ THÀNH CÔNG
                HttpContext.Session.SetString("USERNAME", model.Username);
                HttpContext.Session.SetString("ROLE", "User");

                TempData["Success"] = "Đăng ký thành công! Chào mừng bạn.";
                return RedirectToAction("Create", "Order"); // Đưa thẳng vào đặt hàng
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }

        // ================= LOGOUT =================

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
