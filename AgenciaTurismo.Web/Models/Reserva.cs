namespace AgenciaTurismo.Web.Models;

public class Reserva
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;
    public int PacoteTuristicoId { get; set; }
    public PacoteTuristico PacoteTuristico { get; set; } = null!;
    public DateTime DataReserva { get; set; }
    public int? QuantidadeDiarias { get; set; }
    public decimal? ValorTotal { get; set; }

    public event Action<string>? CapacityReached;

    public bool TentarConfirmar(out string mensagem)
    {
        PacoteTuristico pacote = PacoteTuristico;
        if (pacote.DataInicio <= DateOnly.FromDateTime(DateTime.Today))
        {
            mensagem = "Reserva recusada. Escolha um pacote com data futura.";
            return false;
        }

        if (pacote.Reservas.Any(r => r.ClienteId == ClienteId))
        {
            mensagem = $"Reserva recusada. {Cliente.Nome} já tem uma reserva para este pacote nesta data.";
            return false;
        }

        // Verifica se ainda existe vaga antes de incluir a reserva.
        if (pacote.VagasDisponiveis <= 0)
        {
            CapacityReached?.Invoke($"Limite de vagas excedido na tentativa de {Cliente.Nome} para {pacote.Titulo}.");
            mensagem = $"Reserva recusada para {Cliente.Nome}. O pacote está lotado.";
            return false;
        }

        DataReserva = DateTime.Now;
        pacote.Reservas.Add(this);
        if (pacote.VagasDisponiveis == 0)
            CapacityReached?.Invoke($"Última vaga preenchida em {pacote.Titulo}.");

        mensagem = $"Reserva confirmada para {Cliente.Nome} em {pacote.Titulo}.";
        return true;
    }
}
