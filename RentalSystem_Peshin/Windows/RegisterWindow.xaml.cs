using System.Net.Http.Json;
using System.Windows;
using RentalSystem.Models;
using RentalSystem_Peshin.Helpers;

namespace RentalSystem_Peshin.Windows
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private async void Reg_Click(object sender, RoutedEventArgs e)
        {
            lblError.Text = "";
            if (string.IsNullOrWhiteSpace(txtLogin.Text) || string.IsNullOrWhiteSpace(txtPass.Password))
            {
                lblError.Text = "Заполните логин и пароль";
                return;
            }

            var emp = new Employee
            {
                FullName = txtFull.Text,
                Position = txtPos.Text,
                BirthDate = dpBirth.SelectedDate ?? DateTime.Today,
                Login = txtLogin.Text,
                Password = txtPass.Password,
                Role = "Manager"
            };

            var res = await Session.Client.PostAsJsonAsync("api/auth/register", emp);
            if (!res.IsSuccessStatusCode)
            {
                lblError.Text = "Ошибка: такой логин уже есть";
                return;
            }

            MessageBox.Show("Регистрация успешна. Войдите.");
            new MainWindow().Show();
            Close();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            Close();
        }
    }
}