using System.ComponentModel.DataAnnotations;

namespace RoboStock.Models
{
    public enum AccessLevel
    {
        [Display(Name = "Medewerker")]
        Worker,
        [Display(Name = "Beheerder")]
        Administrator
    }
}
