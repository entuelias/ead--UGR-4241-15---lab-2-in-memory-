// Models/Pizza.cs
using System.ComponentModel.DataAnnotations;

namespace PizzaStore.Models
{
    public class Pizza
    {
        [Key]
        public int Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }
    }
}
