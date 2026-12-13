using System.Windows;
using System.Windows.Controls;

namespace BitKovacsAdmin
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            tbBejelentkezve.Text = $"Bejelentkezve: {ApiClient.BejelentkezettEmail ?? "-"}";
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            await AktualisFulBetolteseAsync();
        }

        private async void MainTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!ReferenceEquals(e.OriginalSource, MainTabControl))
                return;

            if (!IsLoaded)
                return;

            await AktualisFulBetolteseAsync();
        }

        private async Task AktualisFulBetolteseAsync()
        {
            if (MainTabControl.SelectedItem is not TabItem tab)
                return;

            switch (tab.Content)
            {
                case Views.FelhasznaloView v:
                    await v.BetoltesAsync();
                    break;
                case Views.KategoriaView v:
                    await v.BetoltesAsync();
                    break;
                case Views.AlkatreszView v:
                    await v.BetoltesAsync();
                    break;
                case Views.CimView v:
                    await v.BetoltesAsync();
                    break;
                case Views.KuponView v:
                    await v.BetoltesAsync();
                    break;
                case Views.KonfiguracioView v:
                    await v.BetoltesAsync();
                    break;
                case Views.KonfAlkTartalmazView v:
                    await v.BetoltesAsync();
                    break;
                case Views.FelhAlkVelemenyezView v:
                    await v.BetoltesAsync();
                    break;
                case Views.RendelesView v:
                    await v.BetoltesAsync();
                    break;
                case Views.RendAlkMegrendelView v:
                    await v.BetoltesAsync();
                    break;
            }
        }

        private async void BtnKijelentkezes_Click(object sender, RoutedEventArgs e)
        {
            await ApiClient.LogoutAsync();
            var loginWindow = new LoginWindow();
            Application.Current.MainWindow = loginWindow;
            loginWindow.Show();
            Close();
        }
    }
}
