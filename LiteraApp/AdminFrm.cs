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
    public partial class AdminFrm : Form
    {
        readonly Db db = new Db();
        readonly User admin;

        public AdminFrm(User u) { admin = u; InitializeComponent(); }

        private void AdminFrm_Load(object sender, EventArgs e)
        {
            LogoPic.Image = Properties.Resources.logo;
            HeadLbl.Text = "Пользователи системы (вы: " + admin.FullName + ")";
            usersDataGridView.Columns[4].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
            usersDataGridView.CellFormatting += UsersGrid_CellFormatting;
            LoadUsers();
        }

        // заблокированные пользователи подсвечиваются
        private void UsersGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            UserRow row = usersDataGridView.Rows[e.RowIndex].DataBoundItem as UserRow;
            if (row != null && row.Blocked == "Да") e.CellStyle.BackColor = Color.MistyRose;
        }

        // обновление списка; выбранная строка сохраняется
        void LoadUsers()
        {
            try
            {
                int selectedId = CurrentId();
                usersDataGridView.DataSource = db.GetUserRows();
                foreach (DataGridViewRow row in usersDataGridView.Rows)
                    if (((UserRow)row.DataBoundItem).UserId == selectedId)
                    {
                        row.Selected = true;
                        usersDataGridView.CurrentCell = row.Cells[0];
                    }
            }
            catch (Exception ex) { ShowDbError(ex); }
        }

        int CurrentId()
        {
            UserRow row = usersDataGridView.CurrentRow == null ? null : usersDataGridView.CurrentRow.DataBoundItem as UserRow;
            return row == null ? 0 : row.UserId;
        }

        static void ShowDbError(Exception ex)
        {
            MessageBox.Show("Ошибка работы с базой данных:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            UserEditFrm form = new UserEditFrm(0);
            if (form.ShowDialog() == DialogResult.OK) LoadUsers();
        }

        private void EditBtn_Click(object sender, EventArgs e)
        {
            int id = CurrentId();
            if (id == 0)
            {
                MessageBox.Show("Выберите пользователя в списке", "Изменение", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            UserEditFrm form = new UserEditFrm(id);
            if (form.ShowDialog() == DialogResult.OK) LoadUsers();
        }

        private void UnblockBtn_Click(object sender, EventArgs e)
        {
            int id = CurrentId();
            if (id == 0)
            {
                MessageBox.Show("Выберите пользователя в списке", "Снятие блокировки", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                db.Unblock(id);
                MessageBox.Show("Блокировка снята", "Снятие блокировки", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { ShowDbError(ex); }
            LoadUsers();
        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            Close();   // возврат к окну авторизации
        }
    }
}
