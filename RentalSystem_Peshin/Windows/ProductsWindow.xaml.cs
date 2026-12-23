using RentalSystem.Models;
using RentalSystem_Peshin.Helpers;
using System.Globalization;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;

namespace RentalSystem_Peshin
{
    public partial class ProductsWindow : Window
    {
        bool isAdmin;
        int selectedId = 0;

        public ProductsWindow(bool admin)
        {
            InitializeComponent();
            isAdmin = admin;
            if (!admin) tools.Visibility = Visibility.Collapsed;
            Loaded += async (_, _) => await LoadAsync();
        }

        private decimal ParsePrice(string s)
        {
            s = (s ?? "").Replace(',', '.').Trim();
            if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var val))
                return Math.Round(val, 2);
            return 0;
        }

        private async Task LoadAsync()
        {
            var list = await Session.Client.GetFromJsonAsync<List<Product>>("api/data/products");
            grid.ItemsSource = list;
        }

        private void Grid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (grid.SelectedItem is Product p)
            {
                selectedId = p.Id;
                pName.Text = p.Name;
                pGenre.Text = p.Genre;
                pPrice.Text = p.Price.ToString("0.##", CultureInfo.CurrentCulture);
                pQty.Text = p.Quantity.ToString();
                pDesc.Text = p.Description;
            }
        }

        private async void Add_Click(object sender, RoutedEventArgs e)
        {
            if (!isAdmin) return;
            var p = new Product
            {
                Name = pName.Text,
                Genre = pGenre.Text,
                Price = ParsePrice(pPrice.Text),
                Quantity = int.TryParse(pQty.Text, out var q) ? q : 0,
                Description = pDesc.Text
            };
            await Session.Client.PostAsJsonAsync("api/data/products", p);
            await LoadAsync();
        }

        private async void Update_Click(object sender, RoutedEventArgs e)
        {
            if (!isAdmin || selectedId == 0) return;
            var p = new Product
            {
                Id = selectedId,
                Name = pName.Text,
                Genre = pGenre.Text,
                Price = ParsePrice(pPrice.Text),
                Quantity = int.TryParse(pQty.Text, out var q) ? q : 0,
                Description = pDesc.Text
            };
            await Session.Client.PutAsJsonAsync("api/data/products/" + selectedId, p);
            await LoadAsync();
        }

        private async void Del_Click(object sender, RoutedEventArgs e)
        {
            if (!isAdmin || selectedId == 0) return;
            await Session.Client.DeleteAsync("api/data/products/" + selectedId);
            selectedId = 0;
            await LoadAsync();
        }
    }
}