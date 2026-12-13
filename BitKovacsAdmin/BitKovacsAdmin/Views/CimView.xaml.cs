using System.Windows;
using System.Windows.Controls;
using BitKovacsAdmin.Models;

namespace BitKovacsAdmin.Views
{
    public partial class CimView : UserControl
    {
        private Cim? _kivalasztott;

        public CimView()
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

                var cimek = await ApiClient.GetListAsync<Cim>("api/Cim");
                foreach (var c in cimek)
                {
                    c.FelhasznaloNev = felhMap.TryGetValue(c.FelhId, out var nev) ? nev : $"#{c.FelhId}";
                }

                dgAdatok.ItemsSource = cimek;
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
            tbOrszag.Text = "Magyarország";
            tbIranyitoszam.Text = "";
            tbTelepules.Text = "";
            tbKozteruletNev.Text = "";
            tbKozteruletTipus.Text = "";
            tbHazszam.Text = "";
            tbEpulet.Text = "";
            tbEmelet.Text = "";
            tbAjto.Text = "";
            tbAdoszam.Text = "";
        }

        private void DgAdatok_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgAdatok.SelectedItem is not Cim elem)
                return;

            _kivalasztott = elem;
            cbFelhasznalo.SelectedValue = elem.FelhId;
            tbOrszag.Text = elem.Orszag ?? "";
            tbIranyitoszam.Text = elem.Iranyitoszam ?? "";
            tbTelepules.Text = elem.Telepules ?? "";
            tbKozteruletNev.Text = elem.KozteruletNev ?? "";
            tbKozteruletTipus.Text = elem.KozteruletTipus ?? "";
            tbHazszam.Text = elem.Hazszam ?? "";
            tbEpulet.Text = elem.Epulet ?? "";
            tbEmelet.Text = elem.Emelet ?? "";
            tbAjto.Text = elem.Ajto ?? "";
            tbAdoszam.Text = elem.Adoszam ?? "";
        }

        private bool TryBuildDto(out CimDTO? dto)
        {
            dto = null;

            if (cbFelhasznalo.SelectedValue is not int felhId || felhId <= 0)
            {
                MessageBox.Show("Válassz ki egy felhasználót!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(tbOrszag.Text) ||
                string.IsNullOrWhiteSpace(tbIranyitoszam.Text) ||
                string.IsNullOrWhiteSpace(tbTelepules.Text) ||
                string.IsNullOrWhiteSpace(tbKozteruletNev.Text) ||
                string.IsNullOrWhiteSpace(tbKozteruletTipus.Text) ||
                string.IsNullOrWhiteSpace(tbHazszam.Text))
            {
                MessageBox.Show("Az ország, irányítószám, település, közterület név/típus és házszám kitöltése kötelező!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            dto = new CimDTO
            {
                FelhId = felhId,
                Orszag = tbOrszag.Text.Trim(),
                Iranyitoszam = tbIranyitoszam.Text.Trim(),
                Telepules = tbTelepules.Text.Trim(),
                KozteruletNev = tbKozteruletNev.Text.Trim(),
                KozteruletTipus = tbKozteruletTipus.Text.Trim(),
                Hazszam = tbHazszam.Text.Trim(),
                Epulet = string.IsNullOrWhiteSpace(tbEpulet.Text) ? null : tbEpulet.Text.Trim(),
                Emelet = string.IsNullOrWhiteSpace(tbEmelet.Text) ? null : tbEmelet.Text.Trim(),
                Ajto = string.IsNullOrWhiteSpace(tbAjto.Text) ? null : tbAjto.Text.Trim(),
                Adoszam = string.IsNullOrWhiteSpace(tbAdoszam.Text) ? null : tbAdoszam.Text.Trim()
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
                await ApiClient.PostAsync("api/Cim", dto);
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
                await ApiClient.PutAsync($"api/Cim/{_kivalasztott.Id}", dto);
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
                $"Biztosan törölni szeretnéd a(z) \"{_kivalasztott.RovidCim}\" címet?",
                "Törlés megerősítése",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (valasz != MessageBoxResult.Yes)
                return;

            try
            {
                await ApiClient.DeleteAsync($"api/Cim/{_kivalasztott.Id}");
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
