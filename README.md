# Atendimento — API

Backend em **.NET 6** para um pequeno sistema de triagem/atendimento ambulatorial, com cadastro de pacientes, registros de triagem e atendimentos associados. Consumido pelo frontend em [atendimento-frontend](https://github.com/gustavograciano/atendimento-frontend).

![.NET](https://img.shields.io/badge/.NET-6.0-512BD4?logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-6-512BD4?logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![Swagger](https://img.shields.io/badge/docs-Swagger-85EA2D?logo=swagger&logoColor=black)

## Stack

- **.NET 6** · ASP.NET Core Web API
- **Entity Framework Core 6** · SQL Server · migrations versionadas em `Migrations/`
- **Swagger / OpenAPI** (`Swashbuckle.AspNetCore`)
- **CORS** aberto (`AllowAnyOrigin`) — habilitado para consumo pelo frontend em dev

## Domínio

| Entidade | Papel |
|---|---|
| `Paciente` | Cadastro básico (nome, CPF, contato) |
| `Triagem` | Classificação de risco + queixa principal |
| `Atendimento` | Registro do atendimento, referenciando paciente e triagem |

## Endpoints

Documentação completa via Swagger em `https://localhost:<porta>/swagger`.

## Como rodar

```bash
dotnet restore
dotnet ef database update
dotnet run
```

Connection string em `appsettings.json` (por padrão `(localdb)\MSSQLLocalDB`). Para outro SQL Server, sobrescrever via variável de ambiente:

```bash
export ConnectionStrings__DefaultConnection="Server=...;Database=AtendimentoDB;User Id=...;Password=...;TrustServerCertificate=True"
```

## Status

Projeto de estudo para API CRUD com EF Core + frontend React consumidor separado. Base para evoluir com autenticação, validações de negócio e testes.
