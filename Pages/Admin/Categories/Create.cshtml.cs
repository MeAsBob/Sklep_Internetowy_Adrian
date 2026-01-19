using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Sklep_Internetowy_Adrian.Data;
using Sklep_Internetowy_Adrian.Models;

namespace Sklep_Internetowy_Adrian.Pages.Admin.Categories
{
    public class CreateModel : PageModel
    {
        private readonly ShopDbContext _db;
        public CreateModel(ShopDbContext db) => _db = db;

        [BindProperty]
        public Category Category { get; set; } = new();

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            _db.Categories.Add(Category);
            await _db.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
