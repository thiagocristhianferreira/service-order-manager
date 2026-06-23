# Service Order Manager API

API REST em **ASP.NET Core (.NET 9)** para gestão de **ordens de serviço (OS)**: cadastro de usuários, login com JWT, CRUD de clientes, abertura e acompanhamento de ordens de serviço com controle de status e histórico de alterações.

> Projeto de estudo pensado para quem vem do mundo **Java/Spring Boot**. Muitos conceitos têm um paralelo direto: o EF Core faz o papel do JPA/Hibernate, os Controllers lembram o Spring MVC, a injeção de dependência é nativa do framework, e o FluentValidation cobre o que o Bean Validation faz no Java.

---

## Índice

- [Proposta do projeto](#proposta-do-projeto)
- [Funcionalidades](#funcionalidades)
- [Stack / tecnologias](#stack--tecnologias)
- [Arquitetura em camadas](#arquitetura-em-camadas)
- [Estrutura de pastas](#estrutura-de-pastas)
- [Pré-requisitos](#pré-requisitos)
- [Como executar](#como-executar)
  - [Opção 1 — Docker (recomendado)](#opção-1--docker-recomendado)
  - [Opção 2 — Localmente com .NET](#opção-2--localmente-com-net)
- [Migrations](#migrations)
- [Configuração](#configuração)
- [Endpoints da API](#endpoints-da-api)
- [Fluxo de status da OS](#fluxo-de-status-da-os)
- [Exemplo de uso ponta a ponta](#exemplo-de-uso-ponta-a-ponta)
- [Testes](#testes)

---

## Proposta do projeto

O objetivo é simular o sistema de uma assistência técnica / prestadora de serviços, onde:

1. **Usuários** se cadastram e fazem login para usar o sistema (autenticação via **JWT**).
2. Cada usuário gerencia uma base de **clientes**.
3. Para um cliente, abre-se uma **ordem de serviço (OS)** descrevendo o trabalho a ser feito.
4. A OS caminha por um **ciclo de status** (`Aberta → Em atendimento → Concluída/Cancelada`), e **cada mudança fica registrada num histórico** auditável (quem mudou, de qual status para qual, quando e com qual comentário).

A ideia é treinar, num cenário próximo do real, os principais blocos de uma API .NET profissional: autenticação, EF Core + migrations, validações, tratamento de erros, Swagger, testes e containerização.

## Funcionalidades

- [x] Cadastro de usuários
- [x] Login com JWT (Bearer)
- [x] CRUD de clientes
- [x] CRUD de ordens de serviço
- [x] Controle de status da OS (Aberta, Em atendimento, Concluída, Cancelada) com **regras de transição**
- [x] Histórico de alterações da OS
- [x] Persistência com Entity Framework Core + PostgreSQL
- [x] Migrations
- [x] Validações (FluentValidation)
- [x] Documentação interativa com Swagger/OpenAPI
- [x] Testes unitários (xUnit)
- [x] Docker + Docker Compose

## Stack / tecnologias

| Camada | Tecnologia |
| --- | --- |
| Runtime / linguagem | .NET 9 / C# |
| Web | ASP.NET Core Web API (Controllers) |
| ORM | Entity Framework Core 9 |
| Banco de dados | PostgreSQL 16 (provider Npgsql) |
| Autenticação | JWT Bearer |
| Validação | FluentValidation |
| Hash de senha | BCrypt |
| Documentação | Swagger / OpenAPI (Swashbuckle) |
| Testes | xUnit + Moq + FluentAssertions |
| Containerização | Docker / Docker Compose |

## Arquitetura em camadas

O projeto segue uma separação inspirada em **Clean Architecture**. A regra de ouro é: **as dependências apontam para dentro** (camadas externas conhecem as internas, nunca o contrário).

```
Api  ──►  Application  ──►  Domain
 │             ▲
 └──►  Infrastructure ─┘
```

- **Domain** — o coração. Entidades (`User`, `Customer`, `ServiceOrder`, `ServiceOrderHistory`), enums e regras de negócio (ex.: as transições de status válidas moram dentro da própria `ServiceOrder`). Não depende de nada.
- **Application** — casos de uso (services), DTOs, validadores e **interfaces** de tudo que é externo (repositórios, hash de senha, geração de token). Depende só do Domain.
- **Infrastructure** — implementações concretas das interfaces da Application: `DbContext`, repositórios, mapeamentos do EF, BCrypt, geração de JWT.
- **Api** — camada de entrada: Controllers, configuração de DI, Swagger, autenticação e tratamento global de erros.

> Cada camada expõe um método de extensão (`AddApplication`, `AddInfrastructure`, `AddPresentation`) para registrar seus serviços, deixando o `Program.cs` enxuto.

## Estrutura de pastas

```
ServiceOrderManager
├── src
│   ├── ServiceOrderManager.Api             # Controllers, Program, Swagger, JWT, erros
│   ├── ServiceOrderManager.Application     # Services, DTOs, validators, interfaces
│   ├── ServiceOrderManager.Domain          # Entidades, enums, exceções de domínio
│   └── ServiceOrderManager.Infrastructure  # DbContext, repositórios, migrations, segurança
├── tests
│   └── ServiceOrderManager.Tests           # Testes unitários (xUnit)
├── docker-compose.yml
├── Dockerfile
└── ServiceOrderManager.sln
```

## Pré-requisitos

Para rodar com **Docker** (caminho mais simples):

- [Docker](https://www.docker.com/) + Docker Compose

Para rodar **localmente**:

- [.NET SDK 9](https://dotnet.microsoft.com/download)
- [PostgreSQL 16](https://www.postgresql.org/) (ou suba só o banco via Docker)
- Ferramenta de migrations: `dotnet tool install --global dotnet-ef`

## Como executar

### Opção 1 — Docker (recomendado)

Sobe a API **e** o banco de uma vez. As migrations são aplicadas automaticamente no startup.

```bash
docker compose up --build
```

- API: <http://localhost:8080>
- Swagger: <http://localhost:8080/swagger>
- PostgreSQL: `localhost:5432` (user `postgres` / senha `postgres` / db `service_order_manager`)

Para derrubar tudo (mantendo os dados):

```bash
docker compose down
```

Para derrubar **e apagar os dados** do banco:

```bash
docker compose down -v
```

### Opção 2 — Localmente com .NET

1. Suba um PostgreSQL. Se quiser, use só o serviço de banco do compose:

   ```bash
   docker compose up db -d
   ```

2. Confira a connection string em `src/ServiceOrderManager.Api/appsettings.json` (por padrão aponta para `localhost:5432`).

3. Rode a API:

   ```bash
   dotnet run --project src/ServiceOrderManager.Api
   ```

   As migrations são aplicadas no startup. A URL aparece no console (algo como `http://localhost:5xxx`); o Swagger fica em `/swagger`.

## Migrations

As migrations já vêm versionadas no repositório (`src/ServiceOrderManager.Infrastructure/Persistence/Migrations`) e são aplicadas automaticamente quando a API sobe.

Para gerenciá-las manualmente:

```bash
# criar uma nova migration
dotnet ef migrations add NomeDaMigration \
  --project src/ServiceOrderManager.Infrastructure \
  --startup-project src/ServiceOrderManager.Api \
  --output-dir Persistence/Migrations

# aplicar as migrations no banco
dotnet ef database update \
  --project src/ServiceOrderManager.Infrastructure \
  --startup-project src/ServiceOrderManager.Api
```

> Para desligar a aplicação automática no startup, defina `"RunMigrationsOnStartup": false` no `appsettings.json`.

## Configuração

As principais chaves ficam em `src/ServiceOrderManager.Api/appsettings.json`:

```jsonc
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=service_order_manager;Username=postgres;Password=postgres"
  },
  "Jwt": {
    "Secret": "troque-esta-chave-...",   // chave de assinatura do token
    "Issuer": "ServiceOrderManager",
    "Audience": "ServiceOrderManagerClients",
    "ExpirationMinutes": 120
  },
  "RunMigrationsOnStartup": true
}
```

Qualquer chave pode ser sobrescrita por variável de ambiente (padrão do .NET, usando `__` no lugar de `:`). No `docker-compose.yml`, por exemplo, a connection string é injetada via `ConnectionStrings__DefaultConnection`.

> ⚠️ A `Secret` do JWT no `appsettings.json` é só para desenvolvimento. Em produção, use uma chave longa e secreta vinda de variável de ambiente ou de um cofre de segredos.

## Endpoints da API

Todas as rotas, exceto as de `/auth`, exigem o header `Authorization: Bearer {token}`.

### Autenticação

| Método | Rota | Descrição |
| --- | --- | --- |
| `POST` | `/auth/register` | Cadastra um usuário e já devolve o token |
| `POST` | `/auth/login` | Autentica e devolve o JWT |

### Clientes

| Método | Rota | Descrição |
| --- | --- | --- |
| `GET` | `/customers` | Lista os clientes |
| `GET` | `/customers/{id}` | Busca um cliente |
| `POST` | `/customers` | Cadastra um cliente |
| `PUT` | `/customers/{id}` | Atualiza um cliente |
| `DELETE` | `/customers/{id}` | Remove um cliente |

### Ordens de serviço

| Método | Rota | Descrição |
| --- | --- | --- |
| `GET` | `/service-orders` | Lista as ordens de serviço |
| `GET` | `/service-orders/{id}` | Busca uma OS |
| `POST` | `/service-orders` | Abre uma OS (nasce com status `Aberta`) |
| `PUT` | `/service-orders/{id}/status` | Muda o status da OS |
| `GET` | `/service-orders/{id}/history` | Lista o histórico de mudanças da OS |

## Fluxo de status da OS

```
            ┌──────────────┐
            │    Aberta    │  (toda OS nasce aqui)
            └──────┬───────┘
        ┌──────────┴───────────┐
        ▼                      ▼
┌───────────────┐      ┌──────────────┐
│ Em atendimento│─────►│  Cancelada   │  (final)
└──────┬────────┘      └──────────────┘
       ▼
┌──────────────┐
│  Concluída   │  (final)
└──────────────┘
```

Transições permitidas:

- `Aberta` → `Em atendimento` ou `Cancelada`
- `Em atendimento` → `Concluída` ou `Cancelada`
- `Concluída` e `Cancelada` são estados finais (não mudam mais)

Qualquer transição inválida retorna **400** com uma mensagem explicando o motivo. Os valores aceitos no campo `status` são: `Aberta`, `EmAtendimento`, `Concluida`, `Cancelada`.

## Exemplo de uso ponta a ponta

> Os exemplos usam a porta `8080` (Docker). Rodando localmente, troque pela porta exibida no console.

**1. Cadastrar usuário** (já devolve o token):

```bash
curl -X POST http://localhost:8080/auth/register \
  -H "Content-Type: application/json" \
  -d '{ "name": "Thiago", "email": "thiago@email.com", "password": "123456" }'
```

**2. Login** (caso precise gerar o token de novo):

```bash
curl -X POST http://localhost:8080/auth/login \
  -H "Content-Type: application/json" \
  -d '{ "email": "thiago@email.com", "password": "123456" }'
```

Guarde o `token` da resposta e use nos próximos passos como `Authorization: Bearer {token}`.

**3. Cadastrar um cliente:**

```bash
curl -X POST http://localhost:8080/customers \
  -H "Authorization: Bearer SEU_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{ "name": "Maria", "email": "maria@email.com", "phone": "11999999999", "document": "12345678900" }'
```

**4. Abrir uma ordem de serviço** (use o `id` do cliente do passo anterior):

```bash
curl -X POST http://localhost:8080/service-orders \
  -H "Authorization: Bearer SEU_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{ "title": "Troca de tela", "description": "Tela do notebook trincada", "customerId": "ID_DO_CLIENTE" }'
```

**5. Mudar o status da OS:**

```bash
curl -X PUT http://localhost:8080/service-orders/ID_DA_OS/status \
  -H "Authorization: Bearer SEU_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{ "status": "EmAtendimento", "comment": "Comecei o reparo" }'
```

**6. Ver o histórico da OS:**

```bash
curl http://localhost:8080/service-orders/ID_DA_OS/history \
  -H "Authorization: Bearer SEU_TOKEN"
```

> Pelo **Swagger** (`/swagger`) dá para fazer tudo isso pela interface: clique em **Authorize**, cole o token e teste as rotas.

## Testes

```bash
dotnet test
```

Os testes unitários (xUnit + Moq + FluentAssertions) cobrem:

- **Domínio** — transições de status válidas/inválidas e geração de histórico.
- **AuthService** — cadastro com e-mail duplicado, login com senha correta/incorreta.
- **CustomerService** — documento duplicado e recurso não encontrado.
- **ServiceOrderService** — cliente inexistente e mudança de status.
