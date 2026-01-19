using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Sklep_Internetowy_Adrian.Data;
using Sklep_Internetowy_Adrian.Models;

namespace Sklep_Internetowy_Adrian.Pages.Admin.Categories
{
    public class DeleteModel : PageModel
    {
        private readonly ShopDbContext _db;
        public DeleteModel(ShopDbContext db) => _db = db;

        [BindProperty]
        public Category Category { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var cat = await _db.Categories.FindAsync(id);
            if (cat == null) return NotFound();
            Category = cat;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var cat = await _db.Categories.FindAsync(Category.Id);
            if (cat != null)
            {
                _db.Categories.Remove(cat);
                await _db.SaveChangesAsync();
            }
            return RedirectToPage("Index");
        }
    }
}
