# SocialScale

Instagram-style social app built as a **hands-on scale lab**: .NET 10 API + React (Vite), with Docker Compose wiring for PostgreSQL, Redis, Kafka, MinIO, and nginx.

Repo: [github.com/Dasylum/socialscale](https://github.com/Dasylum/socialscale)

## What's in Phase 1

- Sign up / sign in (ASP.NET Identity + JWT)
- Profiles, search, follow / unfollow
- Friends = mutual follows
- Photo posts (MinIO), home feed (SQL pull model), likes
- Redis + Kafka containers ready for later phases (not used by app code yet)

See [docs/SCALE-ROADMAP.md](docs/SCALE-ROADMAP.md) for Redis, Kafka fan-out, CDN, and Kubernetes exercises.

## Quick start (Docker)

Requires Docker Desktop / Compose.

```bash
docker compose up --build
```

Open http://localhost:8080

Demo users (password `Password123!`):

- `alice`
- `bob`
- `cara`

Alice and Bob already follow each other (friends).

## Local development (without full Compose)

### API

1. Run Postgres + MinIO (Compose services are fine):

```bash
docker compose up postgres minio -d
```

2. Start the API:

```bash
cd api
dotnet run --project SocialScale.Api --urls http://localhost:5080
```

Swagger: http://localhost:5080/swagger

### Web

```bash
cd web
npm install
npm run dev
```

Vite proxies `/api` to `http://localhost:5080`.

## Project layout

```
api/          .NET 10 solution (Api, Application, Domain, Infrastructure)
web/          React + TypeScript + Vite
infra/nginx/  reverse proxy / LB practice
infra/k8s/    Phase 5 placeholders
docs/         scale roadmap
```

## Security notes (lab only)

- JWT access tokens are stored in `localStorage` for demo convenience. That is XSS-sensitive; do not copy this pattern into production without review.
- Default secrets in `appsettings.json` / Compose are for local learning only.

## API surface (v1)

| Method | Path | Purpose |
|--------|------|---------|
| POST | `/api/v1/auth/register` | Register |
| POST | `/api/v1/auth/login` | Login |
| GET | `/api/v1/users/search?q=` | Search users |
| GET | `/api/v1/users/{username}` | Profile |
| POST/DELETE | `/api/v1/users/{id}/follow` | Follow / unfollow |
| GET | `/api/v1/users/{id}/followers\|following\|friends` | Social graph |
| GET | `/api/v1/feed` | Home feed |
| POST | `/api/v1/posts` | Create post (multipart) |
| POST/DELETE | `/api/v1/posts/{id}/likes` | Like / unlike |
