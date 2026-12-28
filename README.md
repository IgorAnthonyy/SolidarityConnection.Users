# SolidarityConnection.Users — API de Usuários e Autenticação

Microsserviço de **Usuários e Autenticação (`Users API`)** da plataforma **Conexão Solidária (*SolidarityConnection*)**, desenvolvido para o **Hackathon FIAP (Turma 11NETT)** em **.NET 10**, seguindo **DDD**, **TDD**, **SOLID** e **Clean Code**, integrado ao **Keycloak (JWT + RBAC)** e **PostgreSQL**.

> **Identificação do repositório:** este repositório contém exclusivamente o microsserviço **API de Usuários (`SolidarityConnection.Users`)**, responsável pelo cadastro de doadores, autenticação via Keycloak (JWT) e controle de acesso por perfis (`Doador` e `GestorONG`).

---

## Sobre o Hackathon (FIAP — 11NETT)

A **ONG Esperança Solidária** atua há mais de 10 anos acolhendo crianças em situação de vulnerabilidade. Por realizar a gestão de doadores e campanhas de arrecadação de forma manual, a ONG enfrenta limitações para expandir seu impacto.

O desafio do Hackathon consiste em arquitetar e desenvolver o MVP da plataforma digital **"Conexão Solidária"**, com foco em **escalabilidade, observabilidade e automação**, atendendo aos seguintes pilares do desafio:

### Requisitos Funcionais do Ecossistema
1. **Autenticação e Autorização (RBAC):** autenticação via **JWT** com dois perfis distintos (`GestorONG` e `Doador`), restringindo endpoints de gestão a `GestorONG`. *(Atendido por esta API)*
2. **Gestão de Campanhas (`GestorONG`):** criação e edição de campanhas com título, descrição, datas, meta financeira maior que zero e status (`Ativa`, `Concluida`, `Cancelada`).
3. **Cadastro de Doador (Público):** cadastro contendo Nome Completo, E-mail único, CPF validado e Senha armazenada com hash seguro (BCrypt). *(Atendido por esta API)*
4. **Painel de Transparência (Público):** listagem de campanhas ativas exibindo título, meta financeira e valor total arrecadado.
5. **Processo de Doação (`Doador` autenticado):** envio de intenção de doação para campanhas ativas, processada de forma assíncrona via mensageria e Worker.

### Requisitos Técnicos Obrigatórios do Desafio
- **Arquitetura de Microsserviços:** separação em múltiplos microsserviços independentes (ex.: API de Usuários, API de Campanhas/Doações e Worker de Processamento de Doações).
- **Comunicação Assíncrona e Mensageria:** processamento desacoplado de doações via broker (RabbitMQ/Kafka) e Worker consumidor.
- **Orquestração com Kubernetes:** execução em cluster Kubernetes com manifestos `.yaml` (`Deployments`, `Services`, `ConfigMaps`).
- **Observabilidade (Zabbix e Grafana):** exposição de endpoints de saúde (`/health`) e métricas (`/metrics`) para dashboards em tempo real.
- **Pipeline de CI/CD Automatizado:** compilação `.NET`, execução de testes automatizados (xUnit — bônus) e geração da imagem Docker via GitHub Actions.

---

## Papel deste Serviço (`SolidarityConnection.Users`)

No ecossistema **Conexão Solidária**, a **API de Usuários** centraliza a identidade e o acesso dos usuários da plataforma:

- **Cadastro público de doadores:** valida formato e dígitos verificadores de CPF, unicidade de e-mail, aplica hash **BCrypt** na senha, persiste o perfil no **PostgreSQL** e provisiona o usuário com a role `Doador` no **Keycloak** (com compensação automática caso ocorra falha na persistência).
- **Autenticação JWT:** realiza login no Keycloak e retorna o `access_token` JWT utilizado em toda a plataforma.
- **Autorização RBAC:** transforma as roles de realm do Keycloak (`realm_access.roles`) em `ClaimTypes.Role` para proteger rotas administrativas (`GestorONG`) e rotas autenticadas.
- **Observabilidade:** expõe `/health` (verificando a API e a conectividade com o PostgreSQL), `/metrics` (formato Prometheus para Grafana/Zabbix) e **Swagger UI** com suporte a autenticação `Bearer`.

---

## Arquitetura e Tecnologias

