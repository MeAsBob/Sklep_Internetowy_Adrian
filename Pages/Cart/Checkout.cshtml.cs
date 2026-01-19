using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Sklep_Internetowy_Adrian.Data;
using Sklep_Internetowy_Adrian.Helpers;
using Sklep_Internetowy_Adrian.Models;

namespace Sklep_Internetowy_Adrian.Pages.Cart
{
    public class CheckoutModel : PageModel
    {
        private const string CartKey = "CART";
        private readonly ShopDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public CheckoutModel(ShopDbContext db, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public List<CartItemVm> Items { get; set; } = new();
        public decimal Total => Items.Sum(x => x.Price * x.Quantity);

        [BindProperty]
        public Order Order { get; set; } = new();

        public async Task OnGetAsync()
        {
            Items = HttpContext.Session.GetObject<List<CartItemVm>>(CartKey) ?? new();
            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                Order.CustomerName = User.Identity?.Name ?? "";
                Order.Email = user?.Email ?? "";
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Items = HttpContext.Session.GetObject<List<CartItemVm>>(CartKey) ?? new();
            if (Items.Count == 0)
            {
                ModelState.AddModelError("", "Koszyk jest pusty.");
                return Page();
            }

            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);

                Order.CustomerName = User.Identity?.Name ?? "";
                Order.Email = user?.Email ?? "";

                ModelState.Remove("Order.CustomerName");
                ModelState.Remove("Order.Email");
            }

            if (!ModelState.IsValid)
                return Page();
            foreach (var i in Items)
            {
                var p = await _db.Products.FirstOrDefaultAsync(x => x.Id == i.ProductId);
                if (p == null)
                {
                    ModelState.AddModelError("", $"Produkt nie istnieje: {i.ProductId}");
                    return Page();
                }
                if (p.Stock < i.Quantity)
                {
                    ModelState.AddModelError("", $"Brak wystarczającej ilości: {p.Name}");
                    return Page();
                }
            }

            Order.Total = Total;
            Order.Items = Items.Select(i => new OrderItem
            {
                ProductId = i.ProductId,
                Name = i.Name,
                UnitPrice = i.Price,
                Quantity = i.Quantity
            }).ToList();

            _db.Orders.Add(Order);
            foreach (var i in Items)
            {
                var p = await _db.Products.FirstAsync(x => x.Id == i.ProductId);
                p.Stock -= i.Quantity;
            }

            await _db.SaveChangesAsync();

            HttpContext.Session.Remove(CartKey);
            return RedirectToPage("/Cart/Success", new { id = Order.Id });
        }
    }
}
