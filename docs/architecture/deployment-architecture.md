# ConcurrentInventory — Deployment Architecture

> Status: roadmap. Do not describe planned infrastructure as deployed.

## Development environment
Record the actual .NET SDK, SQL Server edition, local ports, environment variables and Docker services here. Never commit secrets or connection strings.

## Initial topology

```mermaid
flowchart TB
    Client[API Client] --> API[ASP.NET Core API]
    API --> DB[(SQL Server)]
```

## Future multi-instance topology

```mermaid
flowchart TB
    Client[API Clients] --> LB[Reverse Proxy / Load Balancer]
    LB --> A1[API Instance 1]
    LB --> A2[API Instance 2]
    A1 --> DB[(SQL Server)]
    A2 --> DB
```

Multiple API instances alone do not provide end-to-end high availability. Database availability, network dependencies, health checks, monitoring, configuration and failover also matter.

## Areas to evaluate

| Area | Possible approach | Status |
|---|---|---|
| Containerization | Docker | To verify |
| HTTP load balancing | NGINX or another reverse proxy | Planned |
| Orchestration | Kubernetes or managed container hosting | Planned |
| Database availability | SQL Server-supported HA options | Planned |
| Monitoring | Logs, metrics and tracing | Planned |
| Load testing | Repeatable concurrent workload | Planned |

Record topology, workload, failure scenario and recovery evidence for each implemented milestone.
