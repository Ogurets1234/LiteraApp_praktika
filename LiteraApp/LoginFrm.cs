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
    public partial class LoginFrm : Form
    {
        readonly Db db = new Db();
        CaptchaPanel captcha;
        public User CurrentUser { get; private set; }

        public LoginFrm() { InitializeComponent(); }

        private void LoginFrm_Load(object sender, EventArgs e)
        {
            LogoPic.Image = Properties.Resources.logo;
            // фрагменты капчи берутся из ресурсов проекта: 1 - левый верхний ... 4 - правый нижний
            captcha = new CaptchaPanel(new Image[] {
                Properties.Resources._1, Properties.Resources._2,
                Properties.Resources._3, Properties.Resources._4 });
            captcha.Location = new Point(110, 215);
            Controls.Add(captcha);
            AcceptButton = EnterBtn;
        }

        private void EnterBtn_Click(object sender, EventArgs e)
        {
            LoginResult result;
            try
            {
                AuthService auth = new AuthService(db);
                result = auth.TryLogin(LoginTxt.Text, PasswordTxt.Text, captcha.IsSolved(), DateTime.Now);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось подключиться к базе данных. Проверьте, что SQL Server запущен.\n\n" + ex.Message,
                    "Ошибка подключения", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(result.Message, result.Title, MessageBoxButtons.OK, result.Icon);
            if (result.ReshuffleCaptcha) captcha.Shuffle();
            if (result.Success)
            {
                CurrentUser = result.User;
                DialogResult = DialogResult.OK;
            }
        }
    }
}
