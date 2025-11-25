namespace Vacations.Backend.Entities
{
    public class Employee
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Department { get; set; } = null!;
        public string Code { get; set; } = null!;

        public ICollection<Period>? ProductCategories { get; set; }
    }
}
