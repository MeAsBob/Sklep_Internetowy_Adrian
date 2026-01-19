using System.ComponentModel.DataAnnotations;

namespace Sklep_Internetowy_Adrian.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required, StringLength(120)]
        public string Name { get; set; } = "";

        [StringLength(2000)]
        public string? Description { get; set; }

        [Range(0.01, 1_000_000)]
        public decimal Price { get; set; }

        [Range(0, 1_000_000)]
        public int Stock { get; set; }

        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
