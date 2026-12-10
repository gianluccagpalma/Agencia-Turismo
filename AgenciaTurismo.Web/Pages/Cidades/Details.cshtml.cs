using AgenciaTurismo.Web.Data;
using AgenciaTurismo.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Web.Pages_Cidades;

[Authorize]
public class DetailsModel : PageModel
{
    private readonly AgenciaTurismoContext _context;
    public DetailsModel(AgenciaTurismoContext context) { _context = context; }
    public CidadeDestino CidadeDestino { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        var cidade = await _context.Cidades.Include(c => c.PaisDestino).FirstOrDefaultAsync(c => c.Id == id);
        if (cidade == null) return NotFound();
        CidadeDestino = cidade;
        return Page();
    }
}
