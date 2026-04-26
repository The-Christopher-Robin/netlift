# NetLift: .NET Container Migration Toolkit for Kubernetes

[![CI](https://github.com/The-Christopher-Robin/netlift/actions/workflows/ci.yml/badge.svg)](https://github.com/The-Christopher-Robin/netlift/actions/workflows/ci.yml)

A comprehensive toolkit for migrating legacy ASP.NET Core services to containerized Kubernetes deployments. NetLift provides production-ready templates, hardened Dockerfiles, Helm charts, Kustomize overlays, and automated test suites that reduce per-service migration time from ~1 day of ad-hoc work to under 2 hours.

## Architecture

```
netlift/
├── src/                          # 9 ASP.NET Core services (.NET 8)
│   ├── CatalogApi/               # Product catalog (REST + gRPC)
│   ├── OrderApi/                 # Order management (REST + gRPC)
│   ├── PaymentApi/               # Payment processing
│   ├── UserApi/                  # User management
│   ├── NotificationApi/          # Notification service
│   ├── GatewayApi/               # API gateway
│   ├── InventoryApi/             # Inventory tracking
│   ├── ReportingApi/             # Reporting & analytics
│   └── SearchApi/                # Search & autocomplete
├── tests/
│   ├── NetLift.Tests/            # xUnit integration tests
│   └── k6/                       # k6 load test scripts
├── helm/netlift/                 # Helm chart with templates
├── kustomize/
│   ├── base/                     # Base Kubernetes manifests
│   └── overlays/                 # Environment-specific overlays
│       ├── dev/
│       ├── staging/
│       └── production/
├── .github/workflows/            # GitHub Actions CI
└── docs/                         # Migration guides & runbooks
```

## Services

| Service | Port | Protocol | Description |
|---------|------|----------|-------------|
| CatalogApi | 8080 | REST + gRPC | Product catalog CRUD |
| OrderApi | 8080 | REST + gRPC | Order lifecycle management |
| PaymentApi | 8080 | REST | Payment processing & refunds |
| UserApi | 8080 | REST | User account management |
| NotificationApi | 8080 | REST | Multi-channel notifications |
| GatewayApi | 8080 | REST | API gateway & health aggregation |
| InventoryApi | 8080 | REST | Stock tracking & low-stock alerts |
| ReportingApi | 8080 | REST | Sales & inventory reports |
| SearchApi | 8080 | REST | Full-text search & autocomplete |

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker](https://docs.docker.com/get-docker/) (for container builds)
- [Helm 3](https://helm.sh/docs/intro/install/) (for chart deployments)
- [kubectl](https://kubernetes.io/docs/tasks/tools/) (for Kustomize overlays)
- [k6](https://k6.io/docs/getting-started/installation/) (for load tests)

## Quick Start

### Build All Services

```bash
dotnet build NetLift.sln
```

### Run Tests

```bash
dotnet test NetLift.sln --verbosity normal
```

### Run a Single Service

```bash
dotnet run --project src/CatalogApi
```

### Build Docker Images

```bash
# Build all images from the repo root
docker build -f src/CatalogApi/Dockerfile -t netlift/catalog-api:latest .
docker build -f src/OrderApi/Dockerfile -t netlift/order-api:latest .
# ... repeat for each service
```

### Deploy with Helm

```bash
helm install netlift helm/netlift --namespace netlift --create-namespace
```

### Deploy with Kustomize

```bash
# Development
kubectl apply -k kustomize/overlays/dev

# Staging
kubectl apply -k kustomize/overlays/staging

# Production
kubectl apply -k kustomize/overlays/production
```

### Run k6 Load Tests

```bash
k6 run tests/k6/rest-load-test.js
k6 run tests/k6/grpc-load-test.js
```

## Container Hardening

All Dockerfiles follow security best practices:

- **Multi-stage builds**: SDK for build, chiseled runtime for production
- **Distroless/chiseled images**: Minimal attack surface (`mcr.microsoft.com/dotnet/aspnet:8.0-jammy-chiseled`)
- **Non-root execution**: Containers run as UID 1001
- **Read-only root filesystem**: Enforced via `securityContext.readOnlyRootFilesystem: true`
- **Dropped capabilities**: All Linux capabilities dropped
- **No privilege escalation**: `allowPrivilegeEscalation: false`

## CI/CD

GitHub Actions pipeline includes:
- Solution build & xUnit test execution
- Docker image builds for all 9 services (matrix strategy)
- Helm chart linting

## Documentation

- [Migration Guide](docs/migration-guide.md) — Step-by-step process for migrating a .NET service
- [Runbook](docs/runbook.md) — Operational procedures for image hardening, rollout, and rollback

## License

MIT
