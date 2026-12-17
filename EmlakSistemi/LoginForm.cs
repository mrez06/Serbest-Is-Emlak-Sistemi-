namespace EmlakSistemi
{
    public partial class LoginForm : Form
    {
        // Giriş edən istifadəçinin adı (Program.cs oxuyur)
        public string Istifadeci = "";

        // İstifadəçi adları və şifrələr
        string[] adlar = { "admin", "emlakci" };
        string[] sifreler = { "1234", "1111" };

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string ad = txtIstifadeci.Text.Trim();
            string sifre = txtSifre.Text;

            // Hər istifadəçini yoxlayırıq
            for (int i = 0; i < adlar.Length; i++)
            {
                if (ad == adlar[i] && sifre == sifreler[i])
                {
                    Istifadeci = ad;
                    DialogResult = DialogResult.OK;
                    Close();
                    return;
                }
            }

            lblXeta.Text = "İstifadəçi adı və ya şifrə yanlışdır!";
            txtSifre.Clear();
            txtSifre.Focus();
        }

        private void chkGoster_CheckedChanged(object sender, EventArgs e)
        {
            // Şifrəni göstər / gizlət
            txtSifre.UseSystemPasswordChar = !chkGoster.Checked;
        }

        private void btnLegv_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
