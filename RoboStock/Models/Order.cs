namespace RoboStock.Models
{
    public class Order
    {
        public int Id { get; set; }
        public List<Component> Components { get; set; }
        public User User { get; set; }
    }
}
