using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using System.ComponentModel.DataAnnotations;

namespace RoboStock.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string? Name { get; set; }
        public string? Password { get; set; }
        public virtual ICollection<Order>? Orders { get; set; } = new List<Order>();
        public AccessLevel AccessLevel { get; set; }
    }
}
