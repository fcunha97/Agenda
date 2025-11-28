# AgendaApi (ASP.NET Core Web API) - ADO.NET (MySQL)

**Descrição**
API simples de agendamento (foco: Clientes) usando ADO.NET com MySql.Data - sem Entity Framework.

**Como usar**
1. Atualize a connection string em `appsettings.json`.
2. Crie o banco executando `sql/create_tables.sql`.
3. No terminal, execute:
   ```bash
   dotnet restore
   dotnet build
   dotnet run
   ```
4. A API estará disponível em `https://localhost:5001` (ou porta mostrada).

**Endpoints**
- GET /api/clientes
- GET /api/clientes/{id}
- POST /api/clientes
- PUT /api/clientes/{id}
- DELETE /api/clientes/{id}

**Conteúdo**
- Controllers/ClienteController.cs
- Repositories/ClienteRepository.cs
- Entities/Cliente.cs
- sql/create_tables.sql
