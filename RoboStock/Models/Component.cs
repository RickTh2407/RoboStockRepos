namespace RoboStock.Models
{
    public class Component
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public int Amount { get; set; }
        public Box Box { get; set; }
    }
}
