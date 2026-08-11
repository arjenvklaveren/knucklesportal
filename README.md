# Knuckles Portal

Knuckles Portal is a full-stack web application with a React/Vite frontend and a .NET 9 API backend. The API serves component and skill data from PostgreSQL, and the frontend consumes those endpoints through Redux Toolkit Query.

## Repository Layout

| Path | Description |
| --- | --- |
| `knucklesportalweb/` | React 19, TypeScript, Vite, Tailwind CSS, PIE component library frontend. |
| `knucklesportalapi/KnucklesPortalApi.Main/` | ASP.NET Core minimal API entry point, endpoint registration, Swagger, and CORS. |
| `knucklesportalapi/KnucklesPortalApi.Core/` | Domain models, interfaces, and application services. |
| `knucklesportalapi/KnucklesPortalApi.Infrastructure/` | PostgreSQL data access using Dapper and Npgsql. |
| `knucklesportalapi/KnucklesPortalApi.Tests/` | xUnit unit tests for API services. |
| `knucklesportalapi/AspireOrchestrator/` | .NET Aspire app host for running the API and frontend together locally. |
| `.github/workflows/github-actions-ci.yml` | CI/CD workflow that builds Docker images, pushes them to ECR, and deploys to EKS. |
| `jobs/` | Kubernetes manifests for the web/API services. |

## Prerequisites

- Node.js 22 or newer
- npm
- .NET SDK 9
- PostgreSQL-compatible database
- Docker, if building container images locally

## Configuration

The API requires `ConnectionStrings:PORTALDB_CONNECTION_STRING`. Database migrations are applied by the separate `KnucklesPortalApi.Migrations` executable, not by API startup.

For local development, configure the connection string with .NET user secrets:

```powershell
dotnet user-secrets set "ConnectionStrings:PORTALDB_CONNECTION_STRING" "Host=localhost;Port=5432;Database=knucklesportal;Username=postgres;Password=postgres" --project knucklesportalapi/KnucklesPortalApi.Main/knucklesportalapi.csproj
```

The frontend uses `VITE_API_URL` when it needs to call an API on a different origin. If this variable is not set, API calls default to `/api`.

Example frontend environment file at `knucklesportalweb/.env.local`:

```env
VITE_API_URL=http://localhost:8080
```

## Run Locally

### Option 1: Run With Aspire

The Aspire app host starts the API and the Vite dev server together, and passes the API URL to the frontend.
It also runs the migrations project first and waits for it to complete before starting the API.

```powershell
dotnet run --project knucklesportalapi/AspireOrchestrator/AspireOrchestrator.csproj
```

### Option 2: Run Services Separately

Start the API:

```powershell
dotnet run --project knucklesportalapi/KnucklesPortalApi.Main/knucklesportalapi.csproj
```

Start the frontend in a separate terminal:

```powershell
cd knucklesportalweb
npm install
npm run dev
```

The Vite development server runs on `http://localhost:5173` by default.

## API

The API exposes endpoints under `/api`:

| Endpoint | Description |
| --- | --- |
| `GET /api/components` | Returns all components. |
| `GET /api/skills` | Returns all skills. |

Swagger UI is enabled when the API runs and is available at `/swagger`.

## Frontend Commands

Run these from `knucklesportalweb/`:

```powershell
npm install
npm run dev
npm run build
npm run lint
npm run test
npm run preview
```

## Backend Commands

Run these from the repository root:

```powershell
dotnet restore knucklesportalapi/KnucklesPortalApi.Main/knucklesportalapi.csproj
dotnet build knucklesportalapi/KnucklesPortalApi.Main/knucklesportalapi.csproj
dotnet test knucklesportalapi/KnucklesPortalApi.Tests/KnucklesPortalApi.Tests.csproj
```

## Docker

Build the frontend image:

```powershell
docker build --build-arg VITE_API_URL=http://localhost:8080 -t knucklesportal-web -f knucklesportalweb/Dockerfile knucklesportalweb
```

Build the API image:

```powershell
docker build -t knucklesportal-api -f knucklesportalapi/Dockerfile knucklesportalapi
```

The frontend Docker image serves the Vite build through Nginx. Requests to `/api/` are proxied to `http://knucklesportal-api:8080`, which matches the Kubernetes service name.

## Deployment

The GitHub Actions workflow deploys on pushes to `main` and through manual `workflow_dispatch` runs. It:

1. Builds the frontend and API Docker images.
2. Pushes both images to Amazon ECR.
3. Syncs the PostgreSQL connection string into the `knucklesportal-db` Kubernetes secret.
4. Runs `jobs/migration-job.yml` as a separate pod with the newly built API image tag injected by `kubectl set image --local`.
5. Waits for the migration job to complete successfully.
6. Applies `jobs/deployment.yml` with the newly built image tags injected by `kubectl set image --local`.
7. Applies `jobs/service.yml` to the EKS cluster.

Run migrations manually before deploying API pods, replacing `<api-image>` with the API image being deployed:

```powershell
kubectl delete job knucklesportal-api-migrations --ignore-not-found --wait=true
kubectl set image -f jobs/migration-job.yml migrations=<api-image> --local -o yaml | kubectl apply -f -
kubectl wait --for=condition=complete job/knucklesportal-api-migrations --timeout=180s
```

Required repository secrets:

| Secret | Description |
| --- | --- |
| `AWS_ACCESS_KEY_ID` | AWS access key used by the deployment workflow. |
| `AWS_SECRET_ACCESS_KEY_ID` | AWS secret access key used by the deployment workflow. |
| `PORTALDB_CONNECTION_STRING` | Production PostgreSQL connection string. |

## Notes

- The API currently targets `.NET 9` and uses ASP.NET Core minimal APIs.
- Database migrations run through the separate migrations executable in a Kubernetes Job before API deployment, so the configured database user must be able to apply schema changes.
- The frontend has a more specific README at `knucklesportalweb/README.md`, but this root README is the repository-level entry point.
