using System.ComponentModel.DataAnnotations.Schema;

namespace RentalSystem.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Position { get; set; } = "";
        public DateTime BirthDate { get; set; }
        public string Login { get; set; } = "";
        public string Password { get; set; } = "";
        public string Role { get; set; } = "Manager";

        [NotMapped]
        public string RoleRu => Role == "Admin" ? "Администратор" : "Менеджер";
    }
}