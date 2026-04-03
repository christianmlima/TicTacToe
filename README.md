# TicTacToe

Jogo da velha multiplayer em tempo real com backend .NET 10 e frontend React.

## Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Node.js 18+](https://nodejs.org/) e npm
- [Docker](https://www.docker.com/) (para o PostgreSQL)

## Rodando localmente

### 1. Banco de dados (PostgreSQL via Docker)

```bash
docker run -d \
  --name tictactoe_db \
  -e POSTGRES_USER=postgres \
  -e POSTGRES_PASSWORD=postgres \
  -e POSTGRES_DB=tictactoe \
  -p 5433:5432 \
  postgres:16
```

### 2. Backend

```bash
# Aplicar migrations
cd src/TicTacToe.Infrastructure
dotnet ef migrations add Initial --startup-project ../TicTacToe.API
dotnet ef database update --startup-project ../TicTacToe.API

# Rodar a API
cd ../TicTacToe.API
dotnet run
```

A API sobe em `http://localhost:5077`.
Documentação interativa (Scalar): `http://localhost:5077/scalar/v1`

### 3. Frontend

```bash
cd frontend
cp .env.example .env   # ajuste se necessário
npm install
npm run dev
```

O app abre em `http://localhost:5173`.

---

## Configuração

### Frontend — `frontend/.env`

| Variável | Padrão | Descrição |
|---|---|---|
| `VITE_BACKEND_URL` | `http://localhost:5077` | URL base da API |
| `VITE_PORT` | `5173` | Porta do servidor Vite |

O Vite faz proxy das rotas `/api` e `/hubs` para a URL do backend, então o frontend nunca acessa o backend diretamente.

### Backend — `appsettings.Development.json`

No .NET, o equivalente ao `.env` é o `appsettings.Development.json`, que sobrescreve o `appsettings.json` em ambiente de desenvolvimento.

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5433;Database=tictactoe;Username=postgres;Password=postgres"
  },
  "AllowedOrigins": [ "http://localhost:5173" ]
}
```

Você também pode sobrescrever qualquer chave via variável de ambiente usando `__` como separador:

```bash
ConnectionStrings__DefaultConnection="Host=prod-db;Database=tictactoe;..."
AllowedOrigins__0="https://meuapp.com"
```

---

## Rodando os testes

```bash
dotnet test
```

---

## Stack

| Camada | Tecnologia |
|---|---|
| API | .NET 10 Minimal API |
| ORM | Entity Framework Core 10 + Npgsql |
| Tempo real | SignalR |
| Banco | PostgreSQL 16 |
| Frontend | React + Vite + TypeScript |
| HTTP client | Axios |
| Gráficos | Recharts |
