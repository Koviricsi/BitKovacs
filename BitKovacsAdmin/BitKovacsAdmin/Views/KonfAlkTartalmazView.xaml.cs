using System.Windows;
using System.Windows.Controls;
using BitKovacsAdmin.Models;

namespace BitKovacsAdmin.Views
{
    public partial class KonfAlkTartalmazView : UserControl
    {
        private KonfAlkTartalmaz? _kivalasztott;

        public KonfAlkTartalmazView()
        {
            InitializeComponent();
        }

        public async Task BetoltesAsync()
        {
            try
            {
                var konfiguraciok = await ApiClient.GetListAsync<Konfiguracio>("api/Konfiguracio");
                cbKonfiguracio.ItemsSource = konfiguraciok.OrderBy(k => k.Id).ToList();

                var alkatreszek = await ApiClient.GetListAsync<Alkatresz>("api/Alkatresz");
                cbAlkatresz.ItemsSource = alkatreszek.OrderBy(a => a.Nev).ToList();

                var konfMap = konfiguraciok.ToDictionary(k => k.Id, k => k.MegjelenesNev);

                var lista = await ApiClient.GetListAsync<KonfAlkTartalmaz>("api/KonfAlkTartalmaz");
                foreach (var elem in lista)
                {
                    elem.KonfiguracioNev = konfMap.TryGetValue(elem.KonfId, out var nev) ? nev : $"#{elem.KonfId}";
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
            if (cbKonfiguracio.Items.Count > 0)
                cbKonfiguracio.SelectedIndex = 0;
            if (cbAlkatresz.Items.Count > 0)
                cbAlkatresz.SelectedIndex = 0;
            tbMennyiseg.Text = "1";
        }

        private void DgAdatok_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgAdatok.SelectedItem is not KonfAlkTartalmaz elem)
                return;

            _kivalasztott = elem;
            cbKonfiguracio.SelectedValue = elem.KonfId;
            cbAlkatresz.SelectedValue = elem.AlkId;
            tbMennyiseg.Text = elem.Mennyiseg.ToString();
        }

        private async void BtnFrissites_Click(object sender, RoutedEventArgs e)
        {
            await BetoltesAsync();
        }

        private async void BtnLetrehozas_Click(object sender, RoutedEventArgs e)
        {
            if (cbKonfiguracio.SelectedValue is not int konfId || konfId <= 0)
            {
                MessageBox.Show("Válassz ki egy konfigurációt!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cbAlkatresz.SelectedValue is not int alkId || alkId <= 0)
            {
                MessageBox.Show("Válassz ki egy alkatrészt!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(tbMennyiseg.Text.Trim(), out int mennyiseg) || mennyiseg <= 0)
            {
                MessageBox.Show("A mennyiség pozitív egész szám kell legyen!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var dto = new KonfAlkTartalmazDTO
                {
                    KonfId = konfId,
                    AlkId = alkId,
                    Mennyiseg = mennyiseg
                };

                await ApiClient.PostAsync("api/KonfAlkTartalmaz", dto);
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

            int konfId = cbKonfiguracio.SelectedValue is int k ? k : 0;
            int alkId = cbAlkatresz.SelectedValue is int a ? a : 0;
            if (konfId != _kivalasztott.KonfId || alkId != _kivalasztott.AlkId)
            {
                MessageBox.Show("Az összetett kulcs (Konfiguráció és Alkatrész) nem módosítható! Töröld a sort és vedd fel újra.", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(tbMennyiseg.Text.Trim(), out int mennyiseg) || mennyiseg <= 0)
            {
                MessageBox.Show("A mennyiség pozitív egész szám kell legyen!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var dto = new KonfAlkTartalmazDTO
                {
                    Mennyiseg = mennyiseg
                };

                await ApiClient.PutAsync($"api/KonfAlkTartalmaz/{_kivalasztott.KonfId}/{_kivalasztott.AlkId}", dto);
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
                $"Biztosan törölni szeretnéd a(z) \"{_kivalasztott.AlkatreszNev}\" elemet a(z) \"{_kivalasztott.KonfiguracioNev}\" konfigurációból?",
                "Törlés megerősítése",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (valasz != MessageBoxResult.Yes)
                return;

            try
            {
                await ApiClient.DeleteAsync($"api/KonfAlkTartalmaz/{_kivalasztott.KonfId}/{_kivalasztott.AlkId}");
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
