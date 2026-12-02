# SocialScale — scale lab roadmap

Phase 1 (done) is a working Instagram-style MVP with a **pull-model feed** and infrastructure stubs for Redis and Kafka. Use the exercises below to practice real scale patterns.

## Current architecture (Phase 1)

- API: .NET 10, JWT auth, EF Core + PostgreSQL
- Feed: SQL query of posts from followed users + self
- Media: MinIO (S3-compatible)
- Compose: postgres, redis, kafka, minio, api, web, nginx
- Redis and Kafka are **running but unused** by application code on purpose

## Phase 2 — Redis caching

Goal: cut repeated DB reads for hot paths.

Exercises:

1. Add `StackExchange.Redis` and connect with `Redis__Connection`.
2. Cache-aside for `GET /api/v1/users/{username}` (TTL 30–60s). Invalidate on profile update and follow/unfollow.
3. Cache home feed pages for a user (`feed:{userId}:p{page}`) with short TTL (10–30s).
4. Store follower/following counters in Redis hashes; reconcile periodically from Postgres.
5. Add a `/api/v1/health/redis` check and document cache hit/miss metrics (simple logs are fine).

Success check: repeat profile/feed requests show fewer SQL queries in logs.

## Phase 3 — Kafka feed fan-out

Goal: move from pull feed to async write-time fan-out.

Exercises:

1. Publish `post.created` and `user.followed` events to Kafka topics.
2. Add a worker project (`SocialScale.Worker`) that consumes events.
3. Maintain a per-user timeline store (Redis ZSET or a `FeedItems` table).
4. Change `GET /api/v1/feed` to read the precomputed timeline.
5. Compare latency and write amplification for celebrity accounts (many followers).

Success check: creating a post updates followers’ feeds without the feed endpoint scanning all posts.

## Phase 4 — CDN / media edge caching

Goal: treat images as a cacheable edge asset.

Exercises:

1. Serve MinIO objects through nginx (already stubbed at `/socialscale/`) with stronger `Cache-Control`.
2. Add image variants (thumb / feed / original) on upload.
3. Put a CDN (Cloudflare, CloudFront, or a second nginx “edge” container) in front of object URLs.
4. Measure origin vs edge hit rates.

Success check: repeated image loads are served from cache headers / CDN, not re-fetched as uncacheable API responses.

## Phase 5 — Kubernetes + load balancing

Goal: run multiple API replicas behind a Service/Ingress.

Exercises:

1. Convert compose services to Deployments/Services in `infra/k8s/`.
2. Run API with 2+ replicas and an Ingress / nginx load balancer.
3. Add readiness/liveness probes (`/api/v1/health`).
4. Configure HPA on CPU or custom RPS metrics.
5. Observe sticky vs non-sticky sessions (JWT means sticky sessions should be unnecessary).

Success check: kill one API pod and traffic continues; scale out under load.

## Suggested order of attack

Redis → Kafka worker/timeline → media CDN headers → Kubernetes.

Keep each phase mergeable on its own branch (`feature/phase-2-redis`, etc.).
