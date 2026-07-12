# 006 — Revalidar quota contra Redis real

## O que mudou

- Subido Redis real via Docker Compose, saudável na porta 6387.
- Confirmado `/health/ready` 200 com o check Redis.
- Reexecutado o fluxo Blazor/Playwright: 200, 403, 401 e 429.
- Confirmadas no Redis chaves de quota para `learning-ui`; adicionada screenshot da execução real.

## Rastreabilidade ADR

- **ADR aplicada:** ADR-0004 — Redis-backed quota counters.
- **Decisão local:** a API de validação usou 5317 porque 5307 permanece ocupada externamente; a configuração oficial continua em 5307.
