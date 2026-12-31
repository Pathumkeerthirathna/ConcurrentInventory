# Transaction Management

## Purpose
Describe how inventory reservation operations maintain atomicity and consistent data.

## Reservation workflow
Identify the actual operations in code: stock validation, stock update and reservation persistence. Define which changes must commit together.

## Atomicity
If an operation fails partway through, the database must not be left in a partial state that violates business rules.

## Decisions to document
- Which application operation owns the transaction?
- Does EF Core `SaveChanges` provide the required transaction boundary?
- Are multiple saves or DbContexts involved?
- What isolation level is used?
- How are transaction failures surfaced?
- How do retries interact with transactions and idempotency?

Avoid holding database transactions open while waiting for external network calls.

## Tests
Verify rollback, competing reservations, constraint violations, failures between related writes and retry behaviour. Inspect persisted state after each test.
