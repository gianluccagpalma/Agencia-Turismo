using AgenciaTurismo.Web.Data;
using AgenciaTurismo.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Web.Pages_Cidades;

[Authorize]
public class CreateModel : PageModel
{
    private readonly AgenciaTurismoContext _context;
    public CreateModel(AgenciaTurismoContext context) { _context = context; }

    [BindProperty]
    public CidadeDestino CidadeDestino { get; set; } = new CidadeDestino();

    public void OnGet()
    {
        ViewData["PaisDestinoId"] = new SelectList(_context.Paises, "Id", "Nome");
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

        var cidade = new CidadeDestino { Nome = CidadeDestino.Nome, PaisDestinoId = CidadeDestino.PaisDestinoId };
        _context.Cidades.Add(cidade);
        await _context.SaveChangesAsync();
        TempData["Mensagem"] = "Cidade cadastrada com sucesso.";
        TempData["MensagemTipo"] = "success";
        return RedirectToPage("./Index");
    }
}
