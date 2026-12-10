using AgenciaTurismo.Web.Models;
using AgenciaTurismo.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Web.Pages;

[Authorize]
public class PacoteTuristicoDetailsModel : PageModel
{
    private readonly AgenciaService _agenciaService;
    public PacoteTuristico Pacote { get; private set; } = null!;

    public PacoteTuristicoDetailsModel(AgenciaService agenciaService)
    {
        _agenciaService = agenciaService;
    }

    public IActionResult OnGet(int id)
    {
        var pacote = _agenciaService.BuscarPacote(id);
        if (pacote == null)
            return NotFound();

        Pacote = pacote;
        return Page();
    }
}
