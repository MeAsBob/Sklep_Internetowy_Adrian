using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Sklep_Internetowy_Adrian.Pages
{
    public class IndexModel : PageModel
    {
        public IActionResult OnGet()
        {
           return Redirect("/Products");
        }
    }
}
