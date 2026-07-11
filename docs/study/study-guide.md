# Guia curto de estudo

1. Comece pela UI em `http://localhost:5407` e execute “Credenciais válidas”. Leia o payload 200 e siga para `/api/operations/status`.
2. Leia ADR-0002 para separar `sub` (usuário) de `client_id` (aplicação), depois veja `ApiKeyAuthenticationHandler`.
3. Execute “Scope insuficiente”; leia ADR-0003 e `AuthorizationRequirements` para entender por que o resultado é 403 em vez de uma checagem no handler.
4. Execute “Exceder quota”; leia ADR-0004 e `QuotaEndpointFilter`, depois veja a chave Redis por `client_id`.
5. Por fim, abra `/api/administration/audit` com o perfil administrador para observar que o audit log preserva correlação e contexto, mas nunca token ou API key.

## Perguntas de entrevista respondidas

- Como separar autenticação de usuário e autenticação de aplicação?
- Por que policy/requirement é melhor que `if (role...)` em handlers?
- Como distinguir 401, 403 e 429 sem payloads ad hoc?
- Como tornar quota consistente entre instâncias?
- Como dar visibilidade ao fluxo sem transformar uma ferramenta interna em produto?
