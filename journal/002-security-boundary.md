# 002 — Criar a fronteira de identidade, policy e quota

## O que mudou

- Adicionados contratos e abstrações de token, quota e auditoria.
- A API valida JWT e API key como identidades distintas; policies aplicam scopes fora dos handlers.
- A quota Redis por `client_id` retorna 429 ProblemDetails e bloqueios geram audit log estruturado sem segredo.
- Incluído Docker Compose para Redis na porta local `6387`.

## Rastreabilidade ADR

- **ADRs novas:** ADR-0002, ADR-0003 e ADR-0004.
- **ADR aplicada:** ADR-0001 mantém a vertical limitada ao fluxo de segurança.
