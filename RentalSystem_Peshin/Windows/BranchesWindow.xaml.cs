using DocumentFormat.OpenXml.Bibliography;
using RentalSystem.Models;
using RentalSystem_Peshin.Helpers;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;

namespace RentalSystem_Peshin.Windows
{
    public partial class BranchesWindow : Window
    {
        int selectedId = 0;

        public BranchesWindow()
        {
            InitializeComponent();
            Loaded += async (_, _) => await LoadAsync();
        }

        private async Task LoadAsync()
        {
            var list = await Session.Client.GetFromJsonAsync<List<Branch>>("api/data/branches");
            grid.ItemsSource = list;
        }

        private void Grid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (grid.SelectedItem is Branch b)
            {
                selectedId = b.Id;
                bName.Text = b.Name;
                bCount.Text = b.StudentCount.ToString();
            }
        }

        private async void Add_Click(object sender, RoutedEventArgs e)
        {
            var b = new Branch
            {
                Name = bName.Text,
                StudentCount = int.TryParse(bCount.Text, out var c) ? c : 0
            };
            await Session.Client.PostAsJsonAsync("api/data/branches", b);
            await LoadAsync();
        }

        private async void Update_Click(object sender, RoutedEventArgs e)
        {
            if (selectedId == 0) return;
            var b = new Branch
            {
                Id = selectedId,
                Name = bName.Text,
                StudentCount = int.TryParse(bCount.Text, out var c) ? c : 0
            };
            await Session.Client.PutAsJsonAsync("api/data/branches/" + selectedId, b);
            await LoadAsync();
        }

        private async void Del_Click(object sender, RoutedEventArgs e)
        {
            if (selectedId == 0) return;
            await Session.Client.DeleteAsync("api/data/branches/" + selectedId);
            selectedId = 0;
            await LoadAsync();
        }
    }
}