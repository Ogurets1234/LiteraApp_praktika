using System;

namespace LiteraApp
{
    // Учётная запись пользователя (строка таблицы Users)
    public class User
    {
        public int UserId { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public bool IsBlocked { get; set; }
        public int FailedAttempts { get; set; }
        public DateTime LastLogin { get; set; }

        public bool IsAdmin { get { return RoleName == "Администратор"; } }
    }

    // Строка для таблицы администратора (пароль намеренно отсутствует)
    public class UserRow
    {
        public int UserId { get; set; }
        public string Login { get; set; }
        public string FullName { get; set; }
        public string RoleName { get; set; }
        public string Blocked { get; set; }
        public DateTime LastLogin { get; set; }
    }

    public class Role
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
    }
}
