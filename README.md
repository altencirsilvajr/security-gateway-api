# Security Gateway API

Laboratório vertical .NET 9 para demonstrar uma fronteira HTTP que exige identidade de usuário (JWT), identidade de cliente (API key), escopo e quota Redis sem espalhar autorização nos handlers Minimal API.

## Objetivo

Peça um JWT local de demonstração, envie-o com `X-Api-Key` e observe uma policy decidir o acesso. A UI Blazor local é um painel de estudo: executa o fluxo real e exibe os payloads HTTP, não simula a regra de negócio no navegador.

## Arquitetura

```text
Blazor learning UI (5407) ──HTTP──> Minimal API (5307)
                                      │ JWT: subject + scopes
                                      │ API key: client_id
                                      ▼
                              Authorization policies
                                      ▼
                         Quota endpoint filter ──> Redis (6387)
                                      │
                                      └──> structured, secret-safe audit log
```

- `Domain`: vocabulário de escopos.
- `Application`: contratos de token, quota e auditoria.
- `Infrastructure`: contador Redis e log de bloqueios.
- `Api`: adapters HTTP, autenticação, policies, ProblemDetails e filtros.
- `LearningUi`: dashboard Blazor Server local que chama a API real.

## Como rodar

Pré-requisitos: .NET SDK 9 e Docker Desktop.

```powershell
docker compose up -d
dotnet user-secrets init --project .\src\SecurityGateway.Api
dotnet user-secrets set "SecurityGateway:JwtSigningKey" "change-this-local-demo-key-to-a-long-random-value" --project .\src\SecurityGateway.Api
dotnet user-secrets set "SecurityGateway:ApiKeys:0:ClientId" "learning-ui" --project .\src\SecurityGateway.Api
dotnet user-secrets set "SecurityGateway:ApiKeys:0:Key" "change-this-local-api-key" --project .\src\SecurityGateway.Api
dotnet user-secrets init --project .\src\SecurityGateway.LearningUi
dotnet user-secrets set "LearningLab:DemoApiKey" "change-this-local-api-key" --project .\src\SecurityGateway.LearningUi
dotnet run --project .\src\SecurityGateway.Api --launch-profile http
dotnet run --project .\src\SecurityGateway.LearningUi --launch-profile http
```

- API: `http://localhost:5307`; health: `http://localhost:5307/health/ready`
- UI: `http://localhost:5407`
- Exemplos sem segredo: `src/SecurityGateway.Api/appsettings.Development.example.json` e `src/SecurityGateway.LearningUi/appsettings.Development.example.json`.

## Como testar

```powershell
dotnet test .\SecurityGateway.sln
```

Os testes incluem unidade de domínio, governança da documentação e integração HTTP via `WebApplicationFactory` para os fluxos 200/401/403/429. Em testes, o adaptador de quota usa memória; no fluxo local, usa Redis real.

## Fluxo visual

```text
POST /api/tokens (perfil local)
         │
JWT + X-Api-Key ──> policy [client identity + scope]
                         │                │
                      401 missing/invalid 403 insufficient scope
                         │
                    quota Redis by client_id
                         │
                  200 allowed / 429 exceeded
```

## Decisões Que Eu Consigo Defender Em Entrevista

- [ADR-0002](docs/adr/ADR-0002-jwt-user-identity-api-key-client-identity.md): usuário e cliente são entidades de segurança diferentes.
- [ADR-0003](docs/adr/ADR-0003-authorization-policies-over-handler-role-checks.md): policies deixam handlers finos e fazem a regra auditável.
- [ADR-0004](docs/adr/ADR-0004-redis-backed-quota-counters.md): Redis permite contador por cliente compartilhado entre instâncias.
- [ADR-0005](docs/adr/ADR-0005-local-blazor-learning-dashboard.md): a UI serve observabilidade e aprendizagem, não amplia a API para produto.

Leia também o [guia de estudo](docs/study/study-guide.md). A emissão local é apenas um facilitador do laboratório; em produção ela seria substituída por um IdP OIDC/OAuth 2.0, chaves de cliente armazenadas como hashes e rotação de credenciais.
