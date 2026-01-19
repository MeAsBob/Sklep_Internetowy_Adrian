namespace Sklep_Internetowy_Adrian.Models
{
    public class CartItemVm
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
