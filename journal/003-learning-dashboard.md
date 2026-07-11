# 003 — Adicionar painel Blazor de aprendizagem

## O que mudou

- A UI local executa os perfis válido, scope insuficiente, API key inválida e quota excedida contra a API real.
- Cards em timeline expõem status HTTP e payloads reais sem transportar a regra de negócio ao front.
- A UI usa a porta 5407 e lê sua chave de demonstração de User Secrets.

## Rastreabilidade ADR

- **ADR nova:** ADR-0005 — Local Blazor learning dashboard.
- **ADRs aplicadas:** ADR-0002, ADR-0003 e ADR-0004.
