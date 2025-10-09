using System.ComponentModel.DataAnnotations;

namespace RoboStock.Models
{
    public class Report
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Type { get; set; }
        public string Category { get; set; }
        public DateTime GeneratedAt { get; set; }

        Administrator Administrator { get; set; }

        public ICollection<Component> Components { get; set; } = new List<Component>();
        public ICollection<Box> Boxes { get; set; } = new List<Box>();
        public ICollection<Paternoster> Cabinets { get; set; } = new List<Paternoster>();

        public void UpdateDashboard()
        {

        }

        public void GenerateReport()
        {

        }
    }
}
