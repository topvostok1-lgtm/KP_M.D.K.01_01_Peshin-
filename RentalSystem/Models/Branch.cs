namespace RentalSystem.Models
{
    public class Branch
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int StudentCount { get; set; }
        public int? TeacherId { get; set; }
        public Employee? Teacher { get; set; }
    }
}