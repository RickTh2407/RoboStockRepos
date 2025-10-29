using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq.Expressions;

namespace RoboStock.Models
{
    public class Component
    {
        [Key]
        public int Id { get; set; }
        [Required, MaxLength(30)]
        [Column(Order = 0)]
        public string Category { get; set; }
        [Required, MaxLength(30)]
        [Column(Order = 1)]
        public string Type { get; set; }

        // Amount of what is left in the box
        public int Amount { get; set; }
        
        public ICollection<ComponentOrder> Orders { get; set; } = new List<ComponentOrder>();
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
        public ICollection<Box> Boxes { get; set; } = new List<Box>();

        [ForeignKey("Report")]
        public int? ReportId { get; set; }
        public Report? Report { get; set; }

        public static List<string> CategoryListed()
        {
            List<string> listedCategories = new List<string>();
            listedCategories.Add("Schroeven");
            listedCategories.Add("Bouten");
            listedCategories.Add("Sensoren");
            listedCategories.Add("Grijpers");
            listedCategories.Add("Boormachine");
            listedCategories.Add("Lasbrander");
            listedCategories.Add("Chipsets");
            listedCategories.Add("Schakeldraad");
            listedCategories.Add("Aarddraad");
            listedCategories.Add("Nuldraad");
            listedCategories.Add("Fasedraad");
            return listedCategories;
        }

        public static List<string> TypeListed()
        {
            List<string> listedTypes = new List<string>();
            listedTypes.Add("A");
            listedTypes.Add("B");
            listedTypes.Add("C");
            listedTypes.Add("D");
            listedTypes.Add("E");
            listedTypes.Add("F");
            listedTypes.Add("G");
            listedTypes.Add("H");
            listedTypes.Add("I");
            listedTypes.Add("J");
            listedTypes.Add("K");
            listedTypes.Add("L");
            listedTypes.Add("M");
            listedTypes.Add("N");
            return listedTypes;
        }
    }
}
