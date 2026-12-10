using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Web.Models;

public class CidadeDestino
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome da cidade.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 100 caracteres.")]
    [Display(Name = "Cidade")]
    public string Nome { get; set; } = "";

    [Display(Name = "País")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecione um país.")]
    public int PaisDestinoId { get; set; }

    public PaisDestino? PaisDestino { get; set; }
    public List<PacoteTuristico> Pacotes { get; set; } = new List<PacoteTuristico>();
    public bool IsDeleted { get; set; }
}
