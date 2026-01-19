using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Sklep_Internetowy_Adrian.Helpers;
using Sklep_Internetowy_Adrian.Models;

namespace Sklep_Internetowy_Adrian.Pages.Cart
{
    public class IndexModel : PageModel
    {
        private const string CartKey = "CART";

        public List<CartItemVm> Items { get; set; } = new();
        public decimal Total => Items.Sum(x => x.Price * x.Quantity);

        public void OnGet()
        {
            Items = HttpContext.Session.GetObject<List<CartItemVm>>(CartKey) ?? new();
        }

        public IActionResult OnPostRemove(int productId)
        {
            var cart = HttpContext.Session.GetObject<List<CartItemVm>>(CartKey) ?? new();
            var item = cart.FirstOrDefault(x => x.ProductId == productId);
            if (item != null)
            {
                item.Quantity--;
                if (item.Quantity <= 0)
                    cart.Remove(item);

                HttpContext.Session.SetObject(CartKey, cart);
            }
            return RedirectToPage();
        }
    }
}
