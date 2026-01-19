using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Sklep_Internetowy_Adrian.Data;
using Sklep_Internetowy_Adrian.Models;

namespace Sklep_Internetowy_Adrian.Pages.Admin.Products
{
    public class DeleteModel : PageModel
    {
        private readonly ShopDbContext _db;
        public DeleteModel(ShopDbContext db) => _db = db;

        [BindProperty]
        public Product Product { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var p = await _db.Products.FindAsync(id);
            if (p == null) return NotFound();
            Product = p;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var p = await _db.Products.FindAsync(Product.Id);
            if (p != null)
            {
                _db.Products.Remove(p);
                await _db.SaveChangesAsync();
            }
            return RedirectToPage("Index");
        }
    }
}
