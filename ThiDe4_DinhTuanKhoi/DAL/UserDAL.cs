using Microsoft.Data.SqlClient;
using ThiDe4_DinhTuanKhoi.Models;

namespace ThiDe4_DinhTuanKhoi.DAL
{
    public class UserDAL
    {
        private readonly string _conn;

        public UserDAL(IConfiguration config)
        {
            _conn = config.GetConnectionString("DefaultConnection");
        }

        public void Register(User u)
        {
            try
            {
                using SqlConnection con = new SqlConnection(_conn);
                string sql = @"INSERT INTO [User](Username, Password, Role) 
                       VALUES (@Username, @Password, @Role)";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@Username", u.Username);
                cmd.Parameters.AddWithValue("@Password", u.Password);
                cmd.Parameters.AddWithValue("@Role", u.Role ?? "User");
                con.Open();
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601) // Trùng UNIQUE
            {
                throw new Exception("Tên đăng nhập đã tồn tại! Vui lòng chọn tên khác.");
            }
        }


        public User Login(string username, string password)
        {
            using SqlConnection con = new SqlConnection(_conn);
            string sql = "SELECT * FROM [User] WHERE Username=@u AND Password=@p";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", password);
            con.Open();
            var rd = cmd.ExecuteReader();
            if (rd.Read())
            {
                return new User
                {
                    Id = (int)rd["Id"],
                    Username = rd["Username"].ToString(),
                    Role = rd["Role"].ToString()
                };
            }
            return null;
        }
    }
}
