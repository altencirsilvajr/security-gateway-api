# ADR-0002: Use JWT for user identity and API keys for client identity

## Status

Accepted

## Context

O gateway precisa saber tanto qual usuário delegou a ação quanto qual aplicação a originou. Um único artefato escondia essa diferença e tornaria quota e auditoria imprecisas.

## Decision

Endpoints protegidos exigem JWT Bearer (sujeito e escopos) e a API key em `X-Api-Key` (claim `client_id`). A API key é comparada em tempo constante e não aparece em logs nem respostas.

## Consequences

O laboratório emite JWTs HMAC apenas localmente. Produção trocaria o emissor por um IdP OIDC e armazenaria/verificaria chaves de clientes com rotação e hash.
