namespace RoboStock.Models
{
    public class Reservation
    {
        public int Id { get; set; }
        public Order Order { get; set; }
        public Component Component { get; set; }
        public int Amount { get; set; }
    }
}
