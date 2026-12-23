using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using RentalSystem.Models;
using RentalSystem_Peshin.Helpers;

namespace RentalSystem_Peshin.Windows
{
    public partial class EmployeesWindow : Window
    {
        int selectedId = 0;

        public EmployeesWindow()
        {
            InitializeComponent();
            Loaded += async (_, _) => await LoadAsync();
        }

        private async Task LoadAsync()
        {
            var list = await Session.Client.GetFromJsonAsync<List<Employee>>("api/data/employees");
            grid.ItemsSource = list;
        }

        private void Grid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (grid.SelectedItem is Employee emp)
            {
                selectedId = emp.Id;
                eFull.Text = emp.FullName;
                ePos.Text = emp.Position;
                eBirth.SelectedDate = emp.BirthDate;
                eLogin.Text = emp.Login;
                ePass.Text = emp.Password;
                eRole.SelectedIndex = emp.Role == "Admin" ? 0 : 1;
            }
        }

        private async void Add_Click(object sender, RoutedEventArgs e)
        {
            var emp = new Employee
            {
                FullName = eFull.Text,
                Position = ePos.Text,
                BirthDate = eBirth.SelectedDate ?? DateTime.Today,
                Login = eLogin.Text,
                Password = ePass.Text,
                Role = (eRole.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Manager"
            };
            await Session.Client.PostAsJsonAsync("api/data/employees", emp);
            await LoadAsync();
        }

        private async void Update_Click(object sender, RoutedEventArgs e)
        {
            if (selectedId == 0) return;
            var emp = new Employee
            {
                Id = selectedId,
                FullName = eFull.Text,
                Position = ePos.Text,
                BirthDate = eBirth.SelectedDate ?? DateTime.Today,
                Login = eLogin.Text,
                Password = ePass.Text,
                Role = (eRole.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Manager"
            };
            await Session.Client.PutAsJsonAsync("api/data/employees/" + selectedId, emp);
            await LoadAsync();
        }

        private async void Del_Click(object sender, RoutedEventArgs e)
        {
            if (selectedId == 0) return;
            await Session.Client.DeleteAsync("api/data/employees/" + selectedId);
            selectedId = 0;
            await LoadAsync();
        }
    }
}