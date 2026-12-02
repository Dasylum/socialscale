# Kubernetes placeholders (Phase 5)

Add manifests here when you reach Phase 5 of [SCALE-ROADMAP.md](../../docs/SCALE-ROADMAP.md):

- `namespace.yaml`
- `postgres.yaml` (or use a managed DB)
- `redis.yaml`
- `kafka.yaml`
- `minio.yaml`
- `api-deployment.yaml` + `api-service.yaml`
- `web-deployment.yaml` + `web-service.yaml`
- `ingress.yaml`
- `api-hpa.yaml`

Start from the working Docker Compose topology, then split stateful services carefully.
