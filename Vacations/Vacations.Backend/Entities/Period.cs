using System.ComponentModel.DataAnnotations.Schema;

namespace Vacations.Backend.Entities
{
    public class Period
    {
        public int Id { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal Days { get; set; }

        public Employee? Employee { get; set; }
        public int EmployeeId { get; set; }

        public ICollection<Holiday>? PeriodHolidays { get; set; }
    }
}
