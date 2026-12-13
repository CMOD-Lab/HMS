# Deployment Guide — HMS_Container (Clinic Management System)

This guide covers running the Clinic Management System (a .NET Framework 4.5.2 ASP.NET Web Forms application) as a container and deploying it to Azure AKS.

**Important — this application is a Windows container.** It is built with .NET Framework 4.5.2 and runs on IIS. The container must run on a **Windows Server host** (a Windows node pool in AKS, or a Windows host for Docker Compose). It cannot be built or deployed to Linux machines or Linux node pools.

---

## 1. Prerequisites

### For building and pushing
- **Docker** (with Windows containers enabled) — on a Windows host
- **Azure CLI** — used to log in to Azure Container Registry (ACR) and to fetch AKS credentials
- **kubectl** — used to apply the Kubernetes manifests
- **An Azure subscription** with an Azure Container Registry and an AKS cluster that has a **Windows node pool**

### Required Azure resources
- An **Azure Container Registry** (for example `hmscontaineracr`)
- An **Azure Kubernetes Service** cluster with a Windows node pool (virtual machines running Windows Server, or AKS-managed Windows nodes). The default AKS node pool is Linux; a Windows node pool with the `kubernetes.io/os: windows` label and taints is required. The in-repo manifests set `nodeSelector: { kubernetes.io/os: windows }`, so the AKS Windows node pool must tolerate the node taints.
- A **SQL Server** database for the clinic data (the application reads `DB_CONNECTION_STRING`)
- A **Redis** instance for session state (the application reads `REDIS_CONNECTION_STRING`)

### Azure CLI checks
```bash
az login
az account show
```

### kubectl + AKS configuration
```bash
az aks get-credentials --resource-group <RESOURCE_GROUP> --name <CLUSTER_NAME>
kubectl cluster-info
```

---

## 2. Local setup with Docker Compose

This application cannot run in a Linux-only environment; Docker Compose must run on a **Windows host with Docker Desktop**.

```bash
docker compose build
DB_CONNECTION_STRING="Server=<sql-host>,1433;Database=<database>;User Id=<user>;Password=<password>" \
REDIS_CONNECTION_STRING="<redis-host>:6379,abortConnect=false,ssl=true" \
  docker compose up -d
```

The service listens on port 80 inside the container and is published on port 80 on the host. The `/health` endpoint is the health check; it is documented in section 5.

No local volumes are used: the application stores no local state. All configuration comes from the environment.

---

## 3. Building and pushing the image

### `scripts/build-push.sh` (Linux / macOS) and `scripts/build-push.bat` (Windows)

Both scripts:
1. ask for the target registry (1 = Azure Container Registry for Azure_AKS, 2 = Docker Hub),
2. ask only for the details of the chosen registry (ACR name, or Docker Hub username/password),
3. ask for the image tag (empty = `latest`), and sanitize the name and tag (lowercase; non `[a-z0-9]` characters become `-`; leading/trailing hyphens removed),
4. log in (`az acr login --name <acr>` for Azure, or `docker login` for Docker Hub),
5. build the image with `docker build -f Dockerfile -t <registry>/<repo>:<tag> .`, and
6. push it.

Usage:
```bash
./scripts/build-push.sh
```

Output image naming: `${REGISTRY}/hms-container:<tag>` (for example `myregistry.azurecr.io/hms-container:latest`).

---

## 4. Deploying to Azure AKS

### Deploy steps
```bash
./scripts/deploy-image.sh
```
The script asks for the Azure resource group, the AKS cluster name, the full image URI, and the two credentials (read silently). It:
1. configures `kubectl` with `az aks get-credentials --resource-group <RG> --name <CLUSTER>`,
2. checks connectivity (`kubectl cluster-info`),
3. replaces the `{{IMAGE_URI}}` placeholder in `kubernetes/deployment.yaml`,
4. applies the namespace,
5. creates the `hms-container-secrets` Secret with `kubectl create secret generic ... --dry-run=client -o yaml | kubectl apply -f -` (one key per credential),
6. applies the deployment, service and ingress,
7. waits for the rollout with `kubectl rollout status deployment/hms-container -n hms-container`,
8. lists pods, services and ingress, and
9. prints the application URL from the ingress (plus rollback instructions on failure).

The equivalent Windows script is `scripts/deploy-image.bat`.

### Manifests
| File | Purpose |
| --- | --- |
| `kubernetes/namespace.yaml` | Creates the `hms-container` namespace (label `name: hms-container`) |
| `kubernetes/deployment.yaml` | Two replicas of the container on Windows nodes (`nodeSelector: kubernetes.io/os: windows`), a Container Port 80, env from the `hms-container-secrets` Secret, resource limits (requests 250m/512Mi, limits 500m/1Gi), liveness/readiness probes on `/health` |
| `kubernetes/service.yaml` | `hms-container-service` ClusterIP service, port 80 → container port 80 |
| `kubernetes/ingress.yaml` | `hms-container-ingress` with the `kubernetes.io/ingress.class: azure/application-gateway` annotation; host `hms-container.example.com`, path `/` (Prefix) → the service |

The image URI is a `{{IMAGE_URI}}` placeholder in `deployment.yaml` that the deploy script replaces before applying the manifests.

### Failure / rollback
```bash
kubectl rollout undo deployment/hms-container -n hms-container
```

---

## 5. Configuration management and environment variables

The application reads its configuration from environment variables (no plain credentials are tracked in source):

