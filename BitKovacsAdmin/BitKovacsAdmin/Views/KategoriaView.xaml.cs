using System.Windows;
using System.Windows.Controls;
using BitKovacsAdmin.Models;

namespace BitKovacsAdmin.Views
{
    public partial class KategoriaView : UserControl
    {
        private Kategoria? _kivalasztott;

        public KategoriaView()
        {
            InitializeComponent();
        }

        public async Task BetoltesAsync()
        {
            try
            {
                var lista = await ApiClient.GetListAsync<Kategoria>("api/Kategoria");
                dgAdatok.ItemsSource = lista;

                var szuloOpcio = new List<ComboItem>
                {
                    new ComboItem { Id = 0, Megnevezes = "-- Nincs (főkategória) --" }
                };
                foreach (var kat in lista.OrderBy(k => k.Nev))
                {
                    szuloOpcio.Add(new ComboItem { Id = kat.Id, Megnevezes = kat.MegjelenesNev });
                }

                cbSzulo.ItemsSource = szuloOpcio;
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
            tbNev.Text = "";
            cbSzulo.SelectedValue = 0;
        }

        private void DgAdatok_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgAdatok.SelectedItem is not Kategoria elem)
                return;

            _kivalasztott = elem;
            tbNev.Text = elem.Nev ?? "";
            cbSzulo.SelectedValue = elem.SzuloId ?? 0;
        }

        private async void BtnFrissites_Click(object sender, RoutedEventArgs e)
        {
            await BetoltesAsync();
        }

        private async void BtnLetrehozas_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbNev.Text))
            {
                MessageBox.Show("A kategória neve nem lehet üres!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                int szuloVal = cbSzulo.SelectedValue is int id ? id : 0;
                var dto = new KategoriaDTO
                {
                    Nev = tbNev.Text.Trim(),
                    SzuloId = szuloVal <= 0 ? null : szuloVal
                };

                await ApiClient.PostAsync("api/Kategoria", dto);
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

            if (string.IsNullOrWhiteSpace(tbNev.Text))
            {
                MessageBox.Show("A kategória neve nem lehet üres!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int szuloVal = cbSzulo.SelectedValue is int id ? id : 0;
            if (szuloVal == _kivalasztott.Id)
            {
                MessageBox.Show("Egy kategória nem lehet saját magának a szülője!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var dto = new KategoriaDTO
                {
                    Nev = tbNev.Text.Trim(),
                    SzuloId = szuloVal <= 0 ? null : szuloVal
                };

                await ApiClient.PutAsync($"api/Kategoria/{_kivalasztott.Id}", dto);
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
                $"Biztosan törölni szeretnéd a(z) \"{_kivalasztott.Nev}\" kategóriát?",
                "Törlés megerősítése",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (valasz != MessageBoxResult.Yes)
                return;

            try
            {
                await ApiClient.DeleteAsync($"api/Kategoria/{_kivalasztott.Id}");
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
