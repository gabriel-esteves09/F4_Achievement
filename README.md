# 🏆 F4_Achievement Worker

Serviço **Consumer** responsável por processar eventos de conquistas desbloqueadas recebidos via **RabbitMQ** usando **MassTransit**. Faz parte do projeto **Fase 4 - PosTech FIAP**.

---

## 📋 Sobre o Projeto

O **F4_Achievement** é o serviço **Consumer** da arquitetura de microsserviços. Ele:

- Consome mensagens de conquistas desbloqueadas do RabbitMQ
- Persiste as conquistas dos jogadores no banco de dados
- Atualiza o perfil do jogador com XP acumulado e total de conquistas

---

## 🏗️ Arquitetura

```
F4_Achievement/                  ← API (startup)
F4_Achievement.Application/      ← Interfaces, Services, Messages
F4_Achievement.Domain/           ← Entidades (PlayerAchievement, PlayerProfile)
F4_Achievement.Infra/            ← Repositórios, DbContext, Consumer
F4_Achievement.Tests/            ← Testes unitários (xUnit + Moq)
```

### Fluxo de Mensageria

```
F4_GameHub (Producer)
        ↓
RabbitMQ (exchange: Shared.Messages:AchievementUnlockedMessage)
        ↓
AchievementConsumer (MassTransit)
        ↓
AchievementProcessorService
        ↓
Salva PlayerAchievement + Atualiza PlayerProfile
```

---

## 🛠️ Tecnologias

| Tecnologia | Versão | Uso |
|---|---|---|
| .NET | 10 | Framework principal |
| ASP.NET Core | 10 | Web API |
| Entity Framework Core | 10 | ORM |
| PostgreSQL (Npgsql) | 10 | Banco de dados |
| MassTransit | 9.x | Abstração de mensageria |
| RabbitMQ | 3.x | Message broker |
| xUnit | - | Testes unitários |
| Moq | - | Mock para testes |
| FluentAssertions | - | Assertions para testes |

---

## 📦 Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [PostgreSQL](https://www.postgresql.org/)
- [RabbitMQ](https://www.rabbitmq.com/) (ou Docker)
- [Docker](https://www.docker.com/) (opcional)

---

## ⚙️ Configuração

### 1. Clone o repositório

```bash
git clone https://github.com/gabriel-esteves09/F4_Achievement.git
cd F4_Achievement
```

### 2. Configure o appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=f4_achievement;Username=postgres;Password=sua_senha"
  },
  "RabbitMQ": {
    "Host": "localhost",
    "Username": "guest",
    "Password": "guest"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

### 3. Suba o RabbitMQ via Docker

```bash
docker run -d \
  --name rabbitmq \
  -p 5672:5672 \
  -p 15672:15672 \
  rabbitmq:3-management
```

### 4. Execute as migrations

```bash
dotnet ef migrations add InitialCreate \
  --project F4_Achievement.Infra/F4_Achievement.Infra.csproj \
  --startup-project F4_Achievement/F4_Achievement.csproj

dotnet ef database update \
  --project F4_Achievement.Infra/F4_Achievement.Infra.csproj \
  --startup-project F4_Achievement/F4_Achievement.csproj
```

### 5. Execute o projeto

```bash
dotnet run --project F4_Achievement/F4_Achievement.csproj
```

---

## 🗄️ Banco de Dados

### Tabelas

**PlayerAchievements**
| Coluna | Tipo | Descrição |
|---|---|---|
| Id | UUID | Chave primária |
| UserId | UUID | ID do jogador |
| PlayerName | VARCHAR | Nome do jogador |
| AchievementId | UUID | ID da conquista |
| AchievementName | VARCHAR(100) | Nome da conquista |
| GameTitle | VARCHAR(100) | Nome do jogo |
| XpReward | INT | XP recebido |
| UnlockedAt | TIMESTAMP | Quando foi desbloqueada |
| ProcessedAt | TIMESTAMP | Quando foi processada |

**PlayerProfiles**
| Coluna | Tipo | Descrição |
|---|---|---|
| Id | UUID | Chave primária |
| UserId | UUID | ID do jogador (único) |
| PlayerName | VARCHAR | Nome do jogador |
| TotalXp | INT | XP total acumulado |
| TotalAchievements | INT | Total de conquistas |
| UpdatedAt | TIMESTAMP | Última atualização |

---

## 📨 Mensagem consumida do RabbitMQ

```json
{
  "userId": "guid-do-usuario",
  "playerName": "Nome do Jogador",
  "achievementId": "guid-da-conquista",
  "achievementName": "Sobrevivente",
  "gameTitle": "The Last of Us",
  "xpReward": 500,
  "unlockedAt": "2026-06-25T22:00:00Z"
}
```

### Processamento da mensagem

```
1. Recebe AchievementUnlockedMessage
2. Salva PlayerAchievement no banco
3. Busca PlayerProfile pelo UserId
   ├── Se não existe → cria novo perfil com XP e conquista
   └── Se existe → soma XP e incrementa total de conquistas
```

---

## 🔄 Consumer

O consumer é registrado automaticamente pelo MassTransit no `Program.cs`:

```csharp
builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<AchievementConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(builder.Configuration["RabbitMQ:Host"], "/", h =>
        {
            h.Username(builder.Configuration["RabbitMQ:Username"]!);
            h.Password(builder.Configuration["RabbitMQ:Password"]!);
        });

        cfg.ConfigureEndpoints(context);
    });
});
```

---

## 🧪 Testes

```bash
# Rodar todos os testes
dotnet test F4_Achievement.Tests

# Com detalhes
dotnet test F4_Achievement.Tests --verbosity normal
```

### Cobertura de testes

- `AchievementProcessorServiceTests`
  - ✅ Cria novo perfil quando jogador não existe
  - ✅ Atualiza perfil existente somando XP e conquistas
  - ✅ Salva PlayerAchievement corretamente

---

## 🐳 RabbitMQ Management

Acesse o painel de gerenciamento do RabbitMQ:

```
URL:     http://localhost:15672
Usuário: guest
Senha:   guest
```

A fila criada automaticamente pelo MassTransit:

```
Shared.Messages:AchievementUnlockedMessage
```

---

## 🔗 Serviços relacionados

| Serviço | Descrição |
|---|---|
| [F4_Users](../F4_Users) | Serviço de autenticação e geração de tokens JWT |
| [F4_GameHub](../F4_GameHub) | Serviço Producer que publica as conquistas |
