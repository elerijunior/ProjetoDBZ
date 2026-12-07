# ProjetoDBZ — API REST de Personagens

API REST desenvolvida em **.NET 10** com **ASP.NET Core**, **Entity Framework Core** e **PostgreSQL** para gerenciamento (CRUD) de personagens do universo Dragon Ball Z.

O projeto aplica separação de responsabilidades com interface de contrato (`IPersonagemService`), implementação de serviço (`PersonagemService`) e Injeção de Dependência no `Program.cs`.

---

## Tecnologias Utilizadas

- **.NET 10** (ASP.NET Core Web API)
- **Entity Framework Core 10**
- **Npgsql** (Provedor PostgreSQL para EF Core)
- **PostgreSQL**
- **Swagger / Swashbuckle**

---

## Estrutura do Projeto

```text
ProjetoDBZ/
├── Controllers/
│   └── PersonagensController.cs
├── Data/
│   └── AppDBContext.cs
├── Migrations/
├── Models/
│   └── Personagem.cs
├── Services/
│   ├── IPersonagemService.cs
│   └── PersonagemService.cs
├── appsettings.json
└── Program.cs
```
