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
    public partial class UserEditFrm : Form
    {
        readonly Db db = new Db();
        readonly int userId;          // 0 - добавление нового пользователя

        public UserEditFrm(int id) { userId = id; InitializeComponent(); }

        private void UserEditFrm_Load(object sender, EventArgs e)
        {
            try
            {
                RoleCmb.DisplayMember = "RoleName";
                RoleCmb.ValueMember = "RoleId";
                RoleCmb.DataSource = db.GetRoles();
                if (userId == 0)
                {
                    Text = "Литера – Новый пользователь";
                    RoleCmb.SelectedIndex = -1;
                    return;
                }
                Text = "Литера – Изменение пользователя";
                User u = db.GetById(userId);
                LoginTxt.Text = u.Login;
                PasswordTxt.Text = u.Password;
                NameTxt.Text = u.FullName;
                RoleCmb.SelectedValue = u.RoleId;
                BlockedChk.Checked = u.IsBlocked;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка работы с базой данных:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
            }
        }

        private void ShowPassChk_CheckedChanged(object sender, EventArgs e)
        {
            PasswordTxt.UseSystemPasswordChar = !ShowPassChk.Checked;
        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            // все поля, кроме признака блокировки, обязательны
            if (LoginTxt.Text.Trim() == "" || PasswordTxt.Text == "" ||
                NameTxt.Text.Trim() == "" || RoleCmb.SelectedValue == null)
            {
                MessageBox.Show("Заполните все обязательные поля", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                // логин уникален; при изменении сравниваем с другими пользователями
                if (db.LoginExists(LoginTxt.Text.Trim(), userId))
                {
                    MessageBox.Show("Пользователь с таким логином уже существует", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                User u = new User
                {
                    UserId = userId,
                    Login = LoginTxt.Text.Trim(),
                    Password = PasswordTxt.Text,
                    FullName = NameTxt.Text.Trim(),
                    RoleId = (int)RoleCmb.SelectedValue,
                    IsBlocked = BlockedChk.Checked
                };
                if (userId == 0) db.Insert(u); else db.Update(u);
                MessageBox.Show("Данные пользователя сохранены", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                // страховка: нарушение ограничения UNIQUE на уровне базы данных
                MessageBox.Show("Пользователь с таким логином уже существует", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка работы с базой данных:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CancelBtn_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
