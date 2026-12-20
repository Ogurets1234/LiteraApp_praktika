namespace LiteraApp
{
    partial class LoginFrm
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
            this.TitleLbl = new System.Windows.Forms.Label();
            this.LoginLbl = new System.Windows.Forms.Label();
            this.LoginTxt = new System.Windows.Forms.TextBox();
            this.PassLbl = new System.Windows.Forms.Label();
            this.PasswordTxt = new System.Windows.Forms.TextBox();
            this.CaptchaLbl = new System.Windows.Forms.Label();
            this.EnterBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.LogoPic.Name = "LogoPic";
            this.LogoPic.Location = new System.Drawing.Point(20, 12);
            this.LogoPic.Size = new System.Drawing.Size(150, 70);
            this.LogoPic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Controls.Add(this.LogoPic);
            this.TitleLbl.Name = "TitleLbl";
            this.TitleLbl.Location = new System.Drawing.Point(180, 30);
            this.TitleLbl.Size = new System.Drawing.Size(270, 30);
            this.TitleLbl.Text = "Вход в систему";
            this.TitleLbl.Font = new System.Drawing.Font("Tahoma", 16F, System.Drawing.FontStyle.Bold);
            this.TitleLbl.AutoSize = true;
            this.Controls.Add(this.TitleLbl);
            this.LoginLbl.Name = "LoginLbl";
            this.LoginLbl.Location = new System.Drawing.Point(20, 100);
            this.LoginLbl.Size = new System.Drawing.Size(80, 23);
            this.LoginLbl.Text = "Логин";
            this.Controls.Add(this.LoginLbl);
            this.LoginTxt.Name = "LoginTxt";
            this.LoginTxt.Location = new System.Drawing.Point(110, 97);
            this.LoginTxt.Size = new System.Drawing.Size(330, 24);
            this.LoginTxt.MaxLength = 50;
            this.Controls.Add(this.LoginTxt);
            this.PassLbl.Name = "PassLbl";
            this.PassLbl.Location = new System.Drawing.Point(20, 138);
            this.PassLbl.Size = new System.Drawing.Size(80, 23);
            this.PassLbl.Text = "Пароль";
            this.Controls.Add(this.PassLbl);
            this.PasswordTxt.Name = "PasswordTxt";
            this.PasswordTxt.Location = new System.Drawing.Point(110, 135);
            this.PasswordTxt.Size = new System.Drawing.Size(330, 24);
            this.PasswordTxt.UseSystemPasswordChar = true;
            this.PasswordTxt.MaxLength = 50;
            this.Controls.Add(this.PasswordTxt);
            this.CaptchaLbl.Name = "CaptchaLbl";
            this.CaptchaLbl.Location = new System.Drawing.Point(20, 175);
            this.CaptchaLbl.Size = new System.Drawing.Size(430, 40);
            this.CaptchaLbl.Text = "Соберите изображение: щелчок по двум фрагментам меняет их местами";
            this.Controls.Add(this.CaptchaLbl);
            this.EnterBtn.Name = "EnterBtn";
            this.EnterBtn.Location = new System.Drawing.Point(110, 450);
            this.EnterBtn.Size = new System.Drawing.Size(200, 34);
            this.EnterBtn.Text = "Войти";
            this.EnterBtn.Click += new System.EventHandler(this.EnterBtn_Click);
            this.Controls.Add(this.EnterBtn);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(470, 520);
            this.Font = new System.Drawing.Font("Tahoma", 10F);
            this.Name = "LoginFrm";
            this.Text = "Литера – Авторизация";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.LoginFrm_Load);
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.PictureBox LogoPic;
        private System.Windows.Forms.Label TitleLbl;
        private System.Windows.Forms.Label LoginLbl;
        private System.Windows.Forms.TextBox LoginTxt;
        private System.Windows.Forms.Label PassLbl;
        private System.Windows.Forms.TextBox PasswordTxt;
        private System.Windows.Forms.Label CaptchaLbl;
        private System.Windows.Forms.Button EnterBtn;
    }
}
