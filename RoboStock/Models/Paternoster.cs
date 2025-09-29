using System.ComponentModel.DataAnnotations;

namespace RoboStock.Models
{
    public class Paternoster
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Location { get; set; }
        public int Capacity { get; set; }
    }
}
