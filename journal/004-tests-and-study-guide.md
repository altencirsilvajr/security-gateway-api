# 004 — Cobrir fluxo HTTP e documentar o estudo

## O que mudou

- Adicionados testes de integração HTTP para 200, 401, 403 e 429 com `WebApplicationFactory`.
- Adicionados teste de domínio e teste de governança que exige rastreabilidade dos ADRs em journals.
- README e guia de estudo registram execução, decisões e roteiro de entrevista.

## Rastreabilidade ADR

- **ADRs aplicadas:** ADR-0001 a ADR-0005.
- **Decisão local:** o adaptador de quota em memória é restrito ao host de testes para determinismo; não exige ADR nova porque concretiza ADR-0004.
