# Evidência — fluxo Blazor real

Data: 2026-07-11

## Execução

- Suíte: `dotnet test .\SecurityGateway.sln` — 6 testes aprovados (domínio, governança e integração HTTP).
- Browser: Playwright CLI abriu a UI, tirou snapshot antes das interações e clicou nos quatro botões principais.
- UI: `http://localhost:5407`.
- API na validação: `http://localhost:5317`, somente como alternativa temporária porque `5307` já estava ocupada por `IntegrationResilience.FakeProvider`, de outro laboratório irmão. A configuração e documentação do projeto continuam reservando 5307.

## Resultado observado no dashboard

| Ação | Status real | Evidência no payload |
| --- | ---: | --- |
| Credenciais válidas | 200 | `Operational access granted.` e `clientId: learning-ui` |
| Scope insuficiente | 403 | ProblemDetails `.../problems/forbidden` |
| API key inválida | 401 | ProblemDetails `.../problems/unauthorized` |
| Exceder quota | 429 | ProblemDetails `.../problems/quota-exceeded` |

![Timeline Blazor com 200, 401, 403 e 429](images/2026-07-11-blazor-security-flow.png)

## Limitação operacional documentada

`docker compose up -d` e `docker info` foram tentados, mas o daemon Docker Desktop não retornou prontidão. A API apontada para Redis retornou readiness 500 com `RedisConnectionException`, portanto não há alegação de validação Redis real nesta execução.

Para validar o front e a API de verdade apesar desse bloqueio, a instância temporária de validação foi iniciada com `Quota__Provider=Memory`; o cenário 429 continua sendo resultado de chamadas HTTP reais à API, mas não valida o adaptador Redis. O código de produção/local padrão continua com `Quota:Provider=Redis` e Compose mapeia Redis em 6387.

## Revalidação com Redis real — 2026-07-12

O Docker Desktop foi corrigido e a revalidação foi concluída com `docker compose up -d`. O container `security-gateway-api-redis` ficou saudável em `6387`; `/health/ready` da API retornou **200 Healthy** com o check Redis registrado.

O Playwright repetiu no dashboard os quatro cenários reais: 200, 403, 401 e 429. Após o fluxo, `docker compose exec -T redis redis-cli --scan --pattern 'security-gateway:quota:*'` encontrou chaves por `learning-ui`, confirmando que a quota utilizada pelo 429 foi armazenada no Redis.

![Fluxo Blazor com Redis real](images/2026-07-12-redis-blazor-flow.png)
