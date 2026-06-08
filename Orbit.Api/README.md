# Orbit API

Backend em ASP.NET Core para a Global Solution 2026/1.

O Orbit monitora astronautas, naves/rovers e bases espaciais para apoiar a decisao de continuidade de uma missao. A API calcula se a missao esta `Apta`, `EmAtencao` ou `Bloqueada` usando regras simples e auditaveis.

## Escopo do projeto

Esta versao mantem o projeto compacto, funcional e alinhado com a entrega de .NET:

- API REST com controllers;
- CRUD de astronautas, naves, bases e missoes;
- relacionamento entre missoes, naves, bases e astronautas;
- banco relacional com Entity Framework Core;
- migrations;
- endpoint de check-up da missao.

## Para a equipe

Arquivos importantes para integracao:

- `docs/guia-mobile-bd.md`: resumo para mobile e banco, com endpoints, tabelas, atributos e exemplos de JSON.
- `docs/modelo-oracle-referencia.sql`: SQL de referencia para manter Banco, Mobile e .NET com os mesmos nomes.
- `Orbit.Api.http`: exemplos de chamadas HTTP.

Para o mobile, a base da API local e:

```text
http://localhost:5146/api
```

No Android Emulator, normalmente use:

```text
http://10.0.2.2:5146/api
```

## Como rodar

```powershell
dotnet restore
dotnet run
```

Na correcao da disciplina de .NET, o professor pode rodar sem configurar banco externo. Por padrao, o projeto usa SQLite, cria o banco local com migrations e insere dados iniciais automaticamente.

Se o ambiente estiver sem internet, use o cache local:

```powershell
dotnet restore --source "$env:USERPROFILE\.nuget\packages" --ignore-failed-sources
```

## Banco de dados

Para a entrega de .NET, o modo padrao e SQLite local. Ele e criado automaticamente pelo Entity Framework Core com migrations quando a API inicia.

O arquivo do banco local se chama `orbit.db` e fica na raiz do projeto. Para visualizar as tabelas e registros, recomenda-se usar a extensao **SQLite Viewer** no VS Code:

1. Rode a API pelo menos uma vez com `dotnet run`.
2. Abra o arquivo `orbit.db` no VS Code.
3. Use o SQLite Viewer para navegar pelas tabelas.
4. Depois de fazer alteracoes pelo Postman, atualize/reabra a visualizacao do banco para ver os dados novos.

Tabelas principais:

```text
ASTRONAUTA
NAVE
BASE_ESPACIAL
MISSAO
MISSAO_ASTRONAUTA
CHECKUP_MISSAO
ALERTA
```

Detalhes de atributos e tipos estao em `docs/guia-mobile-bd.md`.

O Entity Framework tambem cria tabelas internas como `__EFMigrationsHistory`, usadas para controlar quais migrations ja foram aplicadas.

Se voce ja rodou uma versao anterior do projeto e aparecer erro de migration ou tabela ja existente, feche a API e apague o arquivo `orbit.db`. Ao rodar `dotnet run` de novo, o banco sera recriado automaticamente com a migration atual.

Para testar apenas se a API conectou no banco:

```http
GET /api/health/database
```

## Arquitetura

```mermaid
flowchart LR
    Mobile[React Native] --> API[Orbit API ASP.NET Core]
    API --> Service[DecisionEngineService]
    API --> EF[Entity Framework Core]
    Service --> EF
    EF --> DB[(Banco relacional)]
```

## Modelo relacional simplificado

```mermaid
erDiagram
    NAVE ||--o{ MISSAO : "usa"
    BASE_ESPACIAL ||--o{ MISSAO : "apoia"
    MISSAO ||--o{ MISSAO_ASTRONAUTA : "possui"
    ASTRONAUTA ||--o{ MISSAO_ASTRONAUTA : "participa"
    MISSAO ||--o{ CHECKUP_MISSAO : "gera"
    CHECKUP_MISSAO ||--o{ ALERTA : "gera"
```

## Endpoints principais

