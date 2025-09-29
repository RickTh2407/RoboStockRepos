using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RoboStock.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public ICollection<Component>? Components { get; set; } = new List<Component>();
        public ICollection<Reservation>? Reservations { get; set; } = new List<Reservation>();

        [ForeignKey("User")]
        public int UserId { get; set; }
        [NotMapped]
        public User User { get; set; }
    }
}
