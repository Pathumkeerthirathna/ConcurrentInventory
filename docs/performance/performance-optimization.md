# Performance Optimization

## Purpose
Record measured performance work. Optimize from repeatable evidence, not assumptions.

## Areas to investigate
- SQL query plans and index usage.
- Query projection and pagination.
- EF Core tracking versus no-tracking reads.
- Database connection pool behaviour.
- Transaction duration, lock waits and deadlocks.
- Application CPU, memory and allocation hotspots.
- Async I/O and unnecessary database round trips.

## Baseline measurements

| Metric | Baseline | Optimized | Test details |
|---|---:|---:|---|
| Throughput (requests/sec) | TBD | TBD | |
| p50 latency | TBD | TBD | |
| p95 latency | TBD | TBD | |
| p99 latency | TBD | TBD | |
| Error rate | TBD | TBD | |
| CPU / memory | TBD | TBD | |

Do not add numbers until measured.

## Workflow
1. Define a representative workload.
2. Establish a baseline.
3. Identify the bottleneck.
4. Change one relevant factor.
5. Repeat the same workload.
6. Compare performance and correctness.
7. Record trade-offs.

Correctness, stock invariants and idempotency must not be weakened for performance.
