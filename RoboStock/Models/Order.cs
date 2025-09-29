using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RoboStock.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Status { get; set; } = "Incompleet";
        public ICollection<ComponentOrder> Components { get; set; } = new List<ComponentOrder>();
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
        
        [ForeignKey("User")]
        public int UserId { get; set; }
        public User User { get; set; }
    }
}
