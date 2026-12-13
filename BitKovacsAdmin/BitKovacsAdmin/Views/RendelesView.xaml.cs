using System.Windows;
using System.Windows.Controls;
using BitKovacsAdmin.Models;

namespace BitKovacsAdmin.Views
{
    public partial class RendelesView : UserControl
    {
        private Rendeles? _kivalasztott;

        private static readonly List<string> ErvenyesStatuszok = new()
        {
            "Kosár", "Leadva", "Feldolgozás alatt", "Fizetve",
            "Szállítás alatt", "Kiszállítva", "Teljesítve", "Törölve"
        };

        public RendelesView()
        {
            InitializeComponent();
            cbStatusz.ItemsSource = ErvenyesStatuszok;
            cbStatusz.SelectedItem = "Kosár";
        }

        public async Task BetoltesAsync()
        {
            try
            {
                var felhasznalok = await ApiClient.GetListAsync<Felhasznalo>("api/Felhasznalo");
                cbFelhasznalo.ItemsSource = felhasznalok.OrderBy(f => f.Vezeteknev).ThenBy(f => f.Keresztnev).ToList();
                var felhMap = felhasznalok.ToDictionary(f => f.Id, f => f.MegjelenesNev);

                var kuponok = await ApiClient.GetListAsync<Kupon>("api/Kupon");
                var kuponOpcio = new List<ComboItem> { new ComboItem { Id = 0, Megnevezes = "-- Nincs --" } };
                foreach (var k in kuponok.OrderBy(x => x.Kod))
                {
                    kuponOpcio.Add(new ComboItem { Id = k.Id, Megnevezes = k.MegjelenesNev });
                }
                cbKupon.ItemsSource = kuponOpcio;

                var cimek = await ApiClient.GetListAsync<Cim>("api/Cim");
                var cimOpcio = new List<ComboItem> { new ComboItem { Id = 0, Megnevezes = "-- Nincs --" } };
                foreach (var c in cimek.OrderBy(x => x.Id))
                {
                    var felhNev = felhMap.TryGetValue(c.FelhId, out var n) ? n : $"#{c.FelhId}";
                    cimOpcio.Add(new ComboItem { Id = c.Id, Megnevezes = $"{c.RovidCim} ({felhNev})" });
                }
                cbSzalCim.ItemsSource = cimOpcio;
                cbSzamCim.ItemsSource = cimOpcio.ToList();

                var lista = await ApiClient.GetListAsync<Rendeles>("api/Rendeles");
                foreach (var r in lista)
                {
                    r.FelhasznaloNev = felhMap.TryGetValue(r.FelhasznaloId, out var nev) ? nev : $"#{r.FelhasznaloId}";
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
            cbStatusz.SelectedItem = "Kosár";
            cbKupon.SelectedValue = 0;
            cbSzalCim.SelectedValue = 0;
            cbSzamCim.SelectedValue = 0;
            tbNettoOsszeg.Text = "0";
            tbBruttoOsszeg.Text = "0";
            dpRendelesDatum.SelectedDate = null;
            tbFizetesiMod.Text = "";
            tbSzallitasiMod.Text = "";
        }

        private void DgAdatok_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgAdatok.SelectedItem is not Rendeles elem)
                return;

            _kivalasztott = elem;
            cbFelhasznalo.SelectedValue = elem.FelhasznaloId;
            cbStatusz.SelectedItem = elem.Statusz ?? "Kosár";
            cbKupon.SelectedValue = elem.KuponId ?? 0;
            cbSzalCim.SelectedValue = elem.SzalCimId ?? 0;
            cbSzamCim.SelectedValue = elem.SzamCimId ?? 0;
            tbNettoOsszeg.Text = elem.NettoOsszeg.ToString();
            tbBruttoOsszeg.Text = elem.BruttoOsszeg.ToString();
            dpRendelesDatum.SelectedDate = elem.RendelesDatum;
            tbFizetesiMod.Text = elem.FizetesiMod ?? "";
            tbSzallitasiMod.Text = elem.SzallitasiMod ?? "";
        }

        private bool TryBuildDto(out RendelesDTO? dto)
        {
            dto = null;

            if (cbFelhasznalo.SelectedValue is not int felhId || felhId <= 0)
            {
                MessageBox.Show("Válassz ki egy felhasználót!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!int.TryParse(tbNettoOsszeg.Text.Trim(), out int netto) || netto < 0)
            {
                MessageBox.Show("A nettó összeg nem negatív egész szám kell legyen!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!int.TryParse(tbBruttoOsszeg.Text.Trim(), out int brutto) || brutto < 0 || brutto < netto)
            {
                MessageBox.Show("A bruttó összeg nem negatív egész szám kell legyen, és nem lehet kisebb a nettó összegnél!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            int kuponId = cbKupon.SelectedValue is int k ? k : 0;
            int szalId = cbSzalCim.SelectedValue is int szl ? szl : 0;
            int szamId = cbSzamCim.SelectedValue is int szm ? szm : 0;

            dto = new RendelesDTO
            {
                FelhasznaloId = felhId,
                KuponId = kuponId <= 0 ? null : kuponId,
                SzalCimId = szalId <= 0 ? null : szalId,
                SzamCimId = szamId <= 0 ? null : szamId,
                Statusz = cbStatusz.SelectedItem?.ToString() ?? "Kosár",
                NettoOsszeg = netto,
                BruttoOsszeg = brutto,
                RendelesDatum = dpRendelesDatum.SelectedDate,
                FizetesiMod = string.IsNullOrWhiteSpace(tbFizetesiMod.Text) ? null : tbFizetesiMod.Text.Trim(),
                SzallitasiMod = string.IsNullOrWhiteSpace(tbSzallitasiMod.Text) ? null : tbSzallitasiMod.Text.Trim()
            };
            return true;
        }

        private void BtnDatumTorol_Click(object sender, RoutedEventArgs e)
        {
            dpRendelesDatum.SelectedDate = null;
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
                await ApiClient.PostAsync("api/Rendeles", dto);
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
                await ApiClient.PutAsync($"api/Rendeles/{_kivalasztott.Id}", dto);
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
                $"Biztosan törölni szeretnéd a(z) #{_kivalasztott.Id} rendelést?",
                "Törlés megerősítése",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (valasz != MessageBoxResult.Yes)
                return;

            try
            {
                await ApiClient.DeleteAsync($"api/Rendeles/{_kivalasztott.Id}");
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
