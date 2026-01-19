using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Sklep_Internetowy_Adrian.Pages.Cart
{
    public class SuccessModel : PageModel
    {
        public int OrderId { get; set; }

        public IActionResult OnGet(int id)
        {
            OrderId = id;
            return Page();
        }
    }
}
