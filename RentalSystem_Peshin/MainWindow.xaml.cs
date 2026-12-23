using System.Net.Http.Json;
using System.Windows;
using RentalSystem.Models;
using RentalSystem_Peshin.Helpers;
using RentalSystem_Peshin.Windows;

namespace RentalSystem_Peshin
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            txtLogin.Focus();
        }

        private async void Login_Click(object sender, RoutedEventArgs e)
        {
            lblError.Text = "";
            if (string.IsNullOrWhiteSpace(txtLogin.Text) || string.IsNullOrWhiteSpace(txtPass.Password))
            {
                lblError.Text = "Заполните логин и пароль";
                return;
            }

            try
            {
                var res = await Session.Client.PostAsync(
                    "api/auth/login?login=" + Uri.EscapeDataString(txtLogin.Text) +
                    "&password=" + Uri.EscapeDataString(txtPass.Password), null);

                if (!res.IsSuccessStatusCode)
                {
                    lblError.Text = "Неверный логин или пароль";
                    return;
                }

                var user = await res.Content.ReadFromJsonAsync<LoginResult>();
                if (user == null || string.IsNullOrEmpty(user.Token))
                {
                    lblError.Text = "Ошибка авторизации";
                    return;
                }

                Session.SetToken(user.Token);
                Session.UserId = user.Id;
                Session.Role = user.Role;
                Session.FullName = user.Name;
                Session.Login = txtLogin.Text;

                Window next = user.Role == "Admin" ? new AdminWindow() : new ManagerWindow();
                next.Show();
                Close();
            }
            catch
            {
                lblError.Text = "Сервер недоступен. Запустите API (порт 5266)";
            }
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            new RegisterWindow().Show();
            Close();
        }
    }
}