# Load Testing

## Purpose
Define repeatable tests for API throughput and inventory correctness under concurrent workloads.

## Scenarios
- Read inventory availability.
- Reserve stock when sufficient stock exists.
- Competing reservations for the final available units.
- Retry the same reservation using the same idempotency key.
- Submit distinct reservations concurrently.
- Exercise cancellation or expiry if implemented.

## Workload details to record
- Concurrent users/workers.
- Request rate and duration.
- Item count and initial stock distribution.
- Reservation quantity distribution.
- Duplicate retry percentage.
- Warm-up duration.
- Test environment and hardware.

## Metrics
- Requests per second.
- p50, p95 and p99 latency.
- HTTP status distribution and exceptions.
- SQL deadlocks and lock waits.
- CPU, memory and connection usage.
- Final stock and reservation totals.

## Results template

| Run | Concurrency | Duration | Throughput | p95 latency | Errors | Correctness |
|---|---:|---:|---:|---:|---:|---|
| Baseline | TBD | TBD | TBD | TBD | TBD | Not yet tested |

A load test must validate correctness as well as speed. Verify persisted stock and reservations after every run.
