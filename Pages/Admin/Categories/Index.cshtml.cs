using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Sklep_Internetowy_Adrian.Data;
using Sklep_Internetowy_Adrian.Models;

namespace Sklep_Internetowy_Adrian.Pages.Admin.Categories
{
    public class IndexModel : PageModel
    {
        private readonly ShopDbContext _db;
        public IndexModel(ShopDbContext db) => _db = db;

        public List<Category> Categories { get; set; } = new();

        public async Task OnGetAsync()
        {
            Categories = await _db.Categories
                .OrderBy(c => c.Name)
                .ToListAsync();
        }
    }
}
