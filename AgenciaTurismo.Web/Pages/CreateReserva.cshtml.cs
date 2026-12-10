using System.ComponentModel.DataAnnotations;
using AgenciaTurismo.Web.Models;
using AgenciaTurismo.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Web.Pages;

[Authorize]
public class CreateReservaModel : PageModel
{
    private readonly AgenciaService _agenciaService;
    private readonly RegistroOperacoes _registro;

    [BindProperty, Required(ErrorMessage = "Informe o e-mail do cliente.")]
    [MinLength(3, ErrorMessage = "O e-mail deve ter pelo menos 3 caracteres.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    public string EmailCliente { get; set; } = "";

    [BindProperty, Required(ErrorMessage = "Escolha um pacote.")]
    public int? PacoteId { get; set; }

    [BindProperty, Range(1, int.MaxValue, ErrorMessage = "Informe pelo menos uma diária.")]
    public int QuantidadeDiarias { get; set; }

    public List<PacoteTuristico> Pacotes => _agenciaService.ListarPacotes();
    public string[] Operacoes => _registro.LerRecentes();

    public CreateReservaModel(AgenciaService agenciaService, RegistroOperacoes registro)
    {
        _agenciaService = agenciaService;
        _registro = registro;
    }

    public void OnGet(int? pacoteId)
    {
        PacoteId = pacoteId;
        QuantidadeDiarias = 1;
        if (TempData["EmailCliente"] is string email)
            EmailCliente = email;
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid || PacoteId == null)
            return Page();

        Cliente? cliente = _agenciaService.BuscarCliente(EmailCliente);
        if (cliente == null)
        {
            ModelState.AddModelError(nameof(EmailCliente), "Cadastre um cliente com esse e-mail primeiro.");
            return Page();
        }

        bool confirmou = _agenciaService.Reservar(cliente, PacoteId.Value, QuantidadeDiarias, out string mensagem);
        if (!confirmou)
        {
            ModelState.AddModelError(string.Empty, mensagem);
            return Page();
        }

        TempData["Mensagem"] = mensagem;
        TempData["MensagemTipo"] = "success";
        return RedirectToPage("/PacoteTuristicoDetails", new { id = PacoteId });
    }
}
