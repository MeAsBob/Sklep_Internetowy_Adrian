using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Sklep_Internetowy_Adrian.Data;
using Sklep_Internetowy_Adrian.Models;

namespace Sklep_Internetowy_Adrian.Pages.Admin.Products
{
    public class EditModel : PageModel
    {
        private readonly ShopDbContext _db;
        public EditModel(ShopDbContext db) => _db = db;

        [BindProperty]
        public Product Product { get; set; } = new();

        public SelectList CategoryOptions { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var p = await _db.Products.FindAsync(id);
            if (p == null) return NotFound();

            Product = p;
            await LoadCategoriesAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync();
                return Page();
            }

            _db.Attach(Product).State = EntityState.Modified;
            await _db.SaveChangesAsync();
            return RedirectToPage("Index");
        }

        private async Task LoadCategoriesAsync()
        {
            var categories = await _db.Categories
                .OrderBy(c => c.Name)
                .ToListAsync();

            CategoryOptions = new SelectList(categories, "Id", "Name");
        }
    }
}
