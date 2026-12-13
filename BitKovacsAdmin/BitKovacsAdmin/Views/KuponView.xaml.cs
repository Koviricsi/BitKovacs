using System.Windows;
using System.Windows.Controls;
using BitKovacsAdmin.Models;

namespace BitKovacsAdmin.Views
{
    public partial class KuponView : UserControl
    {
        private Kupon? _kivalasztott;

        public KuponView()
        {
            InitializeComponent();
            cbTipus.ItemsSource = new List<string> { "fix", "szazalek" };
            cbTipus.SelectedItem = "fix";
        }

        public async Task BetoltesAsync()
        {
            try
            {
                var lista = await ApiClient.GetListAsync<Kupon>("api/Kupon");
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
            tbKod.Text = "";
            cbTipus.SelectedItem = "fix";
            tbKedvErtek.Text = "0";
            tbMinKosarertek.Text = "0";
        }

        private void DgAdatok_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgAdatok.SelectedItem is not Kupon elem)
                return;

            _kivalasztott = elem;
            tbKod.Text = elem.Kod ?? "";
            cbTipus.SelectedItem = elem.Tipus ?? "fix";
            tbKedvErtek.Text = elem.KedvErtek.ToString();
            tbMinKosarertek.Text = elem.MinKosarertek.ToString();
        }

        private bool TryBuildDto(out KuponDTO? dto)
        {
            dto = null;

            if (string.IsNullOrWhiteSpace(tbKod.Text))
            {
                MessageBox.Show("A kuponkód nem lehet üres!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            var tipus = cbTipus.SelectedItem?.ToString() ?? "fix";

            if (!int.TryParse(tbKedvErtek.Text.Trim(), out int kedvErtek) || kedvErtek <= 0)
            {
                MessageBox.Show("A kedvezmény értéke pozitív egész szám kell legyen!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (tipus == "szazalek" && kedvErtek > 100)
            {
                MessageBox.Show("Százalékos kuponnál a kedvezmény értéke legfeljebb 100 lehet!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!int.TryParse(tbMinKosarertek.Text.Trim(), out int minKosar) || minKosar < 0)
            {
                MessageBox.Show("A minimum kosárérték nem negatív egész szám kell legyen!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            dto = new KuponDTO
            {
                Kod = tbKod.Text.Trim(),
                Tipus = tipus,
                KedvErtek = kedvErtek,
                MinKosarertek = minKosar
            };
            return true;
        }

        private async void BtnFrissites_Click(object sender, RoutedEventArgs e)
        {
            await BetoltesAsync();
        }

        private async void BtnLetrehozas_Click(object sender, RoutedEventArgs e)
        {
            if (!TryBuildDto(out var dto) || dto == null)
                return;

            try
            {
                await ApiClient.PostAsync("api/Kupon", dto);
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

            if (!TryBuildDto(out var dto) || dto == null)
                return;

            try
            {
                await ApiClient.PutAsync($"api/Kupon/{_kivalasztott.Id}", dto);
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
                $"Biztosan törölni szeretnéd a(z) \"{_kivalasztott.Kod}\" kupont?",
                "Törlés megerősítése",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (valasz != MessageBoxResult.Yes)
                return;

            try
            {
                await ApiClient.DeleteAsync($"api/Kupon/{_kivalasztott.Id}");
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
