# ADR-0005: Use a local Blazor learning dashboard for the security flow

## Status

Accepted

## Context

O valor de entrevista está no fluxo observável — identidade, policy, quota e falha — e não apenas em ler código ou usar curl. Isso pode parecer ampliação para uma UI de produto.

## Decision

Uma UI Blazor Server local, na porta 5407, chama a API real e mostra timeline, payloads e falhas esperadas. Ela mantém a API key no processo servidor da UI e não implementa regra de negócio no navegador.

## Consequences

O dashboard é deliberadamente estreito e não é uma área pública, login de usuário ou produto comercial. A API continua sendo a única autoridade de segurança.
