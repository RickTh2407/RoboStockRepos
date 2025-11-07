using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RoboStock.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Status { get; set; } = "In behandeling";
        public string Type { get; set; } = "Verzamelen";
        public ICollection<ComponentOrder> Components { get; set; } = new List<ComponentOrder>();
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
        
        [ForeignKey("User")]
        public int? UserId { get; set; }
        public virtual User? User { get; set; }

        public static List<string> StatusList()
        {
            List<string> listedStatuses = new List<string>();
            listedStatuses.Add("In behandeling");
            listedStatuses.Add("In afwachting van reservatie");
            listedStatuses.Add("Afgerond");
            return listedStatuses;
        }
    }
}
