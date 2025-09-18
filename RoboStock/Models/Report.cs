namespace RoboStock.Models
{
    public class Report
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public DateTime GeneratedAt { get; set; }

        public void Generate()
        {

        }
    }
}
