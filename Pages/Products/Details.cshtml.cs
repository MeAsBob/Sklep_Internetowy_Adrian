using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Sklep_Internetowy_Adrian.Data;
using Sklep_Internetowy_Adrian.Helpers;
using Sklep_Internetowy_Adrian.Models;

namespace Sklep_Internetowy_Adrian.Pages.Products
{
    public class DetailsModel : PageModel
    {
        private readonly ShopDbContext _db;
        public DetailsModel(ShopDbContext db) => _db = db;

        public Product Product { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var p = await _db.Products
                .Include(x => x.Category)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (p == null) return NotFound();

            Product = p;
            return Page();
        }
        public IActionResult OnPost(int id, int quantity)
        {
            if (quantity < 1) quantity = 1;

            var p = _db.Products.FirstOrDefault(x => x.Id == id);
            if (p == null) return NotFound();
            if (quantity > p.Stock) quantity = p.Stock;

            var cart = HttpContext.Session.GetObject<List<CartItemVm>>("CART") ?? new();

            var item = cart.FirstOrDefault(x => x.ProductId == p.Id);
            if (item == null)
            {
                cart.Add(new CartItemVm
                {
                    ProductId = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    Quantity = quantity
                });
            }
            else
            {
                item.Quantity += quantity;
                if (item.Quantity > p.Stock) item.Quantity = p.Stock;
            }

            HttpContext.Session.SetObject("CART", cart);
            return RedirectToPage(new { id });
        }

    }
}

