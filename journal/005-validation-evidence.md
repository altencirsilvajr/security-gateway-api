# 005 — Registrar evidência da validação ponta a ponta

## O que mudou

- Corrigida a leitura do `sub` JWT mapeado para `ClaimTypes.NameIdentifier` pelo handler Bearer.
- Registrada a execução Playwright dos quatro cenários e adicionada screenshot da UI.
- Documentado o bloqueio verificável do Docker Desktop/Redis e o uso temporário de quota em memória apenas para testar o dashboard sem inventar validação Redis.

## Rastreabilidade ADR

- **ADRs aplicadas:** ADR-0002 (duas identidades), ADR-0003 (403), ADR-0004 (429) e ADR-0005 (painel local).
- **Decisão local:** usar a porta 5317 somente durante a evidência, pois 5307 já estava ocupada por processo de outro laboratório; a porta oficial permanece 5307.
