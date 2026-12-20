namespace LiteraApp
{
    partial class UserEditFrm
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
            this.LoginLbl = new System.Windows.Forms.Label();
            this.LoginTxt = new System.Windows.Forms.TextBox();
            this.PassLbl = new System.Windows.Forms.Label();
            this.PasswordTxt = new System.Windows.Forms.TextBox();
            this.ShowPassChk = new System.Windows.Forms.CheckBox();
            this.NameLbl = new System.Windows.Forms.Label();
            this.NameTxt = new System.Windows.Forms.TextBox();
            this.RoleLbl = new System.Windows.Forms.Label();
            this.RoleCmb = new System.Windows.Forms.ComboBox();
            this.BlockedChk = new System.Windows.Forms.CheckBox();
            this.SaveBtn = new System.Windows.Forms.Button();
            this.CancelBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.LoginLbl.Name = "LoginLbl";
            this.LoginLbl.Location = new System.Drawing.Point(20, 25);
            this.LoginLbl.Size = new System.Drawing.Size(90, 23);
            this.LoginLbl.Text = "Логин";
            this.Controls.Add(this.LoginLbl);
            this.LoginTxt.Name = "LoginTxt";
            this.LoginTxt.Location = new System.Drawing.Point(130, 22);
            this.LoginTxt.Size = new System.Drawing.Size(280, 24);
            this.LoginTxt.MaxLength = 50;
            this.Controls.Add(this.LoginTxt);
            this.PassLbl.Name = "PassLbl";
            this.PassLbl.Location = new System.Drawing.Point(20, 65);
            this.PassLbl.Size = new System.Drawing.Size(90, 23);
            this.PassLbl.Text = "Пароль";
            this.Controls.Add(this.PassLbl);
            this.PasswordTxt.Name = "PasswordTxt";
            this.PasswordTxt.Location = new System.Drawing.Point(130, 62);
            this.PasswordTxt.Size = new System.Drawing.Size(280, 24);
            this.PasswordTxt.MaxLength = 50;
            this.PasswordTxt.UseSystemPasswordChar = true;
            this.Controls.Add(this.PasswordTxt);
            this.ShowPassChk.Name = "ShowPassChk";
            this.ShowPassChk.Location = new System.Drawing.Point(130, 92);
            this.ShowPassChk.Size = new System.Drawing.Size(200, 24);
            this.ShowPassChk.Text = "Показать пароль";
            this.ShowPassChk.CheckedChanged += new System.EventHandler(this.ShowPassChk_CheckedChanged);
            this.Controls.Add(this.ShowPassChk);
            this.NameLbl.Name = "NameLbl";
            this.NameLbl.Location = new System.Drawing.Point(20, 130);
            this.NameLbl.Size = new System.Drawing.Size(90, 23);
            this.NameLbl.Text = "ФИО";
            this.Controls.Add(this.NameLbl);
            this.NameTxt.Name = "NameTxt";
            this.NameTxt.Location = new System.Drawing.Point(130, 127);
            this.NameTxt.Size = new System.Drawing.Size(280, 24);
            this.NameTxt.MaxLength = 150;
            this.Controls.Add(this.NameTxt);
            this.RoleLbl.Name = "RoleLbl";
            this.RoleLbl.Location = new System.Drawing.Point(20, 170);
            this.RoleLbl.Size = new System.Drawing.Size(90, 23);
            this.RoleLbl.Text = "Роль";
            this.Controls.Add(this.RoleLbl);
            this.RoleCmb.Name = "RoleCmb";
            this.RoleCmb.Location = new System.Drawing.Point(130, 167);
            this.RoleCmb.Size = new System.Drawing.Size(280, 24);
            this.RoleCmb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Controls.Add(this.RoleCmb);
            this.BlockedChk.Name = "BlockedChk";
            this.BlockedChk.Location = new System.Drawing.Point(130, 210);
            this.BlockedChk.Size = new System.Drawing.Size(250, 24);
            this.BlockedChk.Text = "Пользователь заблокирован";
            this.Controls.Add(this.BlockedChk);
            this.SaveBtn.Name = "SaveBtn";
            this.SaveBtn.Location = new System.Drawing.Point(130, 290);
            this.SaveBtn.Size = new System.Drawing.Size(130, 30);
            this.SaveBtn.Text = "Сохранить";
            this.SaveBtn.Click += new System.EventHandler(this.SaveBtn_Click);
            this.Controls.Add(this.SaveBtn);
            this.CancelBtn.Name = "CancelBtn";
            this.CancelBtn.Location = new System.Drawing.Point(280, 290);
            this.CancelBtn.Size = new System.Drawing.Size(130, 30);
            this.CancelBtn.Text = "Отмена";
            this.CancelBtn.Click += new System.EventHandler(this.CancelBtn_Click);
            this.Controls.Add(this.CancelBtn);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(440, 390);
            this.Font = new System.Drawing.Font("Tahoma", 10F);
            this.Name = "UserEditFrm";
            this.Text = "Литера – Карточка пользователя";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.UserEditFrm_Load);
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Label LoginLbl;
        private System.Windows.Forms.TextBox LoginTxt;
        private System.Windows.Forms.Label PassLbl;
        private System.Windows.Forms.TextBox PasswordTxt;
        private System.Windows.Forms.CheckBox ShowPassChk;
        private System.Windows.Forms.Label NameLbl;
        private System.Windows.Forms.TextBox NameTxt;
        private System.Windows.Forms.Label RoleLbl;
        private System.Windows.Forms.ComboBox RoleCmb;
        private System.Windows.Forms.CheckBox BlockedChk;
        private System.Windows.Forms.Button SaveBtn;
        private System.Windows.Forms.Button CancelBtn;
    }
}