| Variable | Source | Required | Description |
| --- | --- | --- | --- |
| `DB_CONNECTION_STRING` | Environment / `hms-container-secrets` | yes | SQL Server connection string, e.g. `Server=<host>,1433;Database=<db>;User Id=<user>;Password=<password>`. Read first from the environment by the application (`DBProject.DAL.ClinicManagement` ... `myDAL` reads `DB_CONNECTION_STRING`, falling back to the `sqlCon1` connection string in `Web.config`). |
| `REDIS_CONNECTION_STRING` | Environment / `hms-container-secrets` | yes | Redis connection string. Read by `DBProject.DAL.RedisSessionStateSettings.GetConnectionString()` for the Redis session state provider. |

The `Web.config` `connectionStrings` entry is intentionally left empty; the Dockerfile never bakes in credentials.

---

## 6. Security considerations

- **No credentials in source.** Both connection strings live only in the environment (and in the Kubernetes Secret). The `sqlCon1` connection string in `Web.config` is empty.
- **Secrets.** The `hms-container-secrets` Secret holds both keys. In production, prefer Azure Key Vault (Secrets Store CSI driver) or an external secrets manager over a plain Kubernetes Secret.
- **Windows image.** The container runs on Windows Server; this requires the container host and the node pool to be Windows-enabled. Never deploy the image to Linux nodes.
- **Non-root equivalent.** Windows containers do not support Linux-style non-root UIDs; the IIS worker process runs under the built-in default user of the base image.
- **Health endpoint.** `/health` answers a small JSON status and is safe to probe; it exposes no application data.
- **TLS.** Terminate TLS at the ingress controller (Azure Application Gateway) in front of the application; the app listens on HTTP port 80 inside the container (standard for the Windows image).
- **Network policy.** Apply a restrictive NetworkPolicy so the deployment reaches only the SQL Server and Redis endpoints.
- **Callbacks.** In production, restrict outbound HTTPS with the ingress and firewall rules; do not expose port 80 of the application directly to the internet without the ingress controller.

## 7. Scaling and management (AKS)

- **HPA:**
```bash
kubectl autoscale deployment/hms-container -n hms-container --min=2 --max=10 --cpu-percent=70
```
- **Rolling update:**
```bash
kubectl set image deployment/hms-container hms-container=<registry>/hms-container:<tag> -n hms-container
kubectl rollout status deployment/hms-container -n hms-container
```
- **Rollback:**
```bash
kubectl rollout undo deployment/hms-container -n hms-container
```
- **Logs:**
```bash
kubectl logs deployment/hms-container -n hms-container
```

Use AKS-managed Windows node pools (or VMSS-managed node pools) with `kubernetes.io/os: windows` labels for the Windows pods; Linux NODE pools must not receive the deployment.

---

## 8. `.NET` notes

- **Runtime.** IIS (ASP.NET 4.5.2) inside a Windows container; the image's default command boots the container and IIS listens on port 80. `ASPNETCORE_ENVIRONMENT=Production` is set but is inert for .NET Framework.
- **Kestrel / ASP.NET Core.** Not used — the app is Web Forms on .NET Framework, not ASP.NET Core.
- **Garbage collector.** The workstation GC is the default in containers; a server GC (`COMPlus_gcServer=1`) may be configured as a deployment-level override, but the limits (1 GiB) are more restrictive than a typical server-GC deployment.
- **Monitoring.** Application Insights is wired through `ApplicationInsights.config` in the root of the site; its connection string is set in the environment, not in the tracked file.
- **Culture / time zone.** The container runs with the image default locale and timezone.
- **Data protection.** `MachineKey` settings in `Web.config` should come from the environment in production; allowlist keys are set at deploy time, not in source.
- **Health endpoint.** `GET /health` returns JSON `{"status":"Healthy","timestamp":"..."}`; it is the liveness/readiness probe path in `kubernetes/deployment.yaml`.
- **Networking.** The app is a stateless HTTP application; all state lives in SQL Server and Redis.

## 9. Troubleshooting

- **Pods stuck in Pending.** Check the node labels and taints: `kubectl get nodes`. The deployment needs a Windows node pool (`kubernetes.io/os: windows`); Linux nodes will not schedule the pods.
- **Pods in CrashLoopBackOff.** Check logs: `kubectl logs <pod> -n hms-container`. Verify `DB_CONNECTION_STRING` / `REDIS_CONNECTION_STRING` (from the Secret) actually point at reachable SQL/Redis. The app threw on a missing value, so a missing secret would prevent it from serving.
- **Service unreachable.** `kubectl get svc -n hms-container`, `kubectl get endpoints -n hms-container`. The selector is `app: hms-container`.
- **Ingress 503 / no route.** `kubectl get ingress -n hms-container`, then verify the Azure Application Gateway Ingress Controller is installed and healthy in the cluster.
- **Health probe failing.** `GET /health` returns a JSON status. Verify the container can reach the port 80 inside the pod.
- **Connection string errors.** Verify `sqlCon1` is empty in tracked `Web.config` and that `DB_CONNECTION_STRING` is set at runtime (and that Redis is reachable).

## 10. Troubleshooting — Windows-specific notes

- **Node pool must be Windows.** Windows containers require a Windows node pool; otherwise the pod cannot be scheduled.
- **Storage and ACR.** Windows images are stored in the ACR; the node pool needs the ACR's credentials (via `acr`-connected kubelet or an `imagePullSecret`).
- **Base image.** `mcr.microsoft.com/dotnet/framework/aspnet:4.5.2` — the job-named base image. Note that MCR does not publish 4.5.x tags (available tags start at 4.6.2); this is a known gap to resolve before production deployment (see the transformation report).
