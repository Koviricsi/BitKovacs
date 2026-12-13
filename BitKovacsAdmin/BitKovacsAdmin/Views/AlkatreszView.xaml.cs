using System.Globalization;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using BitKovacsAdmin.Models;

namespace BitKovacsAdmin.Views
{
    public partial class AlkatreszView : UserControl
    {
        private Alkatresz? _kivalasztott;

        public AlkatreszView()
        {
            InitializeComponent();
        }

        public async Task BetoltesAsync()
        {
            try
            {
                var kategoriak = await ApiClient.GetListAsync<Kategoria>("api/Kategoria");
                cbKategoria.ItemsSource = kategoriak.OrderBy(k => k.Nev).ToList();

                var lista = await ApiClient.GetListAsync<Alkatresz>("api/Alkatresz");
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
            if (cbKategoria.Items.Count > 0)
                cbKategoria.SelectedIndex = 0;
            tbNev.Text = "";
            tbKeszlet.Text = "0";
            tbNettoAr.Text = "0";
            tbAfa.Text = "27";
            tbPontszam.Text = "0";
            tbAdatok.Text = "{}";
        }

        private void DgAdatok_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgAdatok.SelectedItem is not Alkatresz elem)
                return;

            _kivalasztott = elem;
            cbKategoria.SelectedValue = elem.KategoriaId;
            tbNev.Text = elem.Nev ?? "";
            tbKeszlet.Text = elem.Keszlet.ToString();
            tbNettoAr.Text = elem.NettoAr.ToString();
            tbAfa.Text = elem.Afa.ToString();
            tbPontszam.Text = elem.Pontszam.ToString(CultureInfo.InvariantCulture);
            tbAdatok.Text = elem.Adatok ?? "{}";
        }

        private bool TryBuildDto(out AlkatreszDTO? dto)
        {
            dto = null;

            if (cbKategoria.SelectedValue is not int katId || katId <= 0)
            {
                MessageBox.Show("Válassz ki egy kategóriát!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(tbNev.Text))
            {
                MessageBox.Show("Az alkatrész neve nem lehet üres!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!int.TryParse(tbKeszlet.Text.Trim(), out int keszlet) || keszlet < 0)
            {
                MessageBox.Show("A készlet nem negatív egész szám kell legyen!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!int.TryParse(tbNettoAr.Text.Trim(), out int nettoAr) || nettoAr < 0)
            {
                MessageBox.Show("A nettó ár nem negatív egész szám kell legyen!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!int.TryParse(tbAfa.Text.Trim(), out int afa) || afa < 0 || afa > 100)
            {
                MessageBox.Show("Az ÁFA értéke 0 és 100 közötti egész szám lehet!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            var pontText = tbPontszam.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(pontText, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal pontszam) || pontszam < 0 || pontszam > 5)
            {
                MessageBox.Show("A pontszám 0 és 5 közötti szám lehet!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            var adatok = string.IsNullOrWhiteSpace(tbAdatok.Text) ? "{}" : tbAdatok.Text.Trim();
            try
            {
                using var doc = JsonDocument.Parse(adatok);
            }
            catch
            {
                MessageBox.Show("Az Adatok mezőnek érvényes JSON formátumúnak kell lennie!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            dto = new AlkatreszDTO
            {
                KategoriaId = katId,
                Nev = tbNev.Text.Trim(),
                Keszlet = keszlet,
                NettoAr = nettoAr,
                Afa = afa,
                Pontszam = pontszam,
                Adatok = adatok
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
                await ApiClient.PostAsync("api/Alkatresz", dto);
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
                await ApiClient.PutAsync($"api/Alkatresz/{_kivalasztott.Id}", dto);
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
                $"Biztosan törölni szeretnéd a(z) \"{_kivalasztott.Nev}\" alkatrészt?",
                "Törlés megerősítése",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (valasz != MessageBoxResult.Yes)
                return;

            try
            {
                await ApiClient.DeleteAsync($"api/Alkatresz/{_kivalasztott.Id}");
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
