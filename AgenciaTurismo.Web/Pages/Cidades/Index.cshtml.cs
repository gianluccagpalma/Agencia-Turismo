using AgenciaTurismo.Web.Data;
using AgenciaTurismo.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Web.Pages_Cidades;

[Authorize]
public class IndexModel : PageModel
{
    private readonly AgenciaTurismoContext _context;
    public IndexModel(AgenciaTurismoContext context) { _context = context; }
    public IList<CidadeDestino> CidadeDestino { get; set; } = new List<CidadeDestino>();

    public async Task OnGetAsync()
    {
        CidadeDestino = await _context.Cidades.Include(c => c.PaisDestino).OrderBy(c => c.Nome).ToListAsync();
    }
}
