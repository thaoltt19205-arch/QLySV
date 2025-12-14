using Microsoft.Data.SqlClient;
using QLySV.BackEnd.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace QLySV.BackEnd.URepo;

public class UserRepo
{
    //Lấy ra role của users đăng nhập vào hệ thống
    public string validateLogin(string username = "", string password = "")
    {
        using (SqlConnection conn = DBHelper.GetConnection())
        {
            conn.Open(); // Mở kết nối
            string sql = @"Select Role from Users where ";
            sql += @"Username = @username and PasswordHash = @password and TrangThai = 1";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", hashPassword(password));

                object result = cmd.ExecuteScalar();
                return result?.ToString();
            }
        }
    }
    //Mã và giải mã mật khẩu
    public static string hashPassword(string password)
    {
        using (SHA256 sha256 = SHA256.Create())
        {
            //làm cái gì đó để mã hóa và giải mã ở đây
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            StringBuilder builder = new StringBuilder();
            foreach (byte b in bytes)
            {
                builder.Append(b.ToString("x2"));
            }
            return builder.ToString();
        }
    }
    //Update UserPassword
    public bool updateUserPassword(string password)
    {
        using (SqlConnection conn = DBHelper.GetConnection())
        {
            conn.Open(); // Mở kết nối
            string sql = "update Users set passwordHash = @password";
            using (SqlCommand sqlCommand = new SqlCommand(sql, conn))
            {
                sqlCommand.Parameters.AddWithValue("@password", hashPassword(password));
                sqlCommand.ExecuteNonQuery();
                return true;
            }
        }

    }
}
