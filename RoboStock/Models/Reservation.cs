using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RoboStock.Models
{
    public class Reservation
    {
        [Key]
        public int Id { get; set; }
        [Required]
        // Amount of what is still needed for the order.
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

        public static List<string> StatusList()
        {
            List<string> listedStatuses = new List<string>();
            listedStatuses.Add("Aangevraagd");
            listedStatuses.Add("Besteld");
            listedStatuses.Add("Ligt klaar");
            listedStatuses.Add("Afgerond");
            return listedStatuses;
        }
    }
}