### Stack Principal
- **.NET 10 / ASP.NET Core** (C#)
- **Entity Framework Core 10 + PostgreSQL 16**
- **Keycloak 26.1** (OIDC / OAuth2 / JWT / RBAC)
- **BCrypt** (hash de senhas)
- **Swagger / OpenAPI** (documentação interativa)
- **Prometheus (`prometheus-net`) + ASP.NET Core Health Checks**
- **xUnit** (testes unitários e de integração)
- **Docker, Docker Compose, Kubernetes e GitHub Actions**

### Estrutura de Camadas (DDD)
```text
SolidarityConnection.Users/
├── src/
│   ├── SolidarityConnection.Users.Domain/         # Entidade agregada User, enum UserRole, Value Objects (FullName, Email, Cpf, PasswordHash), exceções e Interfaces/
│   ├── SolidarityConnection.Users.Application/    # Casos de uso (RegisterDonor, AuthenticateUser, GetUserProfile, ListUsers), DTOs, exceções e Interfaces/
│   ├── SolidarityConnection.Users.Infrastructure/ # EF Core (PostgreSQL), BCryptPasswordHasher e KeycloakIdentityProviderService
│   └── SolidarityConnection.Users.Api/            # Controllers REST, JWT Bearer, KeycloakRolesClaimsTransformation, GlobalExceptionMiddleware, Swagger, /health e /metrics
├── tests/
│   ├── SolidarityConnection.Users.Domain.Tests/
│   ├── SolidarityConnection.Users.Application.Tests/
│   └── SolidarityConnection.Users.Api.Tests/
├── infra/keycloak/realm-export.json               # Realm solidarity-connection com roles, client e usuário GestorONG pré-configurados
├── k8s/                                           # Manifestos Kubernetes (configmap.yaml, deployment.yaml, service.yaml)
├── .github/workflows/                             # Pipelines de CI (ci.yml) e CD (cd.yml)
├── Dockerfile
└── docker-compose.yml
```

---

## Endpoints e Observabilidade

| Método | Rota | Acesso | Descrição |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/v1/auth/register` | Público | Cadastra novo `Doador` (valida CPF/E-mail, salva hash BCrypt no PostgreSQL e provisiona no Keycloak). |
| `POST` | `/api/v1/auth/login` | Público | Autentica `Doador` ou `GestorONG` no Keycloak e retorna o token JWT. |
| `GET` | `/api/v1/users/me` | Autenticado | Retorna o perfil do usuário autenticado a partir das claims do JWT. |
| `GET` | `/api/v1/users` | `GestorONG` | Lista todos os usuários cadastrados (controle de acesso RBAC). |
| `GET` | `/health` | Público | Health check da API e da conexão com o PostgreSQL. |
| `GET` | `/metrics` | Público | Métricas HTTP e runtime no formato Prometheus (para Grafana/Zabbix). |
| `GET` | `/swagger` | Público | Documentação interativa Swagger UI (com botão **Authorize** para Bearer JWT). |

---

## Como Rodar Localmente

### Pré-requisitos
- **Docker** e **Docker Compose** (recomendado: Docker Desktop).
- **Kubernetes habilitado no Docker Desktop** *(somente se quiser executar no cluster Kubernetes local)*.
- **.NET 10 SDK** *(somente se quiser rodar `dotnet build` / `dotnet test` diretamente na máquina)*.

### Opção 1 — Docker Compose (Mais Rápida)

Na raiz do repositório (`SolidarityConnection.Users`), execute:

```bash
docker compose up --build
```

O Compose sobe automaticamente:
- **PostgreSQL 16** (`postgres:16-alpine`) na porta `5432`
- **Keycloak 26.1** (`quay.io/keycloak/keycloak:26.1`) na porta `8080`, importando automaticamente o realm `solidarity-connection` a partir de `infra/keycloak/realm-export.json`
- **SolidarityConnection.Users API** na porta `5001` (mapeada para `8080` no container)

#### URLs e Credenciais Locais

| Serviço / Recurso | URL | Credenciais / Observação |
| :--- | :--- | :--- |
| **Swagger UI** | `http://localhost:5001/swagger` | Teste todos os endpoints com Bearer JWT |
| **Health Check** | `http://localhost:5001/health` | Deve retornar `200 Healthy` |
| **Métricas Prometheus** | `http://localhost:5001/metrics` | Métricas para coleta do Prometheus/Grafana/Zabbix |
| **Keycloak Console** | `http://localhost:8080` | Admin: `admin` / `admin` (realm: `solidarity-connection`) |
| **Usuário GestorONG (pré-cadastrado)** | `POST /api/v1/auth/login` | `gestor@esperancasolidaria.org` / `Gestor@123` |

Para encerrar os containers:

```bash
docker compose down
```

---

### Opção 2 — Kubernetes Local (`docker-desktop`)

> **Atenção:** antes de executar comandos `kubectl`, confirme que o contexto ativo é o cluster local **`docker-desktop`** e passe `--context docker-desktop` explicitamente para evitar aplicar recursos em clusters remotos.

#### 1. Validar o contexto Kubernetes local
```bash
kubectl config current-context
kubectl --context docker-desktop get nodes
```

#### 2. Buildar a imagem Docker local
```bash
docker build -t solidarity-connection-users-api:latest .
```

#### 3. Criar o namespace `solidary`, o ConfigMap do realm e o Secret local
Os secrets **não** são versionados no Git (`k8s/secret.yaml` está no `.gitignore`). Crie-os dinamicamente no cluster local:

```bash
kubectl --context docker-desktop create namespace solidary --dry-run=client -o yaml | kubectl --context docker-desktop apply -f -

kubectl --context docker-desktop create configmap keycloak-realm-config \
  --namespace solidary \
  --from-file=realm-export.json=infra/keycloak/realm-export.json \
  --dry-run=client -o yaml | kubectl --context docker-desktop apply -f -

kubectl --context docker-desktop create secret generic solidarity-connection-users-secret \
  --namespace solidary \
  --from-literal=ConnectionStrings__DefaultConnection="Host=postgres-service;Port=5432;Database=solidarity_connection_users;Username=postgres;Password=postgres" \
  --from-literal=Keycloak__ClientSecret="solidarity-connection-users-secret" \
  --dry-run=client -o yaml | kubectl --context docker-desktop apply -f -
```

> **Dependências no cluster:** a API espera os serviços `postgres-service:5432` (banco `solidarity_connection_users`) e `keycloak-service:8080` (realm `solidarity-connection`) disponíveis no namespace `solidary`.

#### 4. Aplicar os manifestos da API
```bash
kubectl --context docker-desktop apply -n solidary -f k8s/configmap.yaml
kubectl --context docker-desktop apply -n solidary -f k8s/deployment.yaml
kubectl --context docker-desktop apply -n solidary -f k8s/service.yaml
```

Como `k8s/deployment.yaml` usa `imagePullPolicy: Always` (voltado para registry remoto em produção), ajuste a política apenas no cluster local para usar a imagem buildada localmente:

```bash
kubectl --context docker-desktop patch deployment solidarity-connection-users-api \
  -n solidary \
  -p '{"spec":{"template":{"spec":{"containers":[{"name":"solidarity-connection-users-api","imagePullPolicy":"IfNotPresent"}]}}}}'
```

#### 5. Verificar rollout, pods e acessar localmente
```bash
kubectl --context docker-desktop rollout status deployment/solidarity-connection-users-api -n solidary
kubectl --context docker-desktop get pods,svc -n solidary
```

Para acessar a API em `http://localhost:5001` a partir do Service `ClusterIP`:

```bash
kubectl --context docker-desktop port-forward -n solidary svc/solidarity-connection-users-service 5001:80
```

Valide em seguida `http://localhost:5001/health` e `http://localhost:5001/swagger`.

---

## Testes Automatizados (xUnit)

O projeto possui 3 suítes de testes em `tests/` (`Domain.Tests`, `Application.Tests` e `Api.Tests`). Para executá-las localmente:

```bash
dotnet test --verbosity normal
```

---

## Manifestos Kubernetes e Pipeline de CI/CD

### Manifestos em `k8s/`
- [`k8s/configmap.yaml`](k8s/configmap.yaml): variáveis não sensíveis (`ASPNETCORE_ENVIRONMENT`, `Keycloak__BaseUrl`, `Keycloak__Realm`, `Keycloak__ClientId`, `Keycloak__RequireHttpsMetadata`, `Database__AutoEnsureCreated`).
- [`k8s/deployment.yaml`](k8s/deployment.yaml): 2 réplicas, limites/requests de CPU e memória, `livenessProbe`/`readinessProbe` em `/health` e anotações `prometheus.io/scrape` em `/metrics:8080`.
- [`k8s/service.yaml`](k8s/service.yaml): Service `ClusterIP` (`solidarity-connection-users-service`) expondo porta `80 -> 8080`.

### GitHub Actions (`.github/workflows/`)
- **CI ([`.github/workflows/ci.yml`](.github/workflows/ci.yml)):** acionado em Pull Requests para `main` e execução manual (`workflow_dispatch`). Executa `dotnet restore`, `dotnet build` (Release), `dotnet test` (xUnit) e `docker build`.
- **CD ([`.github/workflows/cd.yml`](.github/workflows/cd.yml)):** acionado em push na branch `main` e execução manual (`workflow_dispatch`). Executa build e testes (.NET 10), publica a imagem no **Amazon ECR**, cria/atualiza o `Secret` no **Amazon EKS** a partir dos GitHub Actions Secrets, aplica os manifestos de `k8s/` e valida o rollout.

#### GitHub Actions Secrets necessários para o CD na AWS

| Secret | Descrição |
| :--- | :--- |
| `AWS_ACCESS_KEY_ID` | Chave de acesso AWS para ECR e EKS. |
| `AWS_SECRET_ACCESS_KEY` | Chave secreta AWS. |
| `AWS_SESSION_TOKEN` | *(Opcional)* Token de sessão temporário (ex.: AWS Academy / Learner Lab). |
| `AWS_REGION` | Região AWS do ECR e EKS (ex.: `us-east-1`). |
| `ECR_REPOSITORY` | Nome do repositório no Amazon ECR (ex.: `solidarity-connection-users-api`). |
| `EKS_CLUSTER_NAME` | Nome do cluster Amazon EKS. |
| `DB_CONNECTION_STRING` | Connection string do PostgreSQL (injetada em `ConnectionStrings__DefaultConnection`). |
| `KEYCLOAK_CLIENT_SECRET` | Client secret do Keycloak (injetada em `Keycloak__ClientSecret`). |

*(Opcional)* Variável de repositório `K8S_NAMESPACE` (padrão: `solidary`).
