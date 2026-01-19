using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Sklep_Internetowy_Adrian.Data;
using Sklep_Internetowy_Adrian.Models;

namespace Sklep_Internetowy_Adrian.Pages.Products
{
    public class IndexModel : PageModel
    {
        private readonly ShopDbContext _db;
        public IndexModel(ShopDbContext db) => _db = db;

        public List<Product> Products { get; set; } = new();
        public SelectList CategoryOptions { get; set; } = default!;

        [BindProperty(SupportsGet = true)]
        public string? Q { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? CategoryId { get; set; }

        public async Task OnGetAsync()
        {
            var categories = await _db.Categories
                .OrderBy(c => c.Name)
                .ToListAsync();

            CategoryOptions = new SelectList(categories, "Id", "Name", CategoryId);

            IQueryable<Product> query = _db.Products.Include(p => p.Category);

            if (!string.IsNullOrWhiteSpace(Q))
                query = query.Where(p => p.Name.Contains(Q));

            if (CategoryId.HasValue)
                query = query.Where(p => p.CategoryId == CategoryId.Value);

            Products = await query
                .OrderBy(p => p.Name)
                .ToListAsync();
        }
    }
}
