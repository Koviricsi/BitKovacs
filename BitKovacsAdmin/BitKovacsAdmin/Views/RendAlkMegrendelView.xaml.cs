using System.Windows;
using System.Windows.Controls;
using BitKovacsAdmin.Models;

namespace BitKovacsAdmin.Views
{
    public partial class RendAlkMegrendelView : UserControl
    {
        private RendAlkMegrendel? _kivalasztott;

        public RendAlkMegrendelView()
        {
            InitializeComponent();
        }

        public async Task BetoltesAsync()
        {
            try
            {
                var felhasznalok = await ApiClient.GetListAsync<Felhasznalo>("api/Felhasznalo");
                var felhMap = felhasznalok.ToDictionary(f => f.Id, f => $"{f.Vezeteknev} {f.Keresztnev}");

                var rendelesek = await ApiClient.GetListAsync<Rendeles>("api/Rendeles");
                foreach (var r in rendelesek)
                {
                    r.FelhasznaloNev = felhMap.TryGetValue(r.FelhasznaloId, out var fNev) ? fNev : $"#{r.FelhasznaloId}";
                }
                cbRendeles.ItemsSource = rendelesek.OrderBy(r => r.Id).ToList();

                var alkatreszek = await ApiClient.GetListAsync<Alkatresz>("api/Alkatresz");
                cbAlkatresz.ItemsSource = alkatreszek.OrderBy(a => a.Nev).ToList();

                var rendMap = rendelesek.ToDictionary(r => r.Id, r => r.MegjelenesNev);

                var lista = await ApiClient.GetListAsync<RendAlkMegrendel>("api/RendAlkMegrendel");
                foreach (var elem in lista)
                {
                    elem.RendelesMegnevezes = rendMap.TryGetValue(elem.RendId, out var rNev) ? rNev : $"#{elem.RendId}";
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
            if (cbRendeles.Items.Count > 0)
                cbRendeles.SelectedIndex = 0;
            if (cbAlkatresz.Items.Count > 0)
            {
                cbAlkatresz.SelectedIndex = 0;
                if (cbAlkatresz.SelectedItem is Alkatresz alk)
                {
                    tbNettoAr.Text = alk.NettoAr.ToString();
                    tbAfa.Text = alk.Afa.ToString();
                }
            }
            else
            {
                tbNettoAr.Text = "0";
                tbAfa.Text = "27";
            }
            tbMennyiseg.Text = "1";
        }

        private void CbAlkatresz_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_kivalasztott == null && cbAlkatresz.SelectedItem is Alkatresz alk)
            {
                tbNettoAr.Text = alk.NettoAr.ToString();
                tbAfa.Text = alk.Afa.ToString();
            }
        }

        private void DgAdatok_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgAdatok.SelectedItem is not RendAlkMegrendel elem)
                return;

            _kivalasztott = elem;
            cbRendeles.SelectedValue = elem.RendId;
            cbAlkatresz.SelectedValue = elem.AlkId;
            tbMennyiseg.Text = elem.Mennyiseg.ToString();
            tbNettoAr.Text = elem.NettoAr.ToString();
            tbAfa.Text = elem.Afa.ToString();
        }

        private bool TryReadValues(out int mennyiseg, out int nettoAr, out int afa)
        {
            mennyiseg = 0;
            nettoAr = 0;
            afa = 27;

            if (!int.TryParse(tbMennyiseg.Text.Trim(), out mennyiseg) || mennyiseg <= 0)
            {
                MessageBox.Show("A mennyiség pozitív egész szám kell legyen!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!int.TryParse(tbNettoAr.Text.Trim(), out nettoAr) || nettoAr < 0)
            {
                MessageBox.Show("A nettó ár nem negatív egész szám kell legyen!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!int.TryParse(tbAfa.Text.Trim(), out afa) || afa < 0 || afa > 100)
            {
                MessageBox.Show("Az ÁFA értéke 0 és 100 közötti egész szám lehet!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private async void BtnFrissites_Click(object sender, RoutedEventArgs e)
        {
            await BetoltesAsync();
        }

        private async void BtnLetrehozas_Click(object sender, RoutedEventArgs e)
        {
            if (cbRendeles.SelectedValue is not int rendId || rendId <= 0)
            {
                MessageBox.Show("Válassz ki egy rendelést!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cbAlkatresz.SelectedValue is not int alkId || alkId <= 0)
            {
                MessageBox.Show("Válassz ki egy alkatrészt!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!TryReadValues(out int mennyiseg, out int nettoAr, out int afa))
                return;

            try
            {
                var dto = new RendAlkMegrendelDTO
                {
                    RendId = rendId,
                    AlkId = alkId,
                    Mennyiseg = mennyiseg,
                    NettoAr = nettoAr,
                    Afa = afa
                };

                await ApiClient.PostAsync("api/RendAlkMegrendel", dto);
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

            int rendId = cbRendeles.SelectedValue is int r ? r : 0;
            int alkId = cbAlkatresz.SelectedValue is int a ? a : 0;
            if (rendId != _kivalasztott.RendId || alkId != _kivalasztott.AlkId)
            {
                MessageBox.Show("Az összetett kulcs (Rendelés és Alkatrész) nem módosítható! Töröld a sort és vedd fel újra.", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!TryReadValues(out int mennyiseg, out int nettoAr, out int afa))
                return;

            try
            {
                var dto = new RendAlkMegrendelDTO
                {
                    Mennyiseg = mennyiseg,
                    NettoAr = nettoAr,
                    Afa = afa
                };

                await ApiClient.PutAsync($"api/RendAlkMegrendel/{_kivalasztott.RendId}/{_kivalasztott.AlkId}", dto);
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
                $"Biztosan törölni szeretnéd a(z) \"{_kivalasztott.AlkatreszNev}\" tételt a(z) \"{_kivalasztott.RendelesMegnevezes}\" rendelésből?",
                "Törlés megerősítése",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (valasz != MessageBoxResult.Yes)
                return;

            try
            {
                await ApiClient.DeleteAsync($"api/RendAlkMegrendel/{_kivalasztott.RendId}/{_kivalasztott.AlkId}");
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
