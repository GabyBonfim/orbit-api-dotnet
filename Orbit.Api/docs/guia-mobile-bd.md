# Guia de integracao do Orbit

Este guia resume o que existe no backend para ajudar no desenvolvimento do mobile e da disciplina de banco de dados.

## Resumo do projeto

O Orbit e uma API REST em .NET para monitorar missoes espaciais.

Ela cadastra:

- astronautas;
- naves e rovers;
- bases espaciais;
- missoes;
- check-ups;
- alertas.

O fluxo principal e:

```text
Mobile React Native
  -> chama a API .NET
  -> API valida dados e executa regras
  -> Entity Framework salva/busca no banco local orbit.db
```

## Como rodar

Na pasta do projeto:

```powershell
dotnet restore
dotnet run
```

Base URL local:

```text
http://localhost:5146
```

Para emulador Android, talvez seja necessario usar:

```text
http://10.0.2.2:5146
```

Para celular fisico, use o IP da maquina na mesma rede, por exemplo:

```text
http://192.168.0.10:5146
```

## Banco local

O banco local e o arquivo:

```text
orbit.db
```

Ele e SQLite e fica na raiz do projeto. Para visualizar, use a extensao **SQLite Viewer** no VS Code.

Quando o mobile ou Postman chama um endpoint de CRUD, a API altera o `orbit.db`.

```text
POST   -> INSERT
GET    -> SELECT
PUT    -> UPDATE
DELETE -> DELETE
```

## Endpoints

### Dashboard

```http
GET /api/dashboard
```

Retorna totais de missoes aptas, em atencao, bloqueadas e alertas criticos.

### Astronautas

```http
GET    /api/astronautas
GET    /api/astronautas/{id}
POST   /api/astronautas
PUT    /api/astronautas/{id}
DELETE /api/astronautas/{id}
```

Body para criar/editar:

```json
{
  "nome": "Marina Costa",
  "funcao": "Medica de voo",
  "fadiga": 32,
  "hidratacao": 86,
  "oxigenacao": 98,
  "temperaturaCorporal": 36.6
}
```

### Naves

```http
GET    /api/naves
GET    /api/naves/{id}
POST   /api/naves
PUT    /api/naves/{id}
DELETE /api/naves/{id}
```

Body para criar/editar:

```json
{
  "nome": "Orbit-02",
  "tipo": "Nave",
  "combustivelBateria": 84,
  "temperaturaSistema": 48.2,
  "comunicacaoOk": true,
  "statusOperacional": "Operacional"
}
```

Valores de `tipo`:

```text
Nave
Rover
```

Valores de `statusOperacional`:

```text
Operacional
Atencao
Inoperante
```

### Bases espaciais

```http
GET    /api/bases-espaciais
GET    /api/bases-espaciais/{id}
POST   /api/bases-espaciais
PUT    /api/bases-espaciais/{id}
DELETE /api/bases-espaciais/{id}
```

Body para criar/editar:

```json
{
  "nome": "Base Lunar Alpha",
  "tipo": "BaseLunar",
  "localizacao": "Polo Sul Lunar",
  "energia": 82,
  "agua": 67,
  "oxigenio": 76,
  "medicamentos": 71,
  "pecasManutencao": 80,
  "statusOperacional": "Operacional"
}
```

Valores de `tipo`:

```text
BaseLunar
EstacaoOrbital
HubManutencao
BaseMarciana
```

### Missoes

```http
GET    /api/missoes
GET    /api/missoes/{id}
POST   /api/missoes
PUT    /api/missoes/{id}
DELETE /api/missoes/{id}
```

Body para criar/editar:

```json
{
  "nome": "Supply-04",
  "objetivo": "Transportar suprimentos para uma base lunar.",
  "destino": "Lua",
  "naveId": 1,
  "baseSuporteId": 1,
  "astronautaIds": [1, 2]
}
```

O campo `astronautaIds` cria o relacionamento N:N entre missao e astronautas.

### Check-ups

```http
POST /api/checkups/avaliar
GET  /api/checkups
GET  /api/checkups/missao/{missaoId}
```

Body para avaliar uma missao:

```json
{
  "missaoId": 1
}
```

Esse endpoint cruza dados de astronautas, nave e base. Ele gera:

- resultado da missao;
- pontuacao de risco;
- recomendacao;
- alertas.

### Alertas

```http
GET /api/alertas
```

Retorna alertas gerados pelos check-ups.

### Health check

```http
GET /api/health/database
```

Serve para conferir se a API conectou no banco.

## Tabelas do banco

### ASTRONAUTA

| Coluna | Tipo esperado | Observacao |
| --- | --- | --- |
| ID | inteiro | chave primaria |
| NOME | texto | nome do astronauta |
| FUNCAO | texto | funcao na operacao |
| FADIGA | inteiro 0-100 | nivel de fadiga |
| HIDRATACAO | inteiro 0-100 | nivel de hidratacao |
| OXIGENACAO | inteiro 0-100 | saturacao/oxigenacao |
| TEMPERATURA_CORPORAL | decimal | temperatura corporal |

### NAVE

| Coluna | Tipo esperado | Observacao |
| --- | --- | --- |
| ID | inteiro | chave primaria |
| NOME | texto | nome da nave/rover |
| TIPO | texto | `Nave` ou `Rover` |
| COMBUSTIVEL_BATERIA | inteiro 0-100 | recurso da nave |
| TEMPERATURA_SISTEMA | decimal | temperatura da nave |
| COMUNICACAO_OK | boolean/SN | no JSON e `true/false`; no banco fica `S/N` |
| STATUS_OPERACIONAL | texto | `Operacional`, `Atencao`, `Inoperante` |

### BASE_ESPACIAL

| Coluna | Tipo esperado | Observacao |
| --- | --- | --- |
| ID | inteiro | chave primaria |
| NOME | texto | nome da base |
| TIPO | texto | tipo da base |
| LOCALIZACAO | texto | localizacao da base |
| ENERGIA | inteiro 0-100 | recurso disponivel |
| AGUA | inteiro 0-100 | recurso disponivel |
| OXIGENIO | inteiro 0-100 | recurso disponivel |
| MEDICAMENTOS | inteiro 0-100 | recurso disponivel |
| PECAS_MANUTENCAO | inteiro 0-100 | recurso disponivel |
| STATUS_OPERACIONAL | texto | `Operacional`, `Atencao`, `Inoperante` |

### MISSAO

| Coluna | Tipo esperado | Observacao |
| --- | --- | --- |
| ID | inteiro | chave primaria |
| NOME | texto | nome da missao |
| OBJETIVO | texto | objetivo da missao |
| DESTINO | texto | destino da missao |
| STATUS | texto | `Apta`, `EmAtencao`, `Bloqueada` |
| NAVE_ID | inteiro | FK para `NAVE` |
| BASE_SUPORTE_ID | inteiro/nulo | FK para `BASE_ESPACIAL` |

### MISSAO_ASTRONAUTA

| Coluna | Tipo esperado | Observacao |
| --- | --- | --- |
| MISSAO_ID | inteiro | FK para `MISSAO` |
| ASTRONAUTA_ID | inteiro | FK para `ASTRONAUTA` |
| PAPEL_NA_MISSAO | texto | papel do astronauta |

Chave primaria composta:

```text
MISSAO_ID + ASTRONAUTA_ID
```

### CHECKUP_MISSAO

| Coluna | Tipo esperado | Observacao |
| --- | --- | --- |
| ID | inteiro | chave primaria |
| MISSAO_ID | inteiro | FK para `MISSAO` |
| CRIADO_EM | data/hora | data do check-up |
| RESULTADO | texto | `Apta`, `EmAtencao`, `Bloqueada` |
| PONTUACAO_RISCO | inteiro 0-100 | risco calculado |
| RECOMENDACAO | texto | acao recomendada |

### ALERTA

| Coluna | Tipo esperado | Observacao |
| --- | --- | --- |
| ID | inteiro | chave primaria |
| CHECKUP_MISSAO_ID | inteiro | FK para `CHECKUP_MISSAO` |
| TIPO | texto | `Saude`, `Nave`, `Base` |
| NIVEL | texto | `Moderado`, `Critico` |
| MENSAGEM | texto | descricao do alerta |

## Telas sugeridas para o mobile

Para atender bem a entrega de mobile:

1. Dashboard
2. Lista/cadastro de astronautas
3. Lista/cadastro de naves
4. Lista/cadastro de bases
5. Lista/cadastro de missoes
6. Check-up da missao
7. Alertas

CRUD mais facil para demonstrar:

```text
Astronautas
```

CRUD mais integrado com o projeto:

```text
Missoes
```

## Axios base

Exemplo de servico para o mobile:

```javascript
import axios from "axios";

export const api = axios.create({
  baseURL: "http://localhost:5146/api"
});
```

No Android Emulator:

```javascript
export const api = axios.create({
  baseURL: "http://10.0.2.2:5146/api"
});
```

Exemplo de chamada:

```javascript
const response = await api.get("/astronautas");
```

## Regras de decisao

O backend calcula o status da missao:

```text
Apta
EmAtencao
Bloqueada
```

Ele olha:

- fadiga, hidratacao, oxigenacao e temperatura dos astronautas;
- combustivel/bateria, temperatura, comunicacao e status da nave;
- recursos e status da base.

O mobile nao precisa recalcular isso. Basta chamar:

```http
POST /api/checkups/avaliar
```

e exibir a resposta.
