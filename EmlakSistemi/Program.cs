namespace EmlakSistemi
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Əvvəl giriş formu açılır
            LoginForm giris = new LoginForm();
            if (giris.ShowDialog() == DialogResult.OK)
            {
                // Giriş uğurludursa əsas form açılır
                Application.Run(new MainForm(giris.Istifadeci));
            }
        }
    }
}
