using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace LiteraApp
{
    // Работа с базой данных через ADO.NET. Все запросы параметризованы.
    public class Db : IUserStore
    {
        // строка подключения хранится только в App.config
        static string ConnectionString
        {
            get { return ConfigurationManager.ConnectionStrings["LiteraDB"].ConnectionString; }
        }

        static SqlConnection Open()
        {
            SqlConnection c = new SqlConnection(ConnectionString);
            c.Open();
            return c;
        }

        const string SelectUser =
            "SELECT u.UserId, u.Login, u.Password, u.FullName, u.RoleId, r.RoleName, " +
            "u.IsBlocked, u.FailedAttempts, u.LastLogin " +
            "FROM Users u JOIN Roles r ON r.RoleId = u.RoleId ";

        static User Read(SqlDataReader r)
        {
            return new User
            {
                UserId = r.GetInt32(0), Login = r.GetString(1), Password = r.GetString(2),
                FullName = r.GetString(3), RoleId = r.GetInt32(4), RoleName = r.GetString(5),
                IsBlocked = r.GetBoolean(6), FailedAttempts = r.GetInt32(7), LastLogin = r.GetDateTime(8)
            };
        }

        public User GetByLogin(string login)
        {
            using (SqlConnection c = Open())
            using (SqlCommand cmd = new SqlCommand(SelectUser + "WHERE u.Login = @login", c))
            {
                cmd.Parameters.AddWithValue("@login", login);
                using (SqlDataReader r = cmd.ExecuteReader())
                    return r.Read() ? Read(r) : null;
            }
        }

        public User GetById(int id)
        {
            using (SqlConnection c = Open())
            using (SqlCommand cmd = new SqlCommand(SelectUser + "WHERE u.UserId = @id", c))
            {
                cmd.Parameters.AddWithValue("@id", id);
                using (SqlDataReader r = cmd.ExecuteReader())
                    return r.Read() ? Read(r) : null;
            }
        }

        public List<UserRow> GetUserRows()
        {
            List<UserRow> list = new List<UserRow>();
            using (SqlConnection c = Open())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT u.UserId, u.Login, u.FullName, r.RoleName, u.IsBlocked, u.LastLogin " +
                "FROM Users u JOIN Roles r ON r.RoleId = u.RoleId ORDER BY u.Login", c))
            using (SqlDataReader r = cmd.ExecuteReader())
                while (r.Read())
                    list.Add(new UserRow
                    {
                        UserId = r.GetInt32(0), Login = r.GetString(1), FullName = r.GetString(2),
                        RoleName = r.GetString(3), Blocked = r.GetBoolean(4) ? "Да" : "Нет",
                        LastLogin = r.GetDateTime(5)
                    });
            return list;
        }

        public List<Role> GetRoles()
        {
            List<Role> list = new List<Role>();
            using (SqlConnection c = Open())
            using (SqlCommand cmd = new SqlCommand("SELECT RoleId, RoleName FROM Roles ORDER BY RoleId", c))
            using (SqlDataReader r = cmd.ExecuteReader())
                while (r.Read()) list.Add(new Role { RoleId = r.GetInt32(0), RoleName = r.GetString(1) });
            return list;
        }

        // есть ли другой пользователь с таким логином (excludeId = 0 при добавлении)
        public bool LoginExists(string login, int excludeId)
        {
            using (SqlConnection c = Open())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM Users WHERE Login = @login AND UserId <> @id", c))
            {
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@id", excludeId);
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public void Insert(User u)
        {
            using (SqlConnection c = Open())
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO Users (Login, Password, FullName, RoleId, IsBlocked, FailedAttempts, LastLogin) " +
                "VALUES (@login, @password, @name, @role, @blocked, 0, @last)", c))
            {
                Fill(cmd, u);
                cmd.Parameters.AddWithValue("@last", DateTime.Now);
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(User u)
        {
            using (SqlConnection c = Open())
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE Users SET Login=@login, Password=@password, FullName=@name, RoleId=@role, " +
                "IsBlocked=@blocked WHERE UserId=@id", c))
            {
                Fill(cmd, u);
                cmd.Parameters.AddWithValue("@id", u.UserId);
                cmd.ExecuteNonQuery();
            }
        }

        static void Fill(SqlCommand cmd, User u)
        {
            cmd.Parameters.AddWithValue("@login", u.Login);
            cmd.Parameters.AddWithValue("@password", u.Password);
            cmd.Parameters.AddWithValue("@name", u.FullName);
            cmd.Parameters.AddWithValue("@role", u.RoleId);
            cmd.Parameters.AddWithValue("@blocked", u.IsBlocked);
        }

        // снятие блокировки: счётчик = 0, дата последнего входа = сейчас
        public void Unblock(int userId)
        {
            Exec("UPDATE Users SET IsBlocked = 0, FailedAttempts = 0, LastLogin = @now WHERE UserId = @id",
                userId, DateTime.Now);
        }

        public void RegisterFail(int userId, bool block)
        {
            Exec("UPDATE Users SET FailedAttempts = FailedAttempts + 1, " +
                 "IsBlocked = CASE WHEN @block = 1 THEN 1 ELSE IsBlocked END WHERE UserId = @id",
                userId, null, block);
        }

        public void Block(int userId)
        {
            Exec("UPDATE Users SET IsBlocked = 1 WHERE UserId = @id", userId);
        }

        public void RegisterSuccess(int userId, DateTime now)
        {
            Exec("UPDATE Users SET FailedAttempts = 0, LastLogin = @now WHERE UserId = @id", userId, now);
        }

        static void Exec(string sql, int id, DateTime? now = null, bool? block = null)
        {
            using (SqlConnection c = Open())
            using (SqlCommand cmd = new SqlCommand(sql, c))
            {
                cmd.Parameters.AddWithValue("@id", id);
                if (now.HasValue) cmd.Parameters.AddWithValue("@now", now.Value);
                if (block.HasValue) cmd.Parameters.AddWithValue("@block", block.Value ? 1 : 0);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
