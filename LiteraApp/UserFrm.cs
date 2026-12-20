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
    public partial class UserFrm : Form
    {
        readonly User user;

        public UserFrm(User u) { user = u; InitializeComponent(); }

        private void UserFrm_Load(object sender, EventArgs e)
        {
            LogoPic.Image = Properties.Resources.logo;
            HelloLbl.Text = "Добро пожаловать, " + user.FullName + "!\nРоль: " + user.RoleName;
        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            Close();   // возврат к окну авторизации
        }
    }
}
