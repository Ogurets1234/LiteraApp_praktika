namespace LiteraApp
{
    partial class AdminFrm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows
        private void InitializeComponent()
        {
            this.LogoPic = new System.Windows.Forms.PictureBox();
            this.HeadLbl = new System.Windows.Forms.Label();
            this.usersDataGridView = new System.Windows.Forms.DataGridView();
            this.usersDataGridViewCol0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.usersDataGridViewCol1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.usersDataGridViewCol2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.usersDataGridViewCol3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.usersDataGridViewCol4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AddBtn = new System.Windows.Forms.Button();
            this.EditBtn = new System.Windows.Forms.Button();
            this.UnblockBtn = new System.Windows.Forms.Button();
            this.ExitBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.LogoPic.Name = "LogoPic";
            this.LogoPic.Location = new System.Drawing.Point(15, 8);
            this.LogoPic.Size = new System.Drawing.Size(120, 55);
            this.LogoPic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Controls.Add(this.LogoPic);
            this.HeadLbl.Name = "HeadLbl";
            this.HeadLbl.Location = new System.Drawing.Point(150, 22);
            this.HeadLbl.Size = new System.Drawing.Size(600, 26);
            this.HeadLbl.Font = new System.Drawing.Font("Tahoma", 13F, System.Drawing.FontStyle.Bold);
            this.HeadLbl.AutoSize = true;
            this.Controls.Add(this.HeadLbl);
            this.usersDataGridView.Name = "usersDataGridView";
            this.usersDataGridView.Location = new System.Drawing.Point(15, 75);
            this.usersDataGridView.Size = new System.Drawing.Size(785, 360);
            this.usersDataGridView.AutoGenerateColumns = false;
            this.usersDataGridView.ReadOnly = true;
            this.usersDataGridView.AllowUserToAddRows = false;
            this.usersDataGridView.RowHeadersVisible = false;
            this.usersDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.usersDataGridViewCol0.Name = "usersDataGridViewCol0";
            this.usersDataGridViewCol0.DataPropertyName = "Login";
            this.usersDataGridViewCol0.HeaderText = "Логин";
            this.usersDataGridViewCol0.Width = 130;
            this.usersDataGridView.Columns.Add(this.usersDataGridViewCol0);
            this.usersDataGridViewCol1.Name = "usersDataGridViewCol1";
            this.usersDataGridViewCol1.DataPropertyName = "FullName";
            this.usersDataGridViewCol1.HeaderText = "ФИО";
            this.usersDataGridViewCol1.Width = 260;
            this.usersDataGridView.Columns.Add(this.usersDataGridViewCol1);
            this.usersDataGridViewCol2.Name = "usersDataGridViewCol2";
            this.usersDataGridViewCol2.DataPropertyName = "RoleName";
            this.usersDataGridViewCol2.HeaderText = "Роль";
            this.usersDataGridViewCol2.Width = 130;
            this.usersDataGridView.Columns.Add(this.usersDataGridViewCol2);
            this.usersDataGridViewCol3.Name = "usersDataGridViewCol3";
            this.usersDataGridViewCol3.DataPropertyName = "Blocked";
            this.usersDataGridViewCol3.HeaderText = "Заблокирован";
            this.usersDataGridViewCol3.Width = 110;
            this.usersDataGridView.Columns.Add(this.usersDataGridViewCol3);
            this.usersDataGridViewCol4.Name = "usersDataGridViewCol4";
            this.usersDataGridViewCol4.DataPropertyName = "LastLogin";
            this.usersDataGridViewCol4.HeaderText = "Последний вход";
            this.usersDataGridViewCol4.Width = 150;
            this.usersDataGridView.Columns.Add(this.usersDataGridViewCol4);
            this.Controls.Add(this.usersDataGridView);
            this.AddBtn.Name = "AddBtn";
            this.AddBtn.Location = new System.Drawing.Point(15, 450);
            this.AddBtn.Size = new System.Drawing.Size(120, 30);
            this.AddBtn.Text = "Добавить";
            this.AddBtn.Click += new System.EventHandler(this.AddBtn_Click);
            this.Controls.Add(this.AddBtn);
            this.EditBtn.Name = "EditBtn";
            this.EditBtn.Location = new System.Drawing.Point(145, 450);
            this.EditBtn.Size = new System.Drawing.Size(120, 30);
            this.EditBtn.Text = "Изменить";
            this.EditBtn.Click += new System.EventHandler(this.EditBtn_Click);
            this.Controls.Add(this.EditBtn);
            this.UnblockBtn.Name = "UnblockBtn";
            this.UnblockBtn.Location = new System.Drawing.Point(275, 450);
            this.UnblockBtn.Size = new System.Drawing.Size(170, 30);
            this.UnblockBtn.Text = "Снять блокировку";
            this.UnblockBtn.Click += new System.EventHandler(this.UnblockBtn_Click);
            this.Controls.Add(this.UnblockBtn);
            this.ExitBtn.Name = "ExitBtn";
            this.ExitBtn.Location = new System.Drawing.Point(690, 450);
            this.ExitBtn.Size = new System.Drawing.Size(110, 30);
            this.ExitBtn.Text = "Выход";
            this.ExitBtn.Click += new System.EventHandler(this.ExitBtn_Click);
            this.Controls.Add(this.ExitBtn);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(820, 520);
            this.Font = new System.Drawing.Font("Tahoma", 10F);
            this.Name = "AdminFrm";
            this.Text = "Литера – Администрирование пользователей";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.AdminFrm_Load);
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.PictureBox LogoPic;
        private System.Windows.Forms.Label HeadLbl;
        private System.Windows.Forms.DataGridView usersDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn usersDataGridViewCol0;
        private System.Windows.Forms.DataGridViewTextBoxColumn usersDataGridViewCol1;
        private System.Windows.Forms.DataGridViewTextBoxColumn usersDataGridViewCol2;
        private System.Windows.Forms.DataGridViewTextBoxColumn usersDataGridViewCol3;
        private System.Windows.Forms.DataGridViewTextBoxColumn usersDataGridViewCol4;
        private System.Windows.Forms.Button AddBtn;
        private System.Windows.Forms.Button EditBtn;
        private System.Windows.Forms.Button UnblockBtn;
        private System.Windows.Forms.Button ExitBtn;
    }
}
