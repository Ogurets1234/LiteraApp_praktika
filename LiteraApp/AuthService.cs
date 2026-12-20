using System;
using System.Windows.Forms;

namespace LiteraApp
{
    // Результат проверки входа
    public class LoginResult
    {
        public bool Success { get; set; }
        public bool ReshuffleCaptcha { get; set; }   // после неудачной попытки капча перемешивается
        public string Title { get; set; }
        public string Message { get; set; }
        public MessageBoxIcon Icon { get; set; }
        public User User { get; set; }
    }

    // Правила авторизации. Проверки выполняются строго в заданном порядке.
    public class AuthService
    {
        public const string BlockedText = "Вы заблокированы. Обратитесь к администратору";
        readonly IUserStore store;

        public AuthService(IUserStore store) { this.store = store; }

        static LoginResult Fail(string title, string text, MessageBoxIcon icon, bool reshuffle = false)
        {
            return new LoginResult { Title = title, Message = text, Icon = icon, ReshuffleCaptcha = reshuffle };
        }

        public LoginResult TryLogin(string login, string password, bool captchaSolved, DateTime now)
        {
            //пустые поля: попытка не считается неудачной
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrEmpty(password))
                return Fail("Авторизация", "Поля «Логин» и «Пароль» обязательны для заполнения(пж)", MessageBoxIcon.Warning);

            login = login.Trim();
            User user = store.GetByLogin(login);

            //заблокированный пользователь не входит даже если пароль и капча верны
            if (user != null && user.IsBlocked)
                return Fail("Доступ запрещён", BlockedText, MessageBoxIcon.Error);

            //капча не собрана
            if (!captchaSolved)
                return FailedAttempt(user, "Капча", "Изображение собрано неверно. Попробуйте ещё раз");

            //логин или пароль не совпадают с базой (регистр учитывается)
            if (user == null || user.Password != password)
                return FailedAttempt(user, "Ошибка входа",
                    "Вы ввели неверный логин или пароль. Пожалуйста, проверьте ещё раз введённые данные");

            //пользователь с ролью «Пользователь» не заглядывал к нам более месяца
            if (!user.IsAdmin && user.LastLogin < now.AddMonths(-1))
            {
                store.Block(user.UserId);
                return Fail("Доступ запрещён", BlockedText, MessageBoxIcon.Error, true);
            }

            //все проверки пройдены
            store.RegisterSuccess(user.UserId, now);
            user.FailedAttempts = 0;
            user.LastLogin = now;
            return new LoginResult
            {
                Success = true, Title = "Авторизация", Message = "Вы успешно авторизовались",
                Icon = MessageBoxIcon.Information, User = user
            };
        }

        //неудачная попытка, третья подряд с существующим логином блокирует пользователя
        LoginResult FailedAttempt(User user, string title, string text)
        {
            if (user != null)
            {
                bool block = user.FailedAttempts + 1 >= 3;
                store.RegisterFail(user.UserId, block);
                if (block) return Fail("Доступ запрещён", BlockedText, MessageBoxIcon.Error, true);
            }
            return Fail(title, text, MessageBoxIcon.Warning, true);
        }
    }
}
