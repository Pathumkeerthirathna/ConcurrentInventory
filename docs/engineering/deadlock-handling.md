# Deadlock Handling

## Purpose
Record how the project reduces deadlock risk and responds when SQL Server chooses a transaction as a deadlock victim.

## Prevention practices
- Access shared tables and rows in a consistent order.
- Keep transactions short.
- Avoid unnecessary work inside transactions.
- Use suitable indexes.
- Review query plans and lock behaviour.
- Avoid unnecessary restrictive isolation or unverified locking hints.

These practices reduce risk but cannot guarantee deadlocks never occur.

## Handling
- Identify the specific SQL Server deadlock error.
- Retry only when the operation is safe and the failure is transient.
- Use bounded retries with backoff and jitter.
- Coordinate retries with EF Core execution strategy and transaction boundaries.
- Ensure idempotency where necessary.
- Log enough context to investigate recurring deadlocks.

Do not retry every database exception as though it were a deadlock.

## Diagnostics and evidence
Capture deadlock graph information using supported SQL Server diagnostics such as Extended Events. Record the workload, evidence, victim error, retry outcome and final database state.
