using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RoboStock.Models
{
    public class Box
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Position { get; set; }
        public int MaxCapacity { get; set; }
        public int MinCapacity { get; set; }
        
        [ForeignKey("Component")]
        public int ComponentId { get; set; }
        public Component Component { get; set; }

        [ForeignKey("Paternoster")]
        public int PaternosterId { get; set; }
        public Paternoster Paternoster { get; set; }

        [ForeignKey("Report")]
        public int ReportId { get; set; }
        public Report Report { get; set; }
    }
}
