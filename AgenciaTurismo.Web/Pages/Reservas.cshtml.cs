using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Web.Pages;

public class ReservasModel : PageModel
{
    public IActionResult OnGet()
    {
        return RedirectToPage("/CreateReserva");
    }
}
