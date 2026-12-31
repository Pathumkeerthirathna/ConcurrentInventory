# Retry Strategies

## Purpose
Retries can recover from transient failures, but unsafe retries can duplicate reservations or increase load on an unhealthy dependency.

## Retryable versus non-retryable
Define specific transient failures. Business-rule failures, validation errors and insufficient-stock results should not be automatically retried.

## Policy decisions
- Retryable error classification.
- Maximum attempts and overall time budget.
- Exponential backoff and jitter.
- Cancellation behaviour.
- Logging and metrics.
- Idempotency requirements.

## EF Core transactions
Understand the provider execution strategy. When a retrying execution strategy is enabled, explicit transactions must be executed compatibly with that strategy. Avoid duplicated retry loops.

## Tests
Test transient and non-transient failures, cancellation, retry exhaustion, duplicate requests and ambiguous outcomes where a commit may have succeeded even if the client did not receive confirmation.
