namespace RentalSystem.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string ShortName { get; set; } = "";
        public int? TeacherId { get; set; }
        public Employee? Teacher { get; set; }
    }
}