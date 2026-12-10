using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Web.Models;

public class PacoteTuristico
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome do pacote.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 100 caracteres.")]
    public string Titulo { get; set; } = "";

    [DataType(DataType.Date)]
    public DateOnly DataInicio { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Informe pelo menos uma vaga.")]
    public int CapacidadeMaxima { get; set; }

    [Range(0.01, 99999.99, ErrorMessage = "Informe um preço válido para a diária.")]
    public decimal Preco { get; set; }

    public List<CidadeDestino> Destinos { get; set; } = new List<CidadeDestino>();
    public List<Reserva> Reservas { get; set; } = new List<Reserva>();

    public int VagasDisponiveis => CapacidadeMaxima - Reservas.Count;
}
