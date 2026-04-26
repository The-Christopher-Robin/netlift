# NetLift Operations Runbook

This runbook covers the operational procedures for managing NetLift services in Kubernetes. It is designed so that any team member can execute these procedures without the original author present.

## Table of Contents

1. [Pre-Migration Checklist](#pre-migration-checklist)
2. [Image Hardening](#image-hardening)
3. [Rollout Procedures](#rollout-procedures)
4. [Rollback Procedures](#rollback-procedures)
5. [Health Checks & Monitoring](#health-checks--monitoring)
6. [Troubleshooting](#troubleshooting)

---

## Pre-Migration Checklist

Before migrating a service, verify:

- [ ] Service builds successfully with `dotnet build`
- [ ] All xUnit parity tests pass with `dotnet test`
- [ ] Dockerfile builds locally with `docker build`
- [ ] Container starts and responds to `/healthz`
- [ ] k6 load tests pass baseline thresholds
- [ ] Helm chart lints without errors (`helm lint`)
- [ ] Peer review completed on all Dockerfile and manifest changes

## Image Hardening

### Base Image Selection

All services use the chiseled (distroless) variant:

```
mcr.microsoft.com/dotnet/aspnet:8.0-jammy-chiseled
```

This image contains only the .NET runtime and required system libraries — no shell, package manager, or debugging tools.

### Security Controls

Each Dockerfile enforces:

| Control | Implementation |
|---------|---------------|
| Non-root user | `USER 1001` directive in Dockerfile |
| Read-only FS | `readOnlyRootFilesystem: true` in pod spec |
| No privilege escalation | `allowPrivilegeEscalation: false` |
| Dropped capabilities | `capabilities.drop: ["ALL"]` |
| Minimal image | Chiseled base with no shell |
| Tmp volume | EmptyDir mounted at `/tmp` for write needs |
| Diagnostics disabled | `COMPlus_EnableDiagnostics=0` |

### Scanning

Run Trivy before pushing any image:

```bash
trivy image netlift/catalog-api:latest --severity HIGH,CRITICAL
```

Fail the deployment if any HIGH or CRITICAL CVEs are found.

## Rollout Procedures

### Standard Deployment (Helm)

```bash
# Update image tag in values.yaml or override via --set
helm upgrade netlift helm/netlift \
  --namespace netlift \
  --set services.catalogApi.image.tag=v1.2.3

# Verify rollout status
kubectl rollout status deployment/catalog-api -n netlift
```

### Standard Deployment (Kustomize)

```bash
# Update image in the overlay kustomization.yaml, then apply
kubectl apply -k kustomize/overlays/production

# Monitor rollout
kubectl rollout status deployment/catalog-api -n netlift-production
```

### Canary Deployment

For high-risk changes, use a canary strategy:

1. Deploy the new version with 1 replica alongside the existing deployment
2. Monitor error rates and latency for 15 minutes
3. If metrics are healthy, scale up the new version and scale down the old one
4. If metrics degrade, scale down the canary immediately

```bash
# Scale canary to 1
kubectl scale deployment/catalog-api-canary --replicas=1 -n netlift

# Monitor for 15 minutes, then promote
kubectl scale deployment/catalog-api --replicas=3 -n netlift
kubectl delete deployment/catalog-api-canary -n netlift
```

### Verification After Rollout

1. Check all pods are running: `kubectl get pods -n netlift -l app.kubernetes.io/part-of=netlift`
2. Verify health endpoints respond: `curl http://<service>/healthz`
3. Run smoke tests: `k6 run tests/k6/rest-load-test.js --duration 30s --vus 5`
4. Check logs for errors: `kubectl logs -l app=catalog-api -n netlift --tail=50`

## Rollback Procedures

### Immediate Rollback (Kubernetes)

```bash
# Roll back to the previous revision
kubectl rollout undo deployment/catalog-api -n netlift

# Roll back to a specific revision
kubectl rollout undo deployment/catalog-api --to-revision=2 -n netlift

# Verify rollback completed
kubectl rollout status deployment/catalog-api -n netlift
```

### Helm Rollback

```bash
# List release history
helm history netlift -n netlift

# Roll back to previous release
helm rollback netlift -n netlift

# Roll back to a specific revision
helm rollback netlift 3 -n netlift
```

### When to Rollback

Trigger an immediate rollback if:

- Error rate exceeds 1% for more than 2 minutes
- p99 latency exceeds 500ms for more than 5 minutes
- Health check failures on > 50% of pods
- Any data corruption or security issues observed

## Health Checks & Monitoring

### Endpoints

All services expose:

- `GET /healthz` — Liveness probe (returns 200 if the process is alive)
- Kubernetes probes are configured with:
  - Liveness: `initialDelaySeconds: 10`, `periodSeconds: 15`
  - Readiness: `initialDelaySeconds: 5`, `periodSeconds: 10`

### Monitoring Commands

```bash
# Check pod health across all services
kubectl get pods -n netlift -o wide

# View resource usage
kubectl top pods -n netlift

# Check HPA status
kubectl get hpa -n netlift

# Stream logs for a specific service
kubectl logs -f -l app=catalog-api -n netlift

# Describe a problematic pod
kubectl describe pod <pod-name> -n netlift
```

## Troubleshooting

### Pod Stuck in CrashLoopBackOff

1. Check logs: `kubectl logs <pod-name> -n netlift --previous`
2. Verify the image exists and is pullable
3. Check resource limits aren't too restrictive
4. Verify environment variables in ConfigMap

### Pod Stuck in Pending

1. Check node resources: `kubectl describe nodes`
2. Verify resource requests don't exceed node capacity
3. Check for PVC binding issues if applicable

### Image Pull Errors

1. Verify image exists: `docker pull <image>`
2. Check image pull secrets are configured
3. Verify registry authentication

### Read-Only Filesystem Errors

If a service needs to write temporary files:

1. Verify `/tmp` volume mount is present in the deployment
2. Add additional EmptyDir volumes for other write paths
3. Never disable `readOnlyRootFilesystem` — add explicit volume mounts instead

### gRPC Connection Issues

1. Verify HTTP/2 is enabled on the service
2. Check that gRPC ports are correctly exposed
3. Test with `grpcurl`: `grpcurl -plaintext localhost:8080 list`
