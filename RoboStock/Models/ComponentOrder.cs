using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RoboStock.Models
{
    public class ComponentOrder
    {
        // Joined because of many to many relation
        [ForeignKey("Component")]
        public int ComponentId { get; set; }
        public Component Component { get; set; }
        
        [ForeignKey("Order")]
        public int OrderId { get; set; }
        public Order Order { get; set; }

        // Quantity of what is ordered
        public int Quantity { get; set; }
        // What still needs to be addded to the order
        public int? ToReserve { get; set; }
    }
}
