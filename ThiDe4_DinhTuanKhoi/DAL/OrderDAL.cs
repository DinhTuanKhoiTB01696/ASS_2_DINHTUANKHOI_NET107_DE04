using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using ThiDe4_DinhTuanKhoi.Models;

namespace ThiDe4_DinhTuanKhoi.DAL
{
    public class OrderDAL
    {
        private readonly string _conn;
        public string GetConnectionString() => _conn;

        public OrderDAL(IConfiguration config)
        {
            _conn = config.GetConnectionString("DefaultConnection");
        }

        public void Add(Order o)
        {
            using SqlConnection con = new SqlConnection(_conn);
            string sql = "INSERT INTO [Order](OrderDate,CustomerName,TotalAmount) VALUES(@d,@n,@t)";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@d", o.OrderDate);
            cmd.Parameters.AddWithValue("@n", o.CustomerName);
            cmd.Parameters.AddWithValue("@t", o.TotalAmount);
            con.Open();
            cmd.ExecuteNonQuery();
        }

        public List<Order> GetAll()
        {
            List<Order> list = new();
            using SqlConnection con = new SqlConnection(_conn);
            SqlCommand cmd = new("SELECT * FROM [Order]", con);
            con.Open();
            var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                list.Add(new Order
                {
                    Id = (int)rd["Id"],
                    OrderDate = (DateTime)rd["OrderDate"],
                    CustomerName = rd["CustomerName"].ToString(),
                    TotalAmount = (decimal)rd["TotalAmount"]
                });
            }
            return list;
        }

        public Order GetById(int id)
        {
            using SqlConnection con = new SqlConnection(_conn);
            SqlCommand cmd = new("SELECT * FROM [Order] WHERE Id=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            con.Open();
            var rd = cmd.ExecuteReader();
            if (rd.Read())
            {
                return new Order
                {
                    Id = (int)rd["Id"],
                    OrderDate = (DateTime)rd["OrderDate"],
                    CustomerName = rd["CustomerName"].ToString(),
                    TotalAmount = (decimal)rd["TotalAmount"]
                };
            }
            return null;
        }

        public List<Order> GetByDate(DateTime start, DateTime end)
        {
            List<Order> list = new();
            using SqlConnection con = new SqlConnection(_conn);
            SqlCommand cmd = new(
                "SELECT * FROM [Order] WHERE OrderDate BETWEEN @s AND @e", con);
            cmd.Parameters.AddWithValue("@s", start);
            cmd.Parameters.AddWithValue("@e", end);
            con.Open();
            var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                list.Add(new Order
                {
                    Id = (int)rd["Id"],
                    OrderDate = (DateTime)rd["OrderDate"],
                    CustomerName = rd["CustomerName"].ToString(),
                    TotalAmount = (decimal)rd["TotalAmount"]
                });
            }
            return list;
        }

        public void Update(Order o)
        {
            using SqlConnection con = new SqlConnection(_conn);
            SqlCommand cmd = new(
                "UPDATE [Order] SET CustomerName=@n, TotalAmount=@t WHERE Id=@id", con);
            cmd.Parameters.AddWithValue("@id", o.Id);
            cmd.Parameters.AddWithValue("@n", o.CustomerName);
            cmd.Parameters.AddWithValue("@t", o.TotalAmount);
            con.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
