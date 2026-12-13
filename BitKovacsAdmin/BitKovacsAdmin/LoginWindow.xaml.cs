using System.Windows;

namespace BitKovacsAdmin
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private async void BtnBejelentkezes_Click(object sender, RoutedEventArgs e)
        {
            tbHiba.Text = "";

            var apiUrl = tbApiUrl.Text.Trim();
            var email = tbEmail.Text.Trim();
            var jelszo = pbJelszo.Password;

            if (string.IsNullOrWhiteSpace(apiUrl))
            {
                tbHiba.Text = "Add meg az API URL-t!";
                return;
            }

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(jelszo))
            {
                tbHiba.Text = "Add meg az email címet és a jelszót!";
                return;
            }

            btnBejelentkezes.IsEnabled = false;
            try
            {
                ApiClient.BaseUrl = apiUrl;
                var (siker, hiba) = await ApiClient.LoginAsync(email, jelszo);
                if (!siker)
                {
                    tbHiba.Text = hiba ?? "Sikertelen bejelentkezés.";
                    return;
                }

                var mainWindow = new MainWindow();
                Application.Current.MainWindow = mainWindow;
                mainWindow.Show();
                Close();
            }
            catch (Exception ex)
            {
                tbHiba.Text = $"Nem sikerült csatlakozni az API-hoz: {ex.Message}";
            }
            finally
            {
                btnBejelentkezes.IsEnabled = true;
            }
        }
    }
}
