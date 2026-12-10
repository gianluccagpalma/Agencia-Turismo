using AgenciaTurismo.Web.Models;
using AgenciaTurismo.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Web.Pages;

[Authorize]
public class CreateClienteModel : PageModel
{
    private readonly AgenciaService _agenciaService;

    [BindProperty]
    public Cliente Cliente { get; set; } = new Cliente();

    public CreateClienteModel(AgenciaService agenciaService)
    {
        _agenciaService = agenciaService;
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
            return Page();

        var cliente = new Cliente { Nome = Cliente.Nome.Trim(), Email = Cliente.Email.Trim() };
        if (cliente.Nome.Length < 3)
        {
            ModelState.AddModelError("Cliente.Nome", "O nome deve ter pelo menos 3 caracteres.");
            return Page();
        }

        if (!_agenciaService.CadastrarCliente(cliente))
        {
            ModelState.AddModelError("Cliente.Email", "Já existe um cliente com esse e-mail.");
            return Page();
        }

        TempData["Mensagem"] = $"Cliente {cliente.Nome} cadastrado.";
        TempData["MensagemTipo"] = "success";
        TempData["EmailCliente"] = cliente.Email;
        return RedirectToPage("/CreateReserva");
    }
}
