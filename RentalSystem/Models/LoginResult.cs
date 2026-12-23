namespace RentalSystem.Models
{
    public class LoginResult
    {
        public int Id { get; set; }
        public string Role { get; set; } = "";
        public string Name { get; set; } = "";
        public string Token { get; set; } = "";
    }
}