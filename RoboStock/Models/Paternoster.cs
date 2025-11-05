using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RoboStock.Models
{
    public class Paternoster
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Location { get; set; }
        public int Capacity { get; set; }
        public ICollection<Box> Boxes { get; set; } = new List<Box>();

        [ForeignKey("Report")]
        public int? ReportId { get; set; }
        public Report? Report { get; set; }

    }
}
