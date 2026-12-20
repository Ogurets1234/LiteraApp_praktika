using System;
using System.Windows.Forms;

namespace LiteraApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            while (true)
            {
                LoginFrm login = new LoginFrm();
                if (login.ShowDialog() != DialogResult.OK) break;   // закрыли окно авторизации - выход
                Form work = login.CurrentUser.IsAdmin
                    ? (Form)new AdminFrm(login.CurrentUser)
                    : new UserFrm(login.CurrentUser);
                work.ShowDialog();                                   // после выхода снова окно авторизации
            }
        }
    }
}