```text
GET    /api/dashboard
GET    /api/astronautas
POST   /api/astronautas
PUT    /api/astronautas/{id}
DELETE /api/astronautas/{id}

GET    /api/naves
POST   /api/naves
PUT    /api/naves/{id}
DELETE /api/naves/{id}

GET    /api/bases-espaciais
POST   /api/bases-espaciais
PUT    /api/bases-espaciais/{id}
DELETE /api/bases-espaciais/{id}

GET    /api/missoes
POST   /api/missoes
PUT    /api/missoes/{id}
DELETE /api/missoes/{id}

POST   /api/checkups/avaliar
GET    /api/checkups
GET    /api/checkups/missao/{missaoId}
GET    /api/alertas
```

## Testes manuais

Voce pode testar a API pelo Postman. O arquivo `Orbit.Api.http` tambem existe como alternativa para VS Code ou Visual Studio.

### Passo a passo no Postman

Com a API rodando em `http://localhost:5146`, crie uma Collection chamada `Orbit API` e adicione as requisicoes abaixo.

1. Testar banco:

```http
GET http://localhost:5146/api/health/database
```

2. Listar astronautas:

```http
GET http://localhost:5146/api/astronautas
```

3. Criar astronauta:

```http
POST http://localhost:5146/api/astronautas
Content-Type: application/json

{
  "nome": "Marina Costa",
  "funcao": "Medica de voo",
  "fadiga": 32,
  "hidratacao": 86,
  "oxigenacao": 98,
  "temperaturaCorporal": 36.6
}
```

O `id` retornado nessa resposta e o registro salvo no banco.

4. Buscar astronauta criado:

```http
GET http://localhost:5146/api/astronautas/{id}
```

5. Atualizar astronauta:

```http
PUT http://localhost:5146/api/astronautas/{id}
Content-Type: application/json

{
  "nome": "Marina Costa",
  "funcao": "Medica de voo",
  "fadiga": 45,
  "hidratacao": 80,
  "oxigenacao": 97,
  "temperaturaCorporal": 36.8
}
```

6. Deletar astronauta:

```http
DELETE http://localhost:5146/api/astronautas/{id}
```

7. Executar check-up de missao:

```http
POST http://localhost:5146/api/checkups/avaliar
Content-Type: application/json

{
  "missaoId": 1
}
```

Quando voce usa o Postman, ele chama a API. A API usa o Entity Framework, e o Entity Framework altera o `orbit.db`. Portanto, um `POST` no Postman tambem faz um `INSERT` no banco; um `PUT` faz `UPDATE`; um `DELETE` remove o registro.

Fluxo recomendado para demonstracao:

1. Rodar `GET /api/dashboard`.
2. Rodar `GET /api/missoes`.
3. Criar um astronauta com `POST /api/astronautas`.
4. Conferir o registro no SQLite Viewer.
5. Atualizar o astronauta com `PUT /api/astronautas/{id}`.
6. Conferir a alteracao no SQLite Viewer.
7. Deletar o astronauta com `DELETE /api/astronautas/{id}`.
8. Rodar `POST /api/checkups/avaliar` com `missaoId = 1`.
9. Conferir os alertas em `GET /api/alertas`.

## Exemplo de check-up

```http
POST /api/checkups/avaliar
Content-Type: application/json

{
  "missaoId": 1
}
```

## Relacionamentos

- Uma missao usa uma nave.
- Uma missao pode ter uma base de suporte.
- Uma missao possui varios astronautas.
- Um astronauta pode participar de varias missoes.
- Um check-up pertence a uma missao.
- Um check-up pode gerar varios alertas.

## Regra de decisao

O `DecisionEngineService` avalia:

- fadiga, hidratacao, oxigenacao e temperatura dos astronautas;
- combustivel/bateria, temperatura, comunicacao e status da nave;
- oxigenio, agua, energia, medicamentos, pecas e status da base.

Resultado:

- `Apta`: sem alertas importantes;
- `EmAtencao`: alertas moderados ou risco intermediario;
- `Bloqueada`: alerta critico ou risco alto.

## Integracao com as outras materias

- **Banco de Dados:** as entidades viram tabelas relacionais e podem ser usadas no DER/PLSQL.
- **Front/Mobile:** o app React Native consome os endpoints com Axios ou Fetch.
- **.NET:** a API entrega CRUD, regras de negocio, persistencia e migrations.
