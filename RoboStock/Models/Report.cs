using System.ComponentModel.DataAnnotations;

namespace RoboStock.Models
{
    public class Report
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Type { get; set; }
        public DateTime GeneratedAt { get; set; }


        public void Generate()
        {

        }
    }
}
