using AgenciaTurismo.Web.Data;
using AgenciaTurismo.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Web.Services;

public class AgenciaService
{
    private readonly AgenciaTurismoContext _context;
    private readonly RegistroOperacoes _registro;

    public AgenciaService(AgenciaTurismoContext context, RegistroOperacoes registro)
    {
        _context = context;
        _registro = registro;
    }

    public Cliente? BuscarCliente(string email)
    {
        return _context.Clientes.FirstOrDefault(c => c.Email == email.Trim());
    }

    public bool CadastrarCliente(Cliente cliente)
    {
        using var transacao = _context.Database.BeginTransaction();
        if (BuscarCliente(cliente.Email) != null)
            return false;

        _context.Clientes.Add(cliente);
        _context.SaveChanges();
        transacao.Commit();
        return true;
    }

    public List<CidadeDestino> ListarCidades()
    {
        return _context.Cidades.Include(c => c.PaisDestino).OrderBy(c => c.Nome).ToList();
    }

    public List<PacoteTuristico> ListarPacotes()
    {
        return _context.Pacotes.Include(p => p.Reservas).OrderBy(p => p.DataInicio).ToList();
    }

    public bool CadastrarPacote(PacoteTuristico pacote, List<int> cidades)
    {
        using var transacao = _context.Database.BeginTransaction();
        pacote.Destinos = _context.Cidades.Where(c => cidades.Contains(c.Id)).ToList();
        if (pacote.Destinos.Count == 0 || pacote.Destinos.Count != cidades.Distinct().Count())
            return false;

        _context.Pacotes.Add(pacote);
        _context.SaveChanges();
        transacao.Commit();
        return true;
    }

    public PacoteTuristico? BuscarPacote(int id)
    {
        // Mostra também os destinos que já faziam parte do pacote antes da exclusão.
        return _context.Pacotes.IgnoreQueryFilters()
            .Include(p => p.Destinos).ThenInclude(c => c.PaisDestino)
            .Include(p => p.Reservas).ThenInclude(r => r.Cliente)
            .FirstOrDefault(p => p.Id == id);
    }

    public bool Reservar(Cliente cliente, int pacoteId, int quantidadeDiarias, out string mensagem)
    {
        // Consulta e salva na mesma transação para não vender a última vaga duas vezes.
        using var transacao = _context.Database.BeginTransaction();
        var pacote = _context.Pacotes.Include(p => p.Reservas).FirstOrDefault(p => p.Id == pacoteId);
        if (pacote == null)
        {
            mensagem = "O pacote selecionado não foi encontrado.";
            return false;
        }

        Reserva reserva = new Reserva
        {
            ClienteId = cliente.Id,
            Cliente = cliente,
            PacoteTuristicoId = pacote.Id,
            PacoteTuristico = pacote,
            QuantidadeDiarias = quantidadeDiarias,
            ValorTotal = PrecosPacote.CalcularTotal(quantidadeDiarias, (int)(pacote.Preco * 100m))
        };

        string? alerta = null;
        reserva.CapacityReached += aviso => alerta = aviso;
        bool confirmou = reserva.TentarConfirmar(out mensagem);
        if (confirmou)
        {
            _context.Reservas.Add(reserva);
            _context.SaveChanges();
        }
        transacao.Commit();

        if (alerta != null)
            _registro.Registrar(alerta);
        _registro.Registrar(mensagem);
        return confirmou;
    }
}
