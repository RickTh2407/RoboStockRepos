using System.ComponentModel.DataAnnotations;

namespace RoboStock.Models
{
    public class Report
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public DateTime GeneratedAt { get; set; }

        Administrator Administrator { get; set; }

        public ICollection<Component> Components { get; set; } = new List<Component>();
        public ICollection<Box> Boxes { get; set; } = new List<Box>();
        public ICollection<Paternoster> Cabinets { get; set; } = new List<Paternoster>();

        public static List<string> TypeListed()
        {
            List<string> listedTypes = new List<string>();
            listedTypes.Add("Alles");
            listedTypes.Add("");
            return listedTypes;
        }
        
        public static List<string> CategoryListed()
        {
            List<string> listedCategories = new List<string>();
            listedCategories.Add("Alles");
            listedCategories.Add("");
            return listedCategories;
        }
    }
}
