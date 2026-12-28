# SolidarityConnection.Users API (SolidarityConnection)

Microsserviço de **Usuários e Autenticação** em **.NET 10**, estruturado com **DDD**, **TDD**, **SOLID** e **Clean Code**, integrado ao **Keycloak (JWT + RBAC)** e **PostgreSQL**.

## Arquitetura

- **`SolidarityConnection.Users.Domain`**: Entidade agregada `User`, enum `UserRole` (`Doador`, `GestorONG`), Value Objects (`FullName`, `Email`, `Cpf` com validação de dígitos verificadores, `PasswordHash`), exceções de domínio e pasta `Interfaces/`.
- **`SolidarityConnection.Users.Application`**: Casos de uso (`RegisterDonorUseCase`, `AuthenticateUserUseCase`, `GetUserProfileUseCase`, `ListUsersUseCase`), DTOs, exceções de aplicação e pasta `Interfaces/`.
- **`SolidarityConnection.Users.Infrastructure`**: Persistência PostgreSQL (EF Core 10), hash de senha com BCrypt (`BCryptPasswordHasher`) e integração com Keycloak (`KeycloakIdentityProviderService` com compensação em caso de falha na persistência).
- **`SolidarityConnection.Users.Api`**: Controllers REST, autenticação JWT Bearer, transformação de roles do Keycloak (`realm_access.roles` -> `ClaimTypes.Role`), tratamento global de exceções (`ProblemDetails`), Swagger UI, `/health` e `/metrics` (Prometheus).

## Endpoints

| Método | Rota | Acesso | Descrição |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/v1/auth/register` | Público | Cadastra novo `Doador` (valida CPF/Email, salva hash BCrypt no PostgreSQL e provisiona no Keycloak). |
| `POST` | `/api/v1/auth/login` | Público | Autentica no Keycloak e retorna `access_token` JWT. |
| `GET` | `/api/v1/users/me` | Autenticado | Retorna perfil do usuário logado. |
| `GET` | `/api/v1/users` | `GestorONG` | Lista todos os usuários cadastrados (RBAC). |
| `GET` | `/health` | Público | Health check da API e PostgreSQL. |
| `GET` | `/metrics` | Público | Métricas Prometheus para Grafana/Zabbix. |

## Como Rodar Localmente (Docker Compose)

```bash
docker compose up --build
```

- **Swagger UI:** `http://localhost:5001/swagger`
- **Keycloak Console:** `http://localhost:8080` (`admin` / `admin`, realm `solidarity-connection` importado automaticamente)
- **Usuário GestorONG pré-cadastrado:** `gestor@esperancasolidaria.org` / `Gestor@123`

## Testes (xUnit)

```bash
dotnet test
```

## Kubernetes e Deploy na AWS (CI/CD via GitHub Actions)

Os secrets **não** são versionados no repositório (`k8s/secret.yaml` está no `.gitignore`). O pipeline de CD ([.github/workflows/cd.yml](.github/workflows/cd.yml)) executa build/testes, publica a imagem no **Amazon ECR**, cria/atualiza o `Secret` no **Amazon EKS** a partir dos **GitHub Actions Secrets** e faz o rollout automático a cada push na `main`.

### GitHub Actions Secrets obrigatórios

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

*(Opcional)* Defina a variável de repositório `K8S_NAMESPACE` (padrão: `solidary`).

### Aplicação manual local (opcional)

```bash
kubectl create namespace solidary --dry-run=client -o yaml | kubectl apply -f -

kubectl create secret generic solidarity-connection-users-secret \
  --namespace solidary \
  --from-literal=ConnectionStrings__DefaultConnection="Host=postgres-service;Port=5432;Database=solidarity_connection_users;Username=postgres;Password=SUA_SENHA" \
  --from-literal=Keycloak__ClientSecret="SEU_CLIENT_SECRET" \
  --dry-run=client -o yaml | kubectl apply -f -

kubectl apply -n solidary -f k8s/configmap.yaml
kubectl apply -n solidary -f k8s/deployment.yaml
kubectl apply -n solidary -f k8s/service.yaml
kubectl get pods -n solidary
```
