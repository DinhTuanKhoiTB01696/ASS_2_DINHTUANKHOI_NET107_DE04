using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using ThiDe4_DinhTuanKhoi.DAL;
using ThiDe4_DinhTuanKhoi.Models;
using System.Text.Json;

namespace ThiDe4_DinhTuanKhoi.Controllers
{
    public class OrderController : Controller
    {
        private readonly OrderDAL _dal;
        private readonly IConfiguration _config;

        public OrderController(OrderDAL dal, IConfiguration config)
        {
            _dal = dal;
            _config = config;
        }

        private List<(int Id, string Name, decimal Price)> GetProducts()
        {
            return new List<(int, string, decimal)>
            {
                (1, "Laptop Dell Inspiron", 15000000),
                (2, "iPhone 15 Pro", 28000000),
                (3, "Tai nghe AirPods Pro", 6000000),
                (4, "Chuột không dây Logitech", 800000)
            };
        }

        public IActionResult Create() => View();

        public IActionResult AddToCart(int id, int qty = 1)
        {
            if (qty <= 0) qty = 1;

            var json = HttpContext.Session.GetString("CART");
            var cart = string.IsNullOrEmpty(json)
                ? new Dictionary<int, int>()
                : JsonSerializer.Deserialize<Dictionary<int, int>>(json)!;

            if (cart.ContainsKey(id))
                cart[id] += qty;
            else
                cart[id] = qty;

            HttpContext.Session.SetString("CART", JsonSerializer.Serialize(cart));
            return RedirectToAction("Create");
        }

        // MỚI: Cập nhật số lượng (đặt =0 để xóa)
        [HttpPost]
        public IActionResult UpdateQuantity(int id, int qty)
        {
            var json = HttpContext.Session.GetString("CART");
            if (string.IsNullOrEmpty(json)) return RedirectToAction("Create");

            var cart = JsonSerializer.Deserialize<Dictionary<int, int>>(json)!;

            if (qty <= 0)
                cart.Remove(id);
            else
                cart[id] = qty;

            HttpContext.Session.SetString("CART", JsonSerializer.Serialize(cart));
            return RedirectToAction("Create");
        }

        // MỚI: Xóa 1 sản phẩm
        public IActionResult RemoveFromCart(int id)
        {
            var json = HttpContext.Session.GetString("CART");
            if (string.IsNullOrEmpty(json)) return RedirectToAction("Create");

            var cart = JsonSerializer.Deserialize<Dictionary<int, int>>(json)!;
            cart.Remove(id);

            HttpContext.Session.SetString("CART", JsonSerializer.Serialize(cart));
            return RedirectToAction("Create");
        }

        public IActionResult ClearCart()
        {
            HttpContext.Session.Remove("CART");
            return RedirectToAction("Create");
        }

        [HttpPost]
        public IActionResult Create(Order model)
        {
            // BỎ QUA VALIDATION CHO TotalAmount VÌ BACKEND TỰ TÍNH VÀ GÁN
            ModelState.Remove("TotalAmount");
            model.OrderDate = DateTime.Today;

            if (!ModelState.IsValid)
                return View(model);

            var json = HttpContext.Session.GetString("CART");
            if (string.IsNullOrEmpty(json) || !JsonSerializer.Deserialize<Dictionary<int, int>>(json)!.Any())
            {
                ModelState.AddModelError("", "Giỏ hàng trống! Vui lòng chọn sản phẩm.");
                return View(model);
            }

            var cart = JsonSerializer.Deserialize<Dictionary<int, int>>(json)!;
            var products = GetProducts();

            decimal totalAmount = cart.Sum(item =>
            {
                var p = products.FirstOrDefault(x => x.Id == item.Key);
                return p.Id != 0 ? p.Price * item.Value : 0;
            });

            if (totalAmount <= 0)
            {
                ModelState.AddModelError("", "Tổng tiền không hợp lệ.");
                return View(model);
            }

            model.TotalAmount = totalAmount;
            model.OrderDate = DateTime.Now;

            string connString = _config.GetConnectionString("DefaultConnection");
            using SqlConnection con = new SqlConnection(connString);
            con.Open();
            using var transaction = con.BeginTransaction();
            try
            {
                string sqlOrder = @"INSERT INTO [Order] (OrderDate, CustomerName, TotalAmount)
                            OUTPUT INSERTED.Id
                            VALUES (@OrderDate, @CustomerName, @TotalAmount)";
                using SqlCommand cmdOrder = new SqlCommand(sqlOrder, con, transaction);
                cmdOrder.Parameters.AddWithValue("@OrderDate", model.OrderDate);
                cmdOrder.Parameters.AddWithValue("@CustomerName", model.CustomerName);
                cmdOrder.Parameters.AddWithValue("@TotalAmount", model.TotalAmount);
                int orderId = (int)cmdOrder.ExecuteScalar();

                string sqlDetail = @"INSERT INTO OrderDetail (OrderId, ProductId, Quantity, UnitPrice)
                             VALUES (@OrderId, @ProductId, @Quantity, @UnitPrice)";
                foreach (var item in cart)
                {
                    var p = products.FirstOrDefault(x => x.Id == item.Key);
                    if (p.Id == 0) continue;
                    using SqlCommand cmdDetail = new SqlCommand(sqlDetail, con, transaction);
                    cmdDetail.Parameters.AddWithValue("@OrderId", orderId);
                    cmdDetail.Parameters.AddWithValue("@ProductId", item.Key);
                    cmdDetail.Parameters.AddWithValue("@Quantity", item.Value);
                    cmdDetail.Parameters.AddWithValue("@UnitPrice", p.Price);
                    cmdDetail.ExecuteNonQuery();
                }

                transaction.Commit();
                HttpContext.Session.Remove("CART");
                return RedirectToAction("Success");
            }
            catch (Exception)
            {
                transaction.Rollback();
                ModelState.AddModelError("", "Lỗi khi lưu đơn hàng. Vui lòng thử lại.");
                return View(model);
            }
        }

        public IActionResult Success() => View();
    }
}