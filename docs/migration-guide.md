# .NET Service Container Migration Guide

This guide walks through the complete process of migrating a legacy .NET service to a containerized Kubernetes deployment using NetLift templates.

## Overview

**Estimated time per service: ~2 hours** (down from ~1 day of ad-hoc work)

### Migration Phases

| Phase | Duration | Description |
|-------|----------|-------------|
| 1. Assessment | 15 min | Evaluate the service and identify dependencies |
| 2. Containerization | 30 min | Create Dockerfile and validate local build |
| 3. Kubernetes Manifests | 30 min | Create Helm/Kustomize configs |
| 4. Parity Testing | 30 min | Validate behavior matches legacy |
| 5. Review & Deploy | 15 min | Peer review and production rollout |

---

## Phase 1: Assessment

### Evaluate the Service

1. **Identify the .NET version** — Confirm the service targets .NET 8 or can be upgraded
2. **List dependencies** — Document NuGet packages, external services, databases
3. **Check for file system writes** — Any writes need volume mounts in containers
4. **Identify configuration** — Environment variables, appsettings.json, secrets
5. **Note protocols** — REST, gRPC, or both

### Choose a Template

| Service Type | Template |
|-------------|----------|
| REST-only API | `src/PaymentApi/` |
| REST + gRPC | `src/CatalogApi/` |
| API Gateway | `src/GatewayApi/` |
| Background worker | Extend any template with `IHostedService` |

## Phase 2: Containerization

### Step 2.1: Create the Dockerfile

Copy the template Dockerfile from the closest matching service:

```bash
cp src/CatalogApi/Dockerfile src/YourService/Dockerfile
```

Modify the following:
- Project name in COPY and restore commands
- Assembly name in ENTRYPOINT
- EXPOSE port if different from 8080

### Step 2.2: Verify the Multi-Stage Build

The Dockerfile uses two stages:

**Build stage** (SDK image):
```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
```
- Restores NuGet packages
- Publishes the application in Release mode

**Runtime stage** (chiseled/distroless):
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0-jammy-chiseled AS runtime
```
- Minimal attack surface
- No shell, package manager, or debugging tools
- Non-root user (UID 1001)

### Step 2.3: Build and Test Locally

```bash
# Build the image
docker build -f src/YourService/Dockerfile -t yourservice:test .

# Run and verify
docker run -p 8080:8080 yourservice:test

# Test health endpoint
curl http://localhost:8080/healthz
```

### Step 2.4: Security Validation

Verify the container meets security requirements:

```bash
# Check the user is non-root
docker run --rm yourservice:test whoami
# Should fail (no shell in chiseled image) or return non-root

# Scan for vulnerabilities
trivy image yourservice:test
```

## Phase 3: Kubernetes Manifests

### Step 3.1: Add to Helm Chart

Add a new entry in `helm/netlift/values.yaml`:

```yaml
services:
  yourService:
    name: your-service
    replicas: 2
    image:
      repository: your-service
      tag: latest
    port: 8080
    resources:
      requests:
        cpu: 100m
        memory: 128Mi
      limits:
        cpu: 500m
        memory: 256Mi
    autoscaling:
      enabled: false
      minReplicas: 2
      maxReplicas: 6
      targetCPUUtilization: 70
```

The shared templates in `helm/netlift/templates/` automatically generate Deployment, Service, and HPA resources for each entry.

### Step 3.2: Add to Kustomize Base

Create `kustomize/base/your-service.yaml` following the existing service manifests as a template. Add the filename to `kustomize/base/kustomization.yaml`.

### Step 3.3: Configure Overlays

Update each overlay with appropriate replica counts:
- `kustomize/overlays/dev/`: 1 replica
- `kustomize/overlays/staging/`: 1-2 replicas
- `kustomize/overlays/production/`: 2-3 replicas

## Phase 4: Parity Testing

### Step 4.1: Write Integration Tests

Create a new test class in `tests/NetLift.Tests/`:

```csharp
public class YourServiceTests : IClassFixture<WebApplicationFactory<YourController>>
{
    private readonly HttpClient _client;

    public YourServiceTests(WebApplicationFactory<YourController> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetEndpoint_ReturnsExpectedData()
    {
        var response = await _client.GetAsync("/api/your-endpoint");
        response.EnsureSuccessStatusCode();
        // Assert response matches legacy behavior
    }
}
```

### Step 4.2: Run Parity Tests

```bash
dotnet test tests/NetLift.Tests --filter "FullyQualifiedName~YourService"
```

### Step 4.3: Run Load Tests

Update `tests/k6/rest-load-test.js` to include your service's endpoints, then:

```bash
k6 run tests/k6/rest-load-test.js -e BASE_URL=http://localhost:8080
```

Verify p99 latency is under 500ms and error rate is under 1%.

## Phase 5: Review & Deploy

### Step 5.1: Peer Review Checklist

- [ ] Dockerfile follows multi-stage pattern
- [ ] Non-root user configured
- [ ] Read-only root filesystem with /tmp volume
- [ ] All capabilities dropped
- [ ] Health check endpoints working
- [ ] Resource limits configured
- [ ] xUnit parity tests pass
- [ ] k6 load tests meet thresholds
- [ ] Helm values.yaml updated
- [ ] Kustomize overlays updated for all environments

### Step 5.2: Deploy

Follow the [Runbook](runbook.md) for deployment and rollback procedures.

### Step 5.3: Post-Deploy Verification

1. Verify pods are running and healthy
2. Run smoke tests against the deployed service
3. Monitor error rates for 30 minutes
4. Update the migration tracking spreadsheet

---

## Appendix: Common Issues

### Service Can't Write to Filesystem

Add an EmptyDir volume mount for the required path in the deployment spec. Never disable `readOnlyRootFilesystem`.

### gRPC Services Need HTTP/2

Ensure Kestrel is configured for HTTP/2 in `Program.cs` or `appsettings.json`. The Kubernetes Service must use the correct protocol annotation.

### NuGet Restore Failures in Docker

If your service uses a private NuGet feed, add a `nuget.config` to the build stage and pass credentials as build args (never bake credentials into the image).
