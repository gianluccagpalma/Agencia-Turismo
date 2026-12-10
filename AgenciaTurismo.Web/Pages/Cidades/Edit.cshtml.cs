using AgenciaTurismo.Web.Data;
using AgenciaTurismo.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Web.Pages_Cidades;

[Authorize]
public class EditModel : PageModel
{
    private readonly AgenciaTurismoContext _context;
    public EditModel(AgenciaTurismoContext context) { _context = context; }

    [BindProperty]
    public CidadeDestino CidadeDestino { get; set; } = new CidadeDestino();

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        var cidade = await _context.Cidades.FirstOrDefaultAsync(c => c.Id == id);
        if (cidade == null) return NotFound();
        CidadeDestino = cidade;
        ViewData["PaisDestinoId"] = new SelectList(_context.Paises, "Id", "Nome");
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        CidadeDestino.Nome = CidadeDestino.Nome?.Trim() ?? "";
        if (CidadeDestino.Nome.Length < 2)
            ModelState.AddModelError("CidadeDestino.Nome", "Informe pelo menos 2 caracteres.");
        if (!await _context.Paises.AnyAsync(p => p.Id == CidadeDestino.PaisDestinoId))
            ModelState.AddModelError("CidadeDestino.PaisDestinoId", "Selecione um país válido.");

        if (!ModelState.IsValid)
        {
            ViewData["PaisDestinoId"] = new SelectList(_context.Paises, "Id", "Nome");
            return Page();
        }

        var cidade = await _context.Cidades.FirstOrDefaultAsync(c => c.Id == CidadeDestino.Id);
        if (cidade == null) return NotFound();
        cidade.Nome = CidadeDestino.Nome;
        cidade.PaisDestinoId = CidadeDestino.PaisDestinoId;
        await _context.SaveChangesAsync();
        TempData["Mensagem"] = "Cidade atualizada com sucesso.";
        TempData["MensagemTipo"] = "success";
        return RedirectToPage("./Index");
    }
}
