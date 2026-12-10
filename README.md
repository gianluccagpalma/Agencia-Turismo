# Agência de Turismo

Aplicação web acadêmica para administrar destinos, pacotes turísticos, clientes e reservas. Desenvolvida com ASP.NET Core Razor Pages, Entity Framework Core e SQLite.

## Funcionalidades
- Cadastro de clientes e cidades de destino
- Criação e consulta de pacotes turísticos
- Registro de reservas e cálculo de valores
- Exclusão lógica de cidades
- Autenticação por cookie
- Registro de operações e anotações da agência
- Persistência local com SQLite e migrations do Entity Framework Core

## Tecnologias
C# · .NET 10 · ASP.NET Core Razor Pages · Entity Framework Core · SQLite

## Executar
Requer .NET 10 SDK. Abra `AgenciaTurismo.slnx` no Visual Studio com a carga de trabalho ASP.NET, restaure os pacotes NuGet e execute com Ctrl+F5. Pelo terminal:

```sh
dotnet run --project AgenciaTurismo.Web
```

As migrations são aplicadas ao iniciar. A conexão SQLite está configurada em `AgenciaTurismo.Web/appsettings.json`. Defina as credenciais de demonstração localmente como variáveis de ambiente `DemoCredentials__Username` e `DemoCredentials__Password`; a aplicação recusa o login enquanto elas não estiverem configuradas. Não há credenciais padrão no repositório.

## Observações
Projeto acadêmico de demonstração; utilize dados fictícios. O banco SQLite é local e não deve ser usado em produção sem configuração e proteção adicionais.
