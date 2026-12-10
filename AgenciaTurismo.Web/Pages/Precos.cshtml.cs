using System.ComponentModel.DataAnnotations;
using AgenciaTurismo.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Web.Pages;

public class PrecosModel : PageModel
{

    [BindProperty, Range(0.01, 99999.99, ErrorMessage = "Informe uma diária entre R$ 0,01 e R$ 99.999,99.")]
    public decimal Diaria { get; set; }

    [BindProperty, Range(1, int.MaxValue, ErrorMessage = "Informe pelo menos uma diária.")]
    public int Dias { get; set; }

    public decimal? DiariaComDesconto { get; private set; }
    public decimal TotalReserva { get; private set; }

    public void OnGet()
    {
        Diaria = 200.50m;
        Dias = 3;
    }

    public void OnPostCalcular()
    {
        if (Diaria != Math.Round(Diaria, 2))
            ModelState.AddModelError(nameof(Diaria), "Use até duas casas decimais.");

        if (!ModelState.IsValid)
            return;

        CalculateDelegate aplicarDesconto = PrecosPacote.DescontarDezPorCento;
        DiariaComDesconto = aplicarDesconto(Diaria);

        int diariaEmCentavos = (int)(Diaria * 100m);
        TotalReserva = PrecosPacote.CalcularTotal(Dias, diariaEmCentavos);
    }
}
