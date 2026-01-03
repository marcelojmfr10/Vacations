using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vacations.Backend.Entities
{
    public class Period
    {
        public int Id { get; set; }
        [Display(Name = "Inicio")]
        public DateTime StartDate { get; set; }
        [Display(Name = "Fin")]
        public DateTime EndDate { get; set; }
        [Display(Name = "Días")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Days { get; set; }

        public Employee? Employee { get; set; }
        public int EmployeeId { get; set; }

        public ICollection<Holiday>? PeriodHolidays { get; set; }
    }
}
