# ConcurrentInventory — System Architecture

## Purpose
Describe the actual architecture of ConcurrentInventory: a .NET inventory project for exploring safe reservations, concurrent access, transaction management and data integrity.

> Status: starter documentation. Verify all components against the implementation before marking them implemented.

## Architectural goals
- Keep business rules separate from infrastructure.
- Prevent overselling under concurrent reservation requests.
- Make reservation operations atomic and consistent.
- Handle duplicate requests safely.
- Make concurrency behaviour observable and testable.
- Measure performance before optimizing.

## Proposed logical architecture

```mermaid
flowchart TB
    Client[API Client] --> API[ASP.NET Core API]
    API --> App[Application Use Cases]
    App --> Domain[Domain Rules]
    App --> Infra[Infrastructure]
    Infra --> DB[(SQL Server)]
```

Adapt this diagram to the actual solution and project references.

## Domain concepts to confirm
- Inventory item and available stock.
- Reservation and its lifecycle.
- Reservation quantity and status.
- Rules for cancellation, expiry and stock restoration.

Do not assume these are the final entity names or rules; confirm them in code.

## Engineering concerns
- Race conditions and concurrency control.
- Database constraints and transactions.
- Idempotency for repeated requests.
- Deadlock prevention and handling.
- Safe retries.
- Query and index performance.

## Related documents
- [Deployment Architecture](deployment-architecture.md)
- [Database Architecture](database-architecture.md)
- [Concurrency Control](../engineering/concurrency-control.md)
- [Race Conditions](../engineering/race-conditions.md)
- [Idempotency](../engineering/idempotency.md)

## Maintenance
Update this document when the real solution structure, domain model, request flow or deployment changes. Clearly label planned components.
