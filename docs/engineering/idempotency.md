# Idempotency

## Purpose
Idempotency makes repeated submissions of the same logical request safe when a client times out or cannot determine whether an earlier reservation succeeded.

## Example
A client submits a reservation, loses the response and retries with the same idempotency key. The system should recognize the retry rather than create a second logical reservation.

## Design decisions
Document key scope, request fingerprinting, behaviour when a key is reused with a different payload, concurrent first-use handling, stored result/replay behaviour, failure states and retention.

## Conceptual flow

```mermaid
flowchart TD
    R[Receive request and key] --> L[Look up scoped key]
    L --> E{Key exists?}
    E -->|Yes| C[Compare request fingerprint]
    C -->|Same request| P[Return recorded result]
    C -->|Different request| X[Reject key reuse]
    E -->|No| W[Execute reservation safely]
    W --> S[Persist operation result]
    S --> O[Return response]
```

Exact ordering and atomicity depend on implementation. Concurrent first-use requests must be handled safely.

## Important distinction
Idempotency prevents duplicate processing of the same logical request. Concurrency control protects shared stock when different requests compete for inventory.

## Tests
Test same-key retries, different payload with same key, concurrent duplicate submissions, processing failures and replay of completed results.
