namespace EmlakSistemi
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelSol = new Panel();
            lblLogo = new Label();
            lblSlogan = new Label();
            lblAlt = new Label();
            panelSag = new Panel();
            lblSalam = new Label();
            lblAlt2 = new Label();
            lblIstifadeci = new Label();
            txtIstifadeci = new TextBox();
            lblSifre = new Label();
            txtSifre = new TextBox();
            chkGoster = new CheckBox();
            btnGiris = new Button();
            btnLegv = new Button();
            lblXeta = new Label();
            lblIpucu = new Label();
            panelSol.SuspendLayout();
            panelSag.SuspendLayout();
            SuspendLayout();

            // panelSol
            panelSol.BackColor = Color.FromArgb(27, 38, 59);
            panelSol.Controls.Add(lblAlt);
            panelSol.Controls.Add(lblSlogan);
            panelSol.Controls.Add(lblLogo);
            panelSol.Dock = DockStyle.Left;
            panelSol.Size = new Size(340, 460);

            // lblLogo
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Segoe UI", 34F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(30, 130);
            lblLogo.Text = "EMLAK";

            // lblSlogan
            lblSlogan.AutoSize = true;
            lblSlogan.Font = new Font("Segoe UI", 16F);
            lblSlogan.ForeColor = Color.FromArgb(0, 180, 160);
            lblSlogan.Location = new Point(36, 205);
            lblSlogan.Text = "Ev alqı-satqı sistemi";

            // lblAlt
            lblAlt.AutoSize = true;
            lblAlt.Font = new Font("Segoe UI", 10F);
            lblAlt.ForeColor = Color.Silver;
            lblAlt.Location = new Point(36, 400);
            lblAlt.Text = "Xəyalınızdakı evi tapın";

            // panelSag
            panelSag.BackColor = Color.White;
            panelSag.Controls.Add(lblIpucu);
            panelSag.Controls.Add(lblXeta);
            panelSag.Controls.Add(btnLegv);
            panelSag.Controls.Add(btnGiris);
            panelSag.Controls.Add(chkGoster);
            panelSag.Controls.Add(txtSifre);
            panelSag.Controls.Add(lblSifre);
            panelSag.Controls.Add(txtIstifadeci);
            panelSag.Controls.Add(lblIstifadeci);
            panelSag.Controls.Add(lblAlt2);
            panelSag.Controls.Add(lblSalam);
            panelSag.Dock = DockStyle.Fill;

            // lblSalam
            lblSalam.AutoSize = true;
            lblSalam.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblSalam.ForeColor = Color.FromArgb(27, 38, 59);
            lblSalam.Location = new Point(50, 50);
            lblSalam.Text = "Xoş gəlmisiniz";

            // lblAlt2
            lblAlt2.AutoSize = true;
            lblAlt2.Font = new Font("Segoe UI", 10F);
            lblAlt2.ForeColor = Color.Gray;
            lblAlt2.Location = new Point(54, 100);
            lblAlt2.Text = "Davam etmək üçün hesabınıza daxil olun";

            // lblIstifadeci
            lblIstifadeci.AutoSize = true;
            lblIstifadeci.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblIstifadeci.Location = new Point(54, 150);
            lblIstifadeci.Text = "İstifadəçi adı";

            // txtIstifadeci
            txtIstifadeci.BorderStyle = BorderStyle.FixedSingle;
            txtIstifadeci.Font = new Font("Segoe UI", 13F);
            txtIstifadeci.Location = new Point(54, 175);
            txtIstifadeci.Size = new Size(300, 31);
            txtIstifadeci.TabIndex = 0;

            // lblSifre
            lblSifre.AutoSize = true;
            lblSifre.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSifre.Location = new Point(54, 220);
            lblSifre.Text = "Şifrə";

            // txtSifre
            txtSifre.BorderStyle = BorderStyle.FixedSingle;
            txtSifre.Font = new Font("Segoe UI", 13F);
            txtSifre.Location = new Point(54, 245);
            txtSifre.Size = new Size(300, 31);
            txtSifre.TabIndex = 1;
            txtSifre.UseSystemPasswordChar = true;

            // chkGoster
            chkGoster.AutoSize = true;
            chkGoster.Font = new Font("Segoe UI", 9F);
            chkGoster.Location = new Point(56, 285);
            chkGoster.Text = "Şifrəni göstər";
            chkGoster.TabIndex = 2;
            chkGoster.CheckedChanged += chkGoster_CheckedChanged;

            // btnGiris
            btnGiris.BackColor = Color.FromArgb(0, 150, 136);
            btnGiris.FlatStyle = FlatStyle.Flat;
            btnGiris.FlatAppearance.BorderSize = 0;
            btnGiris.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnGiris.ForeColor = Color.White;
            btnGiris.Location = new Point(54, 325);
            btnGiris.Size = new Size(300, 44);
            btnGiris.TabIndex = 3;
            btnGiris.Text = "Daxil ol";
            btnGiris.UseVisualStyleBackColor = false;
            btnGiris.Cursor = Cursors.Hand;
            btnGiris.Click += btnGiris_Click;

            // btnLegv
            btnLegv.FlatStyle = FlatStyle.Flat;
            btnLegv.Font = new Font("Segoe UI", 10F);
            btnLegv.Location = new Point(54, 378);
            btnLegv.Size = new Size(300, 34);
            btnLegv.TabIndex = 4;
            btnLegv.Text = "Ləğv et";
            btnLegv.Cursor = Cursors.Hand;
            btnLegv.Click += btnLegv_Click;

            // lblXeta
            lblXeta.AutoSize = true;
            lblXeta.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblXeta.ForeColor = Color.Firebrick;
            lblXeta.Location = new Point(54, 305);
            lblXeta.Text = "";

            // lblIpucu
            lblIpucu.AutoSize = true;
            lblIpucu.Font = new Font("Segoe UI", 8.5F);
            lblIpucu.ForeColor = Color.Gray;
            lblIpucu.Location = new Point(54, 425);
            lblIpucu.Text = "Test üçün: admin / 1234";

            // LoginForm
            AcceptButton = btnGiris;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 460);
            Controls.Add(panelSag);
            Controls.Add(panelSol);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Emlak Sistemi - Giriş";
            panelSol.ResumeLayout(false);
            panelSol.PerformLayout();
            panelSag.ResumeLayout(false);
            panelSag.PerformLayout();
            ResumeLayout(false);
        }

        private Panel panelSol;
        private Label lblLogo;
        private Label lblSlogan;
        private Label lblAlt;
        private Panel panelSag;
        private Label lblSalam;
        private Label lblAlt2;
        private Label lblIstifadeci;
        private TextBox txtIstifadeci;
        private Label lblSifre;
        private TextBox txtSifre;
        private CheckBox chkGoster;
        private Button btnGiris;
        private Button btnLegv;
        private Label lblXeta;
        private Label lblIpucu;
    }
}
