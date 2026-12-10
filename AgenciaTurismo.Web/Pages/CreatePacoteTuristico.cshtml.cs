using System.ComponentModel.DataAnnotations;
using AgenciaTurismo.Web.Models;
using AgenciaTurismo.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Web.Pages;

[Authorize]
public class CreatePacoteTuristicoModel : PageModel
{
    private readonly AgenciaService _agenciaService;

    [BindProperty, Required(ErrorMessage = "Informe o nome do pacote.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 100 caracteres.")]
    public string Nome { get; set; } = "";

    [BindProperty, Required(ErrorMessage = "Informe a data de saída.")]
    [DataType(DataType.Date)]
    public DateOnly? DataInicio { get; set; }

    [BindProperty, Range(1, int.MaxValue, ErrorMessage = "A capacidade deve ser de pelo menos uma pessoa.")]
    public int CapacidadeMaxima { get; set; }

    [BindProperty, Range(0.01, 21474836.47, ErrorMessage = "Informe o valor da diária.")]
    public decimal Preco { get; set; }

    [BindProperty]
    public List<int> CidadesSelecionadas { get; set; } = new List<int>();

    public List<CidadeDestino> Cidades => _agenciaService.ListarCidades();
    public List<PacoteTuristico> Pacotes => _agenciaService.ListarPacotes();

    public CreatePacoteTuristicoModel(AgenciaService agenciaService)
    {
        _agenciaService = agenciaService;
    }

    public void OnGet()
    {
        CapacidadeMaxima = 1;
    }

    public IActionResult OnPost()
    {
        if (DataInicio <= DateOnly.FromDateTime(DateTime.Today))
            ModelState.AddModelError(nameof(DataInicio), "Escolha uma data de saída futura.");
        if (Preco != Math.Round(Preco, 2))
            ModelState.AddModelError(nameof(Preco), "Use até duas casas decimais.");
        if (Nome != null && Nome.Length >= 3 && Nome.Trim().Length < 3)
            ModelState.AddModelError(nameof(Nome), "O nome deve ter pelo menos 3 caracteres.");
        if (!ModelState.IsValid || DataInicio == null)
            return Page();

        PacoteTuristico pacote = new PacoteTuristico
        {
            Titulo = Nome!.Trim(),
            DataInicio = DataInicio.Value,
            CapacidadeMaxima = CapacidadeMaxima,
            Preco = Preco
        };

        if (!_agenciaService.CadastrarPacote(pacote, CidadesSelecionadas))
        {
            ModelState.AddModelError(nameof(CidadesSelecionadas), "Escolha pelo menos uma cidade disponível.");
            return Page();
        }

        TempData["Mensagem"] = "Pacote cadastrado.";
        TempData["MensagemTipo"] = "success";
        return RedirectToPage("/PacoteTuristicoDetails", new { id = pacote.Id });
    }
}
