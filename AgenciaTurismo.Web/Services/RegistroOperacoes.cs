namespace AgenciaTurismo.Web.Services;

public class RegistroOperacoes
{
    private readonly string pastaLogs;
    private readonly List<string> recentes = new List<string>();

    public RegistroOperacoes(IWebHostEnvironment ambiente)
    {
        pastaLogs = Path.Combine(ambiente.ContentRootPath, "App_Data");
    }

    public void Registrar(string mensagem)
    {
        Action<string> gravar = LogToConsole;
        gravar += LogToFile;
        gravar += LogToMemory;

        lock (recentes)
        {
            gravar($"[{DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss zzz}] {mensagem}");
        }
    }

    public string[] LerRecentes()
    {
        lock (recentes)
        {
            return recentes.ToArray();
        }
    }

    private static void LogToConsole(string linha)
    {
        Console.WriteLine(linha);
    }

    private void LogToFile(string linha)
    {
        try
        {
            Directory.CreateDirectory(pastaLogs);
            File.AppendAllText(Path.Combine(pastaLogs, "operacoes.log"), linha + Environment.NewLine);
        }
        catch (Exception erro) when (erro is IOException or UnauthorizedAccessException)
        {
            // Uma falha no arquivo ainda permite que o próximo destino receba a mensagem.
            Console.Error.WriteLine($"Falha ao gravar operacoes.log: {erro.Message}");
        }
    }

    private void LogToMemory(string linha)
    {
        recentes.Insert(0, linha);
        if (recentes.Count > 20)
            recentes.RemoveAt(20);
    }
}
