using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using RentalSystem.Models;
using RentalSystem_Peshin.Helpers;

namespace RentalSystem_Peshin.Windows
{
    public partial class RentalsWindow : Window
    {
        bool isAdmin;
        int selectedId = 0;

        public RentalsWindow(bool admin)
        {
            InitializeComponent();
            isAdmin = admin;
            dpStart.SelectedDate = DateTime.Today;
            dpEnd.SelectedDate = DateTime.Today.AddDays(7);

            if (!admin)
            {
                btnUpdate.Visibility = Visibility.Collapsed;
                btnDel.Visibility = Visibility.Collapsed;
            }

            Loaded += async (_, _) => await LoadAsync();
        }

        private async Task LoadAsync()
        {
            var products = await Session.Client.GetFromJsonAsync<List<Product>>("api/data/products");
            var customers = await Session.Client.GetFromJsonAsync<List<Customer>>("api/data/customers");
            var branches = await Session.Client.GetFromJsonAsync<List<Branch>>("api/data/branches");
            var rentals = await Session.Client.GetFromJsonAsync<List<RentalView>>("api/data/rentals");

            cbProduct.ItemsSource = products;
            cbCustomer.ItemsSource = customers;
            cbBranch.ItemsSource = branches;
            grid.ItemsSource = rentals;
        }

        private void Grid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (grid.SelectedItem is RentalView rv)
            {
                selectedId = rv.Id;
                cbProduct.SelectedValue = rv.ProductId;
                cbCustomer.SelectedValue = rv.CustomerId;
                cbBranch.SelectedValue = rv.BranchId;
                dpStart.SelectedDate = rv.StartDate;
                dpEnd.SelectedDate = rv.EndDate;
                rQty.Text = rv.Quantity.ToString();
            }
        }

        private async void Add_Click(object sender, RoutedEventArgs e)
        {
            if (cbProduct.SelectedValue == null || cbCustomer.SelectedValue == null || cbBranch.SelectedValue == null)
            {
                MessageBox.Show("Выберите товар, покупателя и филиал");
                return;
            }

            var r = new Rental
            {
                ProductId = (int)cbProduct.SelectedValue,
                CustomerId = (int)cbCustomer.SelectedValue,
                BranchId = (int)cbBranch.SelectedValue,
                EmployeeId = Session.UserId,
                Quantity = int.TryParse(rQty.Text, out var q) ? q : 1,
                StartDate = dpStart.SelectedDate ?? DateTime.Today,
                EndDate = dpEnd.SelectedDate ?? DateTime.Today.AddDays(7)
            };

            await Session.Client.PostAsJsonAsync("api/data/rentals", r);
            await LoadAsync();
        }

        private async void Update_Click(object sender, RoutedEventArgs e)
        {
            if (!isAdmin || selectedId == 0) return;

            var r = new Rental
            {
                Id = selectedId,
                ProductId = cbProduct.SelectedValue != null ? (int)cbProduct.SelectedValue : 1,
                CustomerId = cbCustomer.SelectedValue != null ? (int)cbCustomer.SelectedValue : 1,
                BranchId = cbBranch.SelectedValue != null ? (int)cbBranch.SelectedValue : 1,
                EmployeeId = Session.UserId,
                Quantity = int.TryParse(rQty.Text, out var q) ? q : 1,
                StartDate = dpStart.SelectedDate ?? DateTime.Today,
                EndDate = dpEnd.SelectedDate ?? DateTime.Today.AddDays(7)
            };

            await Session.Client.PutAsJsonAsync("api/data/rentals/" + selectedId, r);
            await LoadAsync();
        }

        private async void Del_Click(object sender, RoutedEventArgs e)
        {
            if (!isAdmin || selectedId == 0) return;
            await Session.Client.DeleteAsync("api/data/rentals/" + selectedId);
            selectedId = 0;
            await LoadAsync();
        }
    }
}