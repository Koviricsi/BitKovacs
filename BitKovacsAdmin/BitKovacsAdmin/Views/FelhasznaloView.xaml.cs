using System.Windows;
using System.Windows.Controls;
using BitKovacsAdmin.Models;

namespace BitKovacsAdmin.Views
{
    public partial class FelhasznaloView : UserControl
    {
        private Felhasznalo? _kivalasztott;

        public FelhasznaloView()
        {
            InitializeComponent();
            cbSzerepkor.ItemsSource = new List<string> { "User", "Admin" };
            cbSzerepkor.SelectedItem = "User";
        }

        public async Task BetoltesAsync()
        {
            try
            {
                var lista = await ApiClient.GetListAsync<Felhasznalo>("api/Felhasznalo");
                dgAdatok.ItemsSource = lista;
                MezokTorlese();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void MezokTorlese()
        {
            _kivalasztott = null;
            dgAdatok.SelectedItem = null;
            tbVezeteknev.Text = "";
            tbKeresztnev.Text = "";
            tbEmail.Text = "";
            cbSzerepkor.SelectedItem = "User";
            pbJelszo.Password = "";
            tbTelefonszam.Text = "";
        }

        private void DgAdatok_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgAdatok.SelectedItem is not Felhasznalo elem)
                return;

            _kivalasztott = elem;
            tbVezeteknev.Text = elem.Vezeteknev ?? "";
            tbKeresztnev.Text = elem.Keresztnev ?? "";
            tbEmail.Text = elem.Email ?? "";
            cbSzerepkor.SelectedItem = elem.Szerepkor ?? "User";
            pbJelszo.Password = "";
            tbTelefonszam.Text = elem.Telefonszam ?? "";
        }

        private async void BtnFrissites_Click(object sender, RoutedEventArgs e)
        {
            await BetoltesAsync();
        }

        private async void BtnLetrehozas_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbVezeteknev.Text) ||
                string.IsNullOrWhiteSpace(tbKeresztnev.Text) ||
                string.IsNullOrWhiteSpace(tbEmail.Text) ||
                string.IsNullOrEmpty(pbJelszo.Password) ||
                string.IsNullOrWhiteSpace(tbTelefonszam.Text))
            {
                MessageBox.Show("Minden mező kitöltése kötelező új felhasználó létrehozásához!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var dto = new FelhasznaloDTO
                {
                    Vezeteknev = tbVezeteknev.Text.Trim(),
                    Keresztnev = tbKeresztnev.Text.Trim(),
                    Email = tbEmail.Text.Trim(),
                    Szerepkor = cbSzerepkor.SelectedItem?.ToString() ?? "User",
                    Jelszo = pbJelszo.Password,
                    Telefonszam = tbTelefonszam.Text.Trim()
                };

                await ApiClient.PostAsync("api/Felhasznalo", dto);
                await BetoltesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void BtnModositas_Click(object sender, RoutedEventArgs e)
        {
            if (_kivalasztott == null)
            {
                MessageBox.Show("Előbb válassz ki egy sort a táblázatból!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(tbVezeteknev.Text) ||
                string.IsNullOrWhiteSpace(tbKeresztnev.Text) ||
                string.IsNullOrWhiteSpace(tbEmail.Text) ||
                string.IsNullOrWhiteSpace(tbTelefonszam.Text))
            {
                MessageBox.Show("A vezetéknév, keresztnév, email és telefonszám nem lehet üres!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var dto = new FelhasznaloDTO
                {
                    Vezeteknev = tbVezeteknev.Text.Trim(),
                    Keresztnev = tbKeresztnev.Text.Trim(),
                    Email = tbEmail.Text.Trim(),
                    Szerepkor = cbSzerepkor.SelectedItem?.ToString() ?? "User",
                    Jelszo = string.IsNullOrEmpty(pbJelszo.Password) ? null : pbJelszo.Password,
                    Telefonszam = tbTelefonszam.Text.Trim()
                };

                await ApiClient.PatchAsync($"api/Felhasznalo/{_kivalasztott.Id}", dto);
                await BetoltesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void BtnTorles_Click(object sender, RoutedEventArgs e)
        {
            if (_kivalasztott == null)
            {
                MessageBox.Show("Előbb válassz ki egy sort a táblázatból!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var valasz = MessageBox.Show(
                $"Biztosan törölni szeretnéd a(z) \"{_kivalasztott.Email}\" felhasználót?",
                "Törlés megerősítése",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (valasz != MessageBoxResult.Yes)
                return;

            try
            {
                await ApiClient.DeleteAsync($"api/Felhasznalo/{_kivalasztott.Id}");
                await BetoltesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnMezokTorlese_Click(object sender, RoutedEventArgs e)
        {
            MezokTorlese();
        }
    }
}
