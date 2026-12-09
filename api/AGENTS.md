# Backend .NET do Queimados FC

## Stack

- .NET 10, ASP.NET Core, EF Core e PostgreSQL com Npgsql.
- Namespaces começam com `Qfc.`.
- APIs usam Minimal APIs e expõem apenas health checks fora de desenvolvimento.
- OpenAPI é registrado e mapeado somente em `Development`.

## Comandos

```powershell
dotnet restore api/Qfc.sln
dotnet build api/Qfc.sln
dotnet test api/Qfc.sln
```

## Regras

- Cada domínio mantém exclusivamente seu próprio `DbContext` e banco.
- Segredos entram por variáveis de ambiente; `appsettings.json` não contém credenciais.
- Não implementar negócio nesta etapa.
