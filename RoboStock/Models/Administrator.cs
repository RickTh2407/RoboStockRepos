namespace RoboStock.Models
{
    public class Administrator : User
    {
        public ICollection<Report> Reports { get; set; } = new List<Report>();
    }
}
