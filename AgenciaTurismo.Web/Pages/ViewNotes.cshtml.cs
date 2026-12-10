using System.ComponentModel.DataAnnotations;
using AgenciaTurismo.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Web.Pages;

[Authorize]
public class ViewNotesModel : PageModel
{
    private readonly NotaService _notaService;
    public List<string> Arquivos => _notaService.ListarNotas();
    public string? ArquivoSelecionado { get; private set; }
    public string? Conteudo { get; private set; }

    [BindProperty, Required(ErrorMessage = "Escreva uma anotação antes de salvar.")]
    public string Texto { get; set; } = "";

    public ViewNotesModel(NotaService notaService)
    {
        _notaService = notaService;
    }

    public IActionResult OnGet(string? arquivo)
    {
        if (arquivo == null)
            return Page();

        Conteudo = _notaService.LerNota(arquivo);
        if (Conteudo == null)
            return NotFound();

        ArquivoSelecionado = arquivo;
        return Page();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
            return Page();

        try
        {
            string nome = _notaService.SalvarNota(Texto);
            return RedirectToPage(new { arquivo = nome });
        }
        catch (IOException)
        {
            ModelState.AddModelError(nameof(Texto), "Não foi possível salvar a nota. Tente novamente.");
            return Page();
        }
    }
}
