using System.ComponentModel.DataAnnotations.Schema;

namespace Vacations.Backend.Entities
{
    public class Holiday
    {
        public int Id { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal Days { get; set; }
        public string Type { get; set; } = null!;

        public Period? Period { get; set; }
        public int PeriodId { get; set; }
    }
}
