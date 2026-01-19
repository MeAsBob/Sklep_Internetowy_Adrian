using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Sklep_Internetowy_Adrian.Data;
using Sklep_Internetowy_Adrian.Models;

namespace Sklep_Internetowy_Adrian.Pages.Admin.Products
{
    public class IndexModel : PageModel
    {
        private readonly ShopDbContext _db;
        public IndexModel(ShopDbContext db) => _db = db;

        public List<Product> Products { get; set; } = new();

        public async Task OnGetAsync()
        {
            Products = await _db.Products
                .Include(p => p.Category)
                .OrderBy(p => p.Name)
                .ToListAsync();
        }
    }
}
