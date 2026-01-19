using System.ComponentModel.DataAnnotations;

namespace Sklep_Internetowy_Adrian.Models
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required, StringLength(120)]
        public string CustomerName { get; set; } = "";

        [Required, EmailAddress, StringLength(200)]
        public string Email { get; set; } = "";

        [Required, StringLength(300)]
        public string Address { get; set; } = "";

        public decimal Total { get; set; }

        public List<OrderItem> Items { get; set; } = new();
    }
}
