using System.IO;
using System.Windows;
using RentalSystem_Peshin.Helpers;

namespace RentalSystem_Peshin.Windows
{
    public partial class AdminWindow : Window
    {
        public AdminWindow()
        {
            InitializeComponent();
            lblInfo.Text = Session.FullName + " (Администратор)";
        }

        private void Products_Click(object sender, RoutedEventArgs e) => new ProductsWindow(true).ShowDialog();
        private void Customers_Click(object sender, RoutedEventArgs e) => new CustomersWindow(true).ShowDialog();
        private void Employees_Click(object sender, RoutedEventArgs e) => new EmployeesWindow().ShowDialog();
        private void Branches_Click(object sender, RoutedEventArgs e) => new BranchesWindow().ShowDialog();
        private void Rentals_Click(object sender, RoutedEventArgs e) => new RentalsWindow(true).ShowDialog();

        private async void Excel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var bytes = await Session.Client.GetByteArrayAsync("api/data/excel");
                var dlg = new Microsoft.Win32.SaveFileDialog
                {
                    FileName = "rentals.xlsx",
                    Filter = "Excel (*.xlsx)|*.xlsx"
                };
                if (dlg.ShowDialog() == true)
                {
                    File.WriteAllBytes(dlg.FileName, bytes);
                    MessageBox.Show("Файл сохранён");
                }
            }
            catch
            {
                MessageBox.Show("Ошибка выгрузки");
            }
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            Close();
        }
    }
}