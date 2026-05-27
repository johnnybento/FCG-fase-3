# FIAP Cloud Games (FCG) — Fase 3

**Grupo: Dev FCG Solo**
**Usuário discord: johnnybento#9118**
**link da documentação:https://drive.google.com/drive/folders/1jvclzT3cVosDnpsLQWI3NKKAucP7Nz3J**
**link do repositório:**
https://github.com/johnnybento/FCG-fase-3

**link do vídeo:**
https://drive.google.com/drive/folders/1bQ4R7NSTtBK1mbeR-6aYV8iL2ohn5fs1?usp=drive_link
---

## Visão Geral — Fase 3

A Fase 3 profissionaliza a arquitetura evoluindo os microsserviços com:

| Requisito | Solução Adotada |
|---|---|
| API Gateway | **Kong** (DB-less, K8s) |
| Serverless | **Azure Function** (.NET 8 Isolated Worker + MassTransit) |
| Observabilidade | **Prometheus + Grafana** (Opção A — stack open source) |
| NoSQL | **MongoDB** (avaliações de jogos — `GameReview`) |
| Cache | **Redis** (listagem de jogos com TTL de 5 min) |

---

## Arquitetura da Fase 3

```
                          ┌──────────────────────────────────────────────────┐
                          │                  Kong API Gateway                 │
                          │  JWT Validation · Routing · Rate Limiting         │
                          │  :8000 (proxy) · :8001 (admin)                    │
                          └──────┬───────────────────────┬────────────────────┘
                                 │                       │
                    ┌────────────▼───────┐   ┌───────────▼────────┐
                    │    UsersAPI        │   │    CatalogAPI       │
                    │  JWT · SqlServer   │   │  SqlServer · Mongo  │
                    │  Prometheus /mtr   │   │  Redis · Prometheus │
                    └────────────────────┘   └───────────┬─────────┘
                                                         │
                    ┌────────────────────────────────────┘
                    │
          ┌─────────▼──────────┐
          │    RabbitMQ        │  ◄── PaymentsAPI (consome e publica)
          │ Exchanges + Queues  │
          └─────────┬──────────┘
                    │ (user-created-queue)
                    │ (payment-processed-notifications-queue)
                    ▼
          ┌─────────────────────────────┐
          │  Azure Function             │
          │  FCG.NotificationsFunction  │
          │  (func start local / Azure) │
          └─────────────────────────────┘

          ┌─────────────────────────────┐
          │  Prometheus  →  Grafana     │
          │  coleta /metrics das APIs   │
          │  Dashboard: latência, erros │
          └─────────────────────────────┘
```

---

## Justificativa da Stack de Observabilidade (Opção A)

Escolhemos a **Opção A (Prometheus + Grafana)** pelos seguintes motivos:

- **Sem custo de licença**: 100% open source, sem dependência de conta externa
- **Nativo em Kubernetes**: deploy via manifestos YAML, já integrado ao cluster
- **Prometheus** coleta métricas via `/metrics` exposto por `prometheus-net.AspNetCore` nas APIs
- **Grafana** exibe dashboard pré-provisionado com: taxa de requisições, latência p50/p95, taxa de erros 5xx e total por status code

---

## Como Subir o Ambiente

### Opção 1 — Docker Compose (desenvolvimento local)

```powershell
# Raiz do projeto
cd "G:\Git\FCG\FCG Microservicos fase 3"

# Subir toda a infraestrutura
docker-compose up --build -d

# Verificar status
docker-compose ps
```

**URLs disponíveis:**

| Serviço | URL |
|---|---|
| Kong Gateway (API) | http://localhost:8000 |
| Kong Admin | http://localhost:8001 |
| UsersAPI (direto) | http://localhost:8080 |
| CatalogAPI (direto) | http://localhost:8082 |
| RabbitMQ Admin | http://localhost:15672 |
| Prometheus | http://localhost:9090 |
| Grafana | http://localhost:3000 |
| MongoDB | localhost:27017 |
| Redis | localhost:6379 |

### Opção 2 — Kubernetes

```powershell
# 1. Infra (Kong, MongoDB, Redis, Monitoring)
kubectl apply -f k8s/kong/
kubectl apply -f k8s/mongodb/
kubectl apply -f k8s/redis/
kubectl apply -f k8s/monitoring/

# 2. Serviços existentes (se ainda não aplicados)
kubectl apply -f RabbitMQ/k8s/
kubectl apply -f SqlServer/k8s/
kubectl apply -f UsersAPI/k8s/
kubectl apply -f CatalogAPI/k8s/
kubectl apply -f PaymentsAPI/k8s/

# 3. Verificar pods
kubectl get pods -A

# 4. Acessar serviços (NodePort)
# Kong:    http://localhost:30800
# Grafana: http://localhost:30300
```

### Opção 3 — Azure Function (Serverless — local demo)

```powershell
# Pré-requisito: instalar Azure Functions Core Tools
npm install -g azure-functions-core-tools@4 --unsafe-perm true

# Com o RabbitMQ já rodando (docker-compose ou K8s):
cd NotificationsFunction
func start
```

---

## Fluxos de Dados

### Cadastro de Usuário
1. `POST /api/users` → Kong → UsersAPI → grava no SqlServer
2. UsersAPI publica `UserCreatedEvent` no RabbitMQ
3. **Azure Function** consome `user-created-queue` → loga email de boas-vindas

### Compra de Jogo
1. `POST /api/purchases` → Kong (JWT validado) → CatalogAPI
2. CatalogAPI publica `OrderPlacedEvent`
3. PaymentsAPI consome → processa → publica `PaymentProcessedEvent`
4. CatalogAPI consome → adiciona jogo à biblioteca do usuário
5. **Azure Function** consome `payment-processed-notifications-queue` → loga confirmação

### Avaliação de Jogo (NoSQL — MongoDB)
1. `POST /api/games/{id}/reviews` → Kong (JWT) → CatalogAPI
2. CatalogAPI grava `GameReview` no **MongoDB** (coleção `game_reviews`)
3. `GET /api/games/{id}/reviews` → busca direto no MongoDB

### Cache Redis
1. `GET /api/games` → verifica Redis (chave `fcg:catalog:games:all`)
2. Cache HIT → retorna dados do Redis (< 1ms)
3. Cache MISS → busca no SqlServer → grava no Redis (TTL 5 min)
4. `POST/PUT/DELETE /api/games` → invalida o cache automaticamente

---

## Endpoints via Kong Gateway

### Públicos (sem JWT)
```
POST http://localhost:8000/api/auth/login
POST http://localhost:8000/api/users
```

### Protegidos (requerem JWT no header Authorization: Bearer {token})
```
GET  http://localhost:8000/api/users/{id}
GET  http://localhost:8000/api/games
GET  http://localhost:8000/api/games/{id}
POST http://localhost:8000/api/games
PUT  http://localhost:8000/api/games/{id}
GET  http://localhost:8000/api/games/{id}/reviews
POST http://localhost:8000/api/games/{id}/reviews
POST http://localhost:8000/api/purchases
GET  http://localhost:8000/api/library/{userId}
```

---

## Observabilidade — Grafana

Acesse: http://localhost:3000 (login: admin / admin)

Dashboard pré-carregado: **FCG Microservices** (pasta: FCG Microservices)

Painéis disponíveis:
- Taxa de Requisições (req/s) por serviço
- Latência p50 e p95 (ms)
- Taxa de Erros 5xx
- Total de Requisições por Status Code

---

## NoSQL — MongoDB

Conexão local: `mongodb://fcgadmin:Mongo%40FCG2025%21@localhost:27017`

```js
// Via mongosh
use fcg_catalog
db.game_reviews.find().pretty()
```

---

## Cache — Redis

```powershell
# Verificar chaves em cache
docker exec -it <redis-container> redis-cli KEYS *
docker exec -it <redis-container> redis-cli GET "fcg:catalog:games:all"
```

---

## IaC — Azure Function

Arquivo: `NotificationsFunction/bicep/main.bicep`

```powershell
# Deploy no Azure (após az login)
az deployment group create \
  --resource-group FCG-Phase3 \
  --template-file NotificationsFunction/bicep/main.bicep \
  --parameters rabbitMqHost=<URL_RABBITMQ_CLOUD>
```
