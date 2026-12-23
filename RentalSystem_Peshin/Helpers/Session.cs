using System.Net.Http;
using System.Net.Http.Headers;

namespace RentalSystem_Peshin.Helpers
{
    public static class Session
    {
        public static HttpClient Client = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5266/")
        };
        public static int UserId = 0;
        public static string Role = "";
        public static string FullName = "";
        public static string Login = "";

        public static void SetToken(string token)
        {
            Client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }
    }
}