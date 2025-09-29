using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq.Expressions;

namespace RoboStock.Models
{
    public class Component
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string Category { get; set; }
        public int Amount { get; set; }
        
        public ICollection<ComponentOrder> Orders { get; set; } = new List<ComponentOrder>();
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
        public ICollection<Box> Boxes { get; set; } = new List<Box>();

        [ForeignKey("Report")]
        public int ReportId { get; set; }
        public Report Report { get; set; }
    }
}
