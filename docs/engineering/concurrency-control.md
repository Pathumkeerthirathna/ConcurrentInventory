# Concurrency Control

## Purpose
Protect inventory data when multiple operations attempt to change the same stock concurrently.

## Problem
Requests can read the same stock value before either update commits. Without suitable protection, the final result may violate inventory rules.

## Strategies to evaluate

### Optimistic concurrency
SQL Server `rowversion` can be configured as an EF Core concurrency token. If another transaction changes the row after it was read, the later update can fail with a concurrency conflict.

### Atomic conditional update
Combine the stock condition and decrement in one database statement. The affected-row count indicates whether the condition was met.

### Pessimistic locking
SQL Server locking and isolation behaviour may be relevant. Choose isolation levels and locking hints carefully and validate their effects.

## Conflict handling
Define whether a conflict returns an API conflict, triggers a fresh read and recalculation, or is retried. Never blindly retry every database exception.

## Test plan
Test competing reservations, stale rowversion updates, successful fresh updates and duplicate idempotency keys. Record the database version and actual results.

The real two-user SQL Server rowversion test remains pending until executed.
