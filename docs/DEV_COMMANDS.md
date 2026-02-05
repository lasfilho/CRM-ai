# Comandos de Desenvolvimento

## Backend (ASP.NET Core)

### Pré-requisitos
- .NET 9.0 SDK
- EF Core CLI: `dotnet tool install --global dotnet-ef`

### Comandos Principais

```bash
# Navegar para pasta do backend
cd backend

# Restaurar pacotes
dotnet restore

# Compilar
dotnet build

# Rodar API (modo desenvolvimento)
dotnet run

# Rodar API em modo watch (hot reload)
dotnet watch run
```

### Banco de Dados (EF Core)

```bash
# Aplicar migrations
dotnet ef database update

# Criar nova migration
dotnet ef migrations add NomeDaMigration --output-dir Infrastructure/Data/Migrations

# Reverter última migration
dotnet ef migrations remove

# Ver migrations pendentes
dotnet ef migrations list
```

### Health Check

Após rodar a API, verificar saúde:
- **Endpoint:** `GET /health`
- **Retorno esperado:** `Healthy`

### Endpoints Disponíveis

| Endpoint    | Método | Descrição              |
|-------------|--------|------------------------|
| `/`         | GET    | Info da API            |
| `/health`   | GET    | Health check           |
| `/openapi/v1.json` | GET | OpenAPI spec (dev) |

### URLs Padrão

- **HTTP:** http://localhost:5000
- **HTTPS:** https://localhost:5001

### Variáveis de Ambiente

| Variável | Descrição | Padrão |
|----------|-----------|--------|
| `ASPNETCORE_ENVIRONMENT` | Ambiente (Development/Production) | Development |
| `ConnectionStrings__DefaultConnection` | String de conexão SQLite | `Data Source=crm_dev.db` |

---

## Frontend (React + Vite)

```bash
# Navegar para pasta do frontend
cd frontend/CRM-ai

# Instalar dependências
npm install

# Rodar em modo desenvolvimento
npm run dev

# Build para produção
npm run build

# Lint
npm run lint
```
