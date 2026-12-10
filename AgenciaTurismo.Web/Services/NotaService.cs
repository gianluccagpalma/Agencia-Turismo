namespace AgenciaTurismo.Web.Services;

public class NotaService
{
    private readonly DirectoryInfo _pasta;

    public NotaService(IWebHostEnvironment ambiente)
    {
        _pasta = Directory.CreateDirectory(Path.Combine(ambiente.WebRootPath, "files"));
    }

    public List<string> ListarNotas()
    {
        return _pasta.GetFiles("*.txt")
            .Where(arquivo => arquivo.LinkTarget == null)
            .OrderByDescending(arquivo => arquivo.LastWriteTimeUtc)
            .Select(arquivo => arquivo.Name).ToList();
    }

    public string SalvarNota(string texto)
    {
        string nome = $"nota-{Guid.NewGuid():N}.txt";
        string caminho = Path.Combine(_pasta.FullName, nome);
        string temporario = caminho + ".tmp";
        try
        {
            File.WriteAllText(temporario, texto);
            File.Move(temporario, caminho);
        }
        finally
        {
            File.Delete(temporario);
        }
        return nome;
    }

    public string? LerNota(string nome)
    {
        if (!ListarNotas().Contains(nome))
            return null;

        return File.ReadAllText(Path.Combine(_pasta.FullName, nome));
    }
}
