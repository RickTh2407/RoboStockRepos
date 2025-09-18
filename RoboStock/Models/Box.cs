namespace RoboStock.Models
{
    public class Box
    {
        public int Id { get; set; }
        public string Position { get; set; }
        public int MaxCapacity { get; set; }
        public int MinCapacity { get; set; }
        public Paternoster Paternoster { get; set; }
    }
}
