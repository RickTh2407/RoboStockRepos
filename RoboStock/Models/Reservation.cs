using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RoboStock.Models
{
    public class Reservation
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int Amount { get; set; }
        
        [ForeignKey("Order")]
        public int OrderId { get; set; }
        [NotMapped]
        public Order Order { get; set; }
        
        [ForeignKey("Component")]
        public int ComponentId { get; set; }
        [NotMapped]
        public Component Component { get; set; }
        public string Status { get; set; } = "Aangevraagd";
    }
}
