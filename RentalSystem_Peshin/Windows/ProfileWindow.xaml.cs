using System.Net.Http.Json;
using System.Windows;
using RentalSystem.Models;
using RentalSystem_Peshin.Helpers;

namespace RentalSystem_Peshin.Windows
{
    public partial class ProfileWindow : Window
    {
        public ProfileWindow()
        {
            InitializeComponent();
            Loaded += async (_, _) => await LoadAsync();
        }

        private async Task LoadAsync()
        {
            try
            {
                var emp = await Session.Client.GetFromJsonAsync<Employee>(
                    "api/data/employees/" + Session.UserId);

                if (emp != null)
                {
                    txtFull.Text = emp.FullName;
                    txtPos.Text = emp.Position;
                    dpBirth.SelectedDate = emp.BirthDate;
                }
            }
            catch
            {
                MessageBox.Show("Не удалось загрузить данные");
            }
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            var emp = new Employee
            {
                Id = Session.UserId,
                FullName = txtFull.Text,
                Position = txtPos.Text,
                BirthDate = dpBirth.SelectedDate ?? DateTime.Today,
                Password = txtPass.Password,
                Role = Session.Role
            };

            var res = await Session.Client.PutAsJsonAsync(
                "api/data/employees/" + Session.UserId, emp);

            if (res.IsSuccessStatusCode)
            {
                Session.FullName = txtFull.Text;
                MessageBox.Show("Сохранено");
                Close();
            }
            else
            {
                MessageBox.Show("Ошибка сохранения");
            }
        }
    }
}