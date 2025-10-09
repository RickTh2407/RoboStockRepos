namespace RoboStock.Models
{
    public class Administrator : User
    {
        public ICollection<Report> Reports { get; set; } = new List<Report>();

        public void GenerateReport()
        {
            if (AccessLevel == AccessLevel.Administrator)
            {
                Report report = new Report();
                report.GenerateReport();
            }
        }
    }
}
