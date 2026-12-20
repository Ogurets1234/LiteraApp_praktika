namespace LiteraApp
{
    partial class UserFrm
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
            this.HelloLbl = new System.Windows.Forms.Label();
            this.ExitBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.LogoPic.Name = "LogoPic";
            this.LogoPic.Location = new System.Drawing.Point(20, 12);
            this.LogoPic.Size = new System.Drawing.Size(150, 70);
            this.LogoPic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Controls.Add(this.LogoPic);
            this.HelloLbl.Name = "HelloLbl";
            this.HelloLbl.Location = new System.Drawing.Point(20, 110);
            this.HelloLbl.Size = new System.Drawing.Size(430, 100);
            this.HelloLbl.Font = new System.Drawing.Font("Tahoma", 13F);
            this.Controls.Add(this.HelloLbl);
            this.ExitBtn.Name = "ExitBtn";
            this.ExitBtn.Location = new System.Drawing.Point(20, 230);
            this.ExitBtn.Size = new System.Drawing.Size(140, 34);
            this.ExitBtn.Text = "Выход";
            this.ExitBtn.Click += new System.EventHandler(this.ExitBtn_Click);
            this.Controls.Add(this.ExitBtn);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(470, 300);
            this.Font = new System.Drawing.Font("Tahoma", 10F);
            this.Name = "UserFrm";
            this.Text = "Литера – Рабочее место";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.UserFrm_Load);
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.PictureBox LogoPic;
        private System.Windows.Forms.Label HelloLbl;
        private System.Windows.Forms.Button ExitBtn;
    }
}
