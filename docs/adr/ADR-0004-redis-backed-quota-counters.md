# ADR-0004: Use Redis-backed quota counters

## Status

Accepted

## Context

Quota por cliente deve sobreviver a múltiplas instâncias, algo que contador em memória não entrega.

## Decision

Cada chamada autorizada incrementa uma chave Redis por `client_id` e janela fixa. A chave recebe TTL; o filtro de endpoint devolve 429 ProblemDetails e cabeçalhos de quota quando o limite é excedido.

## Consequences

Redis é uma dependência local explícita via Docker Compose. O adaptador em memória só é usado pelos testes de integração para manter os testes determinísticos.
