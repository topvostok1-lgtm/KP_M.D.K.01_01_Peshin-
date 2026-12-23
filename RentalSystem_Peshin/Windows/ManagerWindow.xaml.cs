using System.IO;
using System.Windows;
using RentalSystem_Peshin.Helpers;

namespace RentalSystem_Peshin.Windows
{
    public partial class ManagerWindow : Window
    {
        public ManagerWindow()
        {
            InitializeComponent();
            lblInfo.Text = Session.FullName + " (Менеджер)";
        }

        private void Profile_Click(object sender, RoutedEventArgs e) => new ProfileWindow().ShowDialog();
        private void Products_Click(object sender, RoutedEventArgs e) => new ProductsWindow(false).ShowDialog();
        private void Rentals_Click(object sender, RoutedEventArgs e) => new RentalsWindow(false).ShowDialog();

        private async void Excel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var bytes = await Session.Client.GetByteArrayAsync("api/data/excel");
                var dlg = new Microsoft.Win32.SaveFileDialog
                {
                    FileName = "my_rentals.xlsx",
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