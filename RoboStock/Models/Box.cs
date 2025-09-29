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
        public ICollection<ComponentBox> Components { get; set; } = new List<ComponentBox>();
        
        [ForeignKey("Paternoster")]
        public int PaternosterId { get; set; }
        [NotMapped]
        public Paternoster Paternoster { get; set; }
    }
}
