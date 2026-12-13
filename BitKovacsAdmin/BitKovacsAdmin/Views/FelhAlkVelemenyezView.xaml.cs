using System.Windows;
using System.Windows.Controls;
using BitKovacsAdmin.Models;

namespace BitKovacsAdmin.Views
{
    public partial class FelhAlkVelemenyezView : UserControl
    {
        private FelhAlkVelemenyez? _kivalasztott;

        public FelhAlkVelemenyezView()
        {
            InitializeComponent();
            cbPontszam.ItemsSource = new List<ComboItem>
            {
                new ComboItem { Id = 0, Megnevezes = "-- Nincs --" },
                new ComboItem { Id = 1, Megnevezes = "1" },
                new ComboItem { Id = 2, Megnevezes = "2" },
                new ComboItem { Id = 3, Megnevezes = "3" },
                new ComboItem { Id = 4, Megnevezes = "4" },
                new ComboItem { Id = 5, Megnevezes = "5" }
            };
            cbPontszam.SelectedValue = 0;
        }

        public async Task BetoltesAsync()
        {
            try
            {
                var felhasznalok = await ApiClient.GetListAsync<Felhasznalo>("api/Felhasznalo");
                cbFelhasznalo.ItemsSource = felhasznalok.OrderBy(f => f.Vezeteknev).ThenBy(f => f.Keresztnev).ToList();

                var alkatreszek = await ApiClient.GetListAsync<Alkatresz>("api/Alkatresz");
                cbAlkatresz.ItemsSource = alkatreszek.OrderBy(a => a.Nev).ToList();

                var felhMap = felhasznalok.ToDictionary(f => f.Id, f => f.MegjelenesNev);

                var lista = await ApiClient.GetListAsync<FelhAlkVelemenyez>("api/FelhAlkVelemenyez");
                foreach (var v in lista)
                {
                    v.FelhasznaloNev = felhMap.TryGetValue(v.FelhId, out var nev) ? nev : $"#{v.FelhId}";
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
            if (cbAlkatresz.Items.Count > 0)
                cbAlkatresz.SelectedIndex = 0;
            cbPontszam.SelectedValue = 0;
            chkKedvenc.IsChecked = false;
            dpDatum.SelectedDate = DateTime.Today;
            tbSzoveg.Text = "";
        }

        private void DgAdatok_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgAdatok.SelectedItem is not FelhAlkVelemenyez elem)
                return;

            _kivalasztott = elem;
            cbFelhasznalo.SelectedValue = elem.FelhId;
            cbAlkatresz.SelectedValue = elem.AlkId;
            cbPontszam.SelectedValue = elem.Pontszam ?? 0;
            chkKedvenc.IsChecked = elem.KedvencnekJelol;
            dpDatum.SelectedDate = elem.Datum;
            tbSzoveg.Text = elem.Szoveg ?? "";
        }

        private async void BtnFrissites_Click(object sender, RoutedEventArgs e)
        {
            await BetoltesAsync();
        }

        private async void BtnLetrehozas_Click(object sender, RoutedEventArgs e)
        {
            if (cbFelhasznalo.SelectedValue is not int felhId || felhId <= 0)
            {
                MessageBox.Show("Válassz ki egy felhasználót!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cbAlkatresz.SelectedValue is not int alkId || alkId <= 0)
            {
                MessageBox.Show("Válassz ki egy alkatrészt!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int pontVal = cbPontszam.SelectedValue is int p ? p : 0;

            try
            {
                var dto = new VelemenyDTO
                {
                    FelhId = felhId,
                    AlkId = alkId,
                    Pontszam = pontVal <= 0 ? null : pontVal,
                    KedvencnekJelol = chkKedvenc.IsChecked == true,
                    Datum = dpDatum.SelectedDate ?? DateTime.Now,
                    Szoveg = string.IsNullOrWhiteSpace(tbSzoveg.Text) ? null : tbSzoveg.Text.Trim()
                };

                await ApiClient.PostAsync("api/FelhAlkVelemenyez", dto);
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

            int felhId = cbFelhasznalo.SelectedValue is int f ? f : 0;
            int alkId = cbAlkatresz.SelectedValue is int a ? a : 0;
            if (felhId != _kivalasztott.FelhId || alkId != _kivalasztott.AlkId)
            {
                MessageBox.Show("Az összetett kulcs (Felhasználó és Alkatrész) nem módosítható! Töröld a sort és vedd fel újra.", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int pontVal = cbPontszam.SelectedValue is int p ? p : 0;

            try
            {
                var dto = new VelemenyDTO
                {
                    Pontszam = pontVal <= 0 ? null : pontVal,
                    KedvencnekJelol = chkKedvenc.IsChecked == true,
                    Datum = dpDatum.SelectedDate ?? DateTime.Now,
                    Szoveg = string.IsNullOrWhiteSpace(tbSzoveg.Text) ? null : tbSzoveg.Text.Trim()
                };

                await ApiClient.PutAsync($"api/FelhAlkVelemenyez/{_kivalasztott.FelhId}/{_kivalasztott.AlkId}", dto);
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
                $"Biztosan törölni szeretnéd a(z) \"{_kivalasztott.FelhasznaloNev}\" - \"{_kivalasztott.AlkatreszNev}\" véleményt?",
                "Törlés megerősítése",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (valasz != MessageBoxResult.Yes)
                return;

            try
            {
                await ApiClient.DeleteAsync($"api/FelhAlkVelemenyez/{_kivalasztott.FelhId}/{_kivalasztott.AlkId}");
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
