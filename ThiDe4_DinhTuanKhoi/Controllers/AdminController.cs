using Microsoft.AspNetCore.Mvc;
using ThiDe4_DinhTuanKhoi.DAL;
using ThiDe4_DinhTuanKhoi.Models;


namespace ThiDe4_DinhTuanKhoi.Controllers
{
    public class AdminController : Controller
    {
        private readonly OrderDAL _dal;

        public AdminController(OrderDAL dal)
        {
            _dal = dal;
        }

        // 🔐 Hàm kiểm tra quyền Admin (dùng chung)
        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("ROLE") == "Admin";
        }

        public IActionResult Index(DateTime? start, DateTime? end)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Auth");

            if (start.HasValue && end.HasValue)
            {
                // Sửa lại cho chắc chắn bao quát cả ngày cuối
                DateTime from = start.Value.Date;
                DateTime to = end.Value.Date.AddDays(1).AddSeconds(-1); // đến 23:59:59 của ngày end

                var data = _dal.GetByDate(from, to);
                return View(data);
            }

            // Khi không có tham số → hiển thị tất cả
            return View(_dal.GetAll());
        }

        public IActionResult Edit(int id)
        {
            // 🔐 CHẶN QUYỀN
            if (!IsAdmin())
                return RedirectToAction("Login", "Auth");

            return View(_dal.GetById(id));
        }

        [HttpPost]
        public IActionResult Edit(Order model)
        {
            // 🔐 CHẶN QUYỀN
            if (!IsAdmin())
                return RedirectToAction("Login", "Auth");

            if (!ModelState.IsValid)
                return View(model);

            _dal.Update(model);
            return RedirectToAction("Index");
        }
    }
}
