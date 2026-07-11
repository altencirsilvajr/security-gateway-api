# ADR-0003: Use authorization policies instead of role checks in handlers

## Status

Accepted

## Context

Checagens de papel ou escopo em handlers Minimal dispersam a regra e tornam a fronteira difícil de auditar.

## Decision

As policies `operations` e `administration` combinam requisito de identidade de cliente com requisito de escopo. Os handlers somente mapeiam contrato HTTP para a aplicação.

## Consequences

O status é distinguível: ausência/invalidade de uma identidade necessária resulta em 401; ambas as identidades presentes com escopo insuficiente resulta em 403.
