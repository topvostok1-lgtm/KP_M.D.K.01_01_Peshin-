using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using RentalSystem.Models;
using RentalSystem_Peshin.Helpers;

namespace RentalSystem_Peshin.Windows
{
    public partial class CustomersWindow : Window
    {
        int selectedId = 0;

        public CustomersWindow(bool admin)
        {
            InitializeComponent();
            if (!admin) tools.Visibility = Visibility.Collapsed;
            Loaded += async (_, _) => await LoadAsync();
        }

        private async Task LoadAsync()
        {
            var list = await Session.Client.GetFromJsonAsync<List<Customer>>("api/data/customers");
            grid.ItemsSource = list;
        }

        private void Grid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (grid.SelectedItem is Customer c)
            {
                selectedId = c.Id;
                cName.Text = c.Name;
                cShort.Text = c.ShortName;
            }
        }

        private async void Add_Click(object sender, RoutedEventArgs e)
        {
            var c = new Customer { Name = cName.Text, ShortName = cShort.Text };
            await Session.Client.PostAsJsonAsync("api/data/customers", c);
            await LoadAsync();
        }

        private async void Update_Click(object sender, RoutedEventArgs e)
        {
            if (selectedId == 0) return;
            var c = new Customer { Id = selectedId, Name = cName.Text, ShortName = cShort.Text };
            await Session.Client.PutAsJsonAsync("api/data/customers/" + selectedId, c);
            await LoadAsync();
        }

        private async void Del_Click(object sender, RoutedEventArgs e)
        {
            if (selectedId == 0) return;
            await Session.Client.DeleteAsync("api/data/customers/" + selectedId);
            selectedId = 0;
            await LoadAsync();
        }
    }
}