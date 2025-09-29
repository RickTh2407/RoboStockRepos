using System.ComponentModel.DataAnnotations.Schema;

namespace RoboStock.Models
{
    public class ComponentBox
    {
        //joined because of many to many relation
        [ForeignKey("Component")]
        public int ComponentId { get; set; }
        public Component Component { get; set; }

        [ForeignKey("Box")]
        public int BoxId { get; set; }
        public Box Box { get; set; }
    }
}
