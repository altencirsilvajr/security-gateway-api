# Security Gateway API — visão do projeto

Este é um laboratório vertical pequeno para estudar e demonstrar, em entrevistas Senior .NET, uma fronteira HTTP que separa identidade de usuário, identidade de aplicação, autorização por escopo, quota e auditoria.

Não é um produto comercial nem um provedor de identidade. A emissão de JWT local existe somente para tornar o fluxo reproduzível; numa evolução real ela seria substituída por um IdP OIDC/OAuth 2.0.

## Resultado de aprendizagem

Uma chamada protegida só é aceita quando possui um JWT válido **e** uma API key válida. A policy avalia escopos, a quota é contabilizada por `client_id` no Redis e bloqueios são auditados sem registrar credenciais.

## Limites deliberados

- API Minimal ASP.NET Core em .NET 9, com handlers finos.
- Contratos HTTP separados da persistência e das regras de aplicação.
- Redis é a única dependência externa do laboratório.
- A UI Blazor é um painel local de observabilidade, não uma superfície de produto.
- Segredos de demonstração ficam em User Secrets ou variáveis de ambiente, nunca versionados.
