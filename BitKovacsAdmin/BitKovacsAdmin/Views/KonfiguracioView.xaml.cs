using System.Windows;
using System.Windows.Controls;
using BitKovacsAdmin.Models;

namespace BitKovacsAdmin.Views
{
    public partial class KonfiguracioView : UserControl
    {
        private Konfiguracio? _kivalasztott;

        public KonfiguracioView()
        {
            InitializeComponent();
        }

        public async Task BetoltesAsync()
        {
            try
            {
                var felhasznalok = await ApiClient.GetListAsync<Felhasznalo>("api/Felhasznalo");
                cbFelhasznalo.ItemsSource = felhasznalok.OrderBy(f => f.Vezeteknev).ThenBy(f => f.Keresztnev).ToList();

                var felhMap = felhasznalok.ToDictionary(f => f.Id, f => f.MegjelenesNev);

                var lista = await ApiClient.GetListAsync<Konfiguracio>("api/Konfiguracio");
                foreach (var k in lista)
                {
                    k.FelhasznaloNev = felhMap.TryGetValue(k.FelhasznaloId, out var nev) ? nev : $"#{k.FelhasznaloId}";
                }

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
            if (cbFelhasznalo.Items.Count > 0)
                cbFelhasznalo.SelectedIndex = 0;
            tbNev.Text = "";
            tbLeiras.Text = "";
            dpLetrehozasDatum.SelectedDate = DateTime.Today;
        }

        private void DgAdatok_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgAdatok.SelectedItem is not Konfiguracio elem)
                return;

            _kivalasztott = elem;
            cbFelhasznalo.SelectedValue = elem.FelhasznaloId;
            tbNev.Text = elem.Nev ?? "";
            tbLeiras.Text = elem.Leiras ?? "";
            dpLetrehozasDatum.SelectedDate = elem.LetrehozasDatum;
        }

        private bool TryBuildDto(out KonfiguracioDTO? dto)
        {
            dto = null;

            if (cbFelhasznalo.SelectedValue is not int felhId || felhId <= 0)
            {
                MessageBox.Show("Válassz ki egy felhasználót!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(tbNev.Text))
            {
                MessageBox.Show("A konfiguráció neve nem lehet üres!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            dto = new KonfiguracioDTO
            {
                FelhasznaloId = felhId,
                Nev = tbNev.Text.Trim(),
                Leiras = tbLeiras.Text.Trim(),
                LetrehozasDatum = dpLetrehozasDatum.SelectedDate ?? DateTime.Now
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
                await ApiClient.PostAsync("api/Konfiguracio", dto);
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
                await ApiClient.PutAsync($"api/Konfiguracio/{_kivalasztott.Id}", dto);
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
                $"Biztosan törölni szeretnéd a(z) \"{_kivalasztott.Nev}\" konfigurációt?",
                "Törlés megerősítése",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (valasz != MessageBoxResult.Yes)
                return;

            try
            {
                await ApiClient.DeleteAsync($"api/Konfiguracio/{_kivalasztott.Id}");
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
