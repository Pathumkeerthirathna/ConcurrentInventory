# ConcurrentInventory — Database Architecture

> Status: starter document. Confirm exact tables, relationships and constraints from the current EF Core model and migrations.

## Persistence
The project is intended to use Entity Framework Core and Microsoft SQL Server. Confirm provider and versions from project files.

## Data concepts to verify

| Concept | Possible responsibility |
|---|---|
| Inventory item | Identifies an item and its stock quantity |
| Reservation | Records a requested quantity and lifecycle |
| Idempotency record | Tracks a client operation key and result |

These are conceptual names, not confirmed physical table names.

## Conceptual relationship

```mermaid
erDiagram
    INVENTORY_ITEM ||--o{ RESERVATION : "may have"
```

Add attributes, keys, cardinalities and tenant/warehouse relationships only after inspecting the implemented schema.

## Data integrity
Document the actual rules: whether stock can become negative, reservation uniqueness, cancellation/expiry behaviour, stock restoration and the authoritative stock update.

Use database constraints and atomic update patterns where appropriate. Application checks alone may not protect against concurrent requests.

## Concurrency
If SQL Server `rowversion` is used, document the table, EF Core concurrency-token configuration, update behaviour and handling of `DbUpdateConcurrencyException`.

Do not claim the two-user SQL Server concurrency test has passed until it has actually been run.

## Indexes and transactions
For each index or constraint, record its columns, uniqueness, purpose and migration. Document the transaction boundary that makes stock changes and reservation records atomic.

## Performance
Use query plans and measurements to guide indexing, query shape, pagination, transaction duration, connection pool settings and lock investigation.

## Schema changes
Review generated migrations before applying them. Test migrations against a development database and document deployment implications.
