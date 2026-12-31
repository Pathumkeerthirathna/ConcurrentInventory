# Race Conditions in Inventory Reservations

## Example
Assume 5 units are available. Two clients each request 4 units at nearly the same time.

An unsafe read-then-write sequence may allow both requests to read the same initial quantity and proceed without a suitable atomic condition or concurrency check.

```mermaid
sequenceDiagram
    participant A as Client A
    participant B as Client B
    participant DB as Database
    A->>DB: Read available quantity = 5
    B->>DB: Read available quantity = 5
    A->>A: Check 4 <= 5
    B->>B: Check 4 <= 5
    A->>DB: Attempt reservation
    B->>DB: Attempt reservation
```

This illustrates a risk, not a claim about the current implementation.

## Prevention approaches
- Atomic conditional updates.
- Optimistic concurrency with rowversion.
- Suitable transaction isolation and locking.
- Database constraints for relevant invariants.
- Idempotency for repeated client requests.

## Experiment record
For each test, record initial stock, concurrent clients, requested quantities, environment, test tool, expected and actual results, persisted database state and conclusion.

## Acceptance criterion
The system must never confirm reservations beyond the quantity allowed by the defined inventory rules.
