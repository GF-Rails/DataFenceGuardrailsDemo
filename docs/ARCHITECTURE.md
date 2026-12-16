# DataFence Guardrails - Architecture

DataFenceComponents Copyright (c) 2026 All rights reserved.

This document describes how the components fit together and where each trust boundary sits. See [API.md](API.md) for the public API and [README.md](README.md) for an overview.

## Contents

- [Purpose](#purpose)
- [Pipeline flow](#pipeline-flow)
- [Defense in depth](#defense-in-depth)
- [Layer boundaries](#layer-boundaries)
- [Database boundary](#database-boundary)
- [Fail-closed behavior](#fail-closed-behavior)
- [Limits and recommendations](#limits-and-recommendations)

## Purpose

DataFence Guardrails is a Defense-in-Depth pipeline of seven layers that enforces zero-trust boundaries
between raw AI output and SQL Server. Enabled layers check the parts of a request that apply; a rejected request is not submitted.

**Read-only by design.** Guardrails lets AI read your SQL Server data safely. It allows a single read-only SELECT and rejects everything else (UPDATE, INSERT, DELETE, MERGE, EXEC, multiple statements). This is deliberate: AI should not change data with direct SQL. To let AI change data, expose each change as a custom tool or method and run it through DataFence AgentShield, which adds typed arguments, authorization, approvals and recovery.


## Pipeline flow

In this document a "pipeline" means the fixed sequence of stages that process a request. By default, validation stops at the first rejection. With `Failures = All`, the remaining pre-submission checks also run, but a rejected request is not submitted.

```
 prompt
   |
   v
 PromptGuardrails      pattern checks on the raw prompt
   |
   v
 SqlGuardrails         syntax, statement type, tables, required column, tautologies
   |
   v
 SchemaGuardrails      table allowlist (columns are not checked), system objects
   |
   v
 ParameterGuardrails   typed, length-limited parameters
   |
   v
 DatabaseGuardrails    timeout, row cap, SELECT only, execution
   |
   v
 ResultGuardrails      masks cards, SSNs, secrets, sensitive columns
   |
   v
 AuditLogger           optional audit destination for validation and submission events
```

`DataFenceGuardrails` runs the applicable stages in this order. `Validate` runs prompt, SQL, schema and parameter checks and does not execute SQL; `Submit` then runs database execution and result masking. When audit is enabled and a destination is configured, both calls write audit events. Layers you turn off are skipped. With `Failures = All`, the applicable pre-submission checks run and each failing layer reports its first violation; nothing is submitted if any failed. A failed initial request check can stop validation before those checks run.

## Defense in depth

No single layer is trusted to stop everything. Each layer assumes the one before it may have been bypassed.

| Layer | What it checks |
|---|---|
| PromptGuardrails | Prompt injection patterns in the incoming text. |
| SqlGuardrails | When tables are configured, checks SQL syntax, statement types, allowed tables, the required column and tautologies. Database execution independently requires a single plain SELECT. |
| SchemaGuardrails | Checks discovered table and function names against a fixed allowlist; system schemas are rejected. |
| ParameterGuardrails | Converts defined variables into typed parameters; the application must not concatenate untrusted values into SQL. |
| DatabaseGuardrails | A forced command timeout, a row cap, and one plain SELECT per command at execution time. |
| ResultGuardrails | Scans supported values and masks sensitive column names before returning data. |
| AuditLogger | Writes validation and submission events when enabled and a destination is configured. File hash chaining is optional. |

## Layer boundaries

- The pipeline entry is `DataFenceGuardrails`. It owns construction and ordering of the seven layers and uses `DataFenceGuardrailsOptions`, `DataFenceInput`, `DataFenceResult` and `DataFenceViolation`.
- Configure individual layers through the sections of `DataFenceGuardrailsOptions`. `IDataFenceGuardrails` exposes the pipeline methods; `AddDataFence` registers the concrete type and interface with dependency injection. `EvaluateVectorDistance` is a separate SQL-layer check.
- Customer code needs only `using DataFence.Guardrails;` plus the .NET namespaces it uses. Public types, such as `Severity`, `DataFenceViolation`, `OverLength`, `AuditLog` and `DataFenceUser`, are in that namespace.
- Rejections are represented in `DataFenceResult` by violations with stable codes. `ErrorCode` and `ErrorMessage` expose the first violation; fail-closed paths may use a pipeline error when a layer does not supply a violation.
- All nine DLLs share one version, company (DataFence) and product (DataFence Guardrails). `DataFenceInfo.Report()` loads each DLL, lists its version and flags a `MISMATCH` or a `NOT FOUND` DLL, so one text identifies exactly what is installed.
- Any rule can have its severity overridden or be disabled through the `Rules` property of each section of `DataFenceGuardrailsOptions`. Severity only labels the event and does not change the verdict.

## Database boundary

The database layer is the only built-in layer that executes SQL against a database. Other built-in checks inspect text or in-memory data. Customer-provided classifiers, callbacks and audit destinations can perform their own I/O:

- `SqlGuardrails` and `SchemaGuardrails` parse SQL in memory.
- `ParameterGuardrails` only builds parameter objects.
- `AuditLogger` writes only to the destination you give it (`AuditLog`), for example an `AuditLog` file.
- `DataFenceGuardrails` reaches the database only through the database layer, in `Submit` or `SubmitAsync`, using the connection you supply.

Set `options.DatabaseGuardrails.DisableDatabaseAccess = true` to prevent the pipeline from executing SQL against a database; a submission that attempts database access is refused with `QIP008`. `Validate` and `ValidateAsync` do not execute SQL. Executing SQL separately bypasses the pipeline's database execution and result-masking protections.

## Fail-closed behavior

- An unexpected failure in a check is rejected with the component's internal-error code rather than allowed.
- A rule that times out is rejected. For `PromptGuardrails`, this is reported as a Critical `LQF006` event; disabling it only silences the report, because input that could not be evaluated is never treated as safe.
- `ResultGuardrails` returns no data when a scan fails, and masks the whole cell when a pattern times out.
- `DataFenceGuardrails` withholds the result if an audit entry cannot be written.
- PromptGuardrails has limited multilingual coverage and does not cover many languages (see LQF023).
- Runtime checks return blocked results rather than throwing, except for the deliberate exceptions listed in [API.md](API.md).

## Limits and recommendations

- `PromptGuardrails` is pattern-based, so reworded attacks can pass. An optional `Classifier` hook lets you add your own model; no model is included. Validation waits synchronously for it, including during `ValidateAsync`.
- A required-column reference alone does not establish tenant isolation. Set `RequiredColumnValue` from trusted caller context if a matching SQL literal is required, and enforce row-level authorization in the database. The literal check does not accept a SQL parameter.
- Use a least-privilege database login so that the database itself limits what any query can do. ODBC is not supported.
- Value masking scans strings, characters and numeric values, not other types such as `DateTime` or binary data. Restrict sensitive data at the database and configure sensitive column names as needed.
- `AuditLog` can optionally be tamper-evident, not immutable: someone with file access can still truncate the end or replace the whole file. Encryption (optional, key supplied by you and never stored by the library) hides the whole line.
- An encrypted log cannot be read in an editor and can only be checked with `AuditLog.Verify()` on a log opened with the key. Keep the key outside the log; a lost key means the file can no longer be verified or continued.
- Events do not directly copy raw violation input, but their messages can contain SQL names, parser output, exception text or other sensitive fragments. Protect the audit destination. Audit records final pipeline violations and approved-request events, not every callback-only masking or truncation report. The caller id comes from `DataFenceInput.User` (hashed by default, `anonymous` when absent). A failing destination withholds the result.
- Configure the destination with `options.AuditLogger.AuditLog`. Public destination types include `IAuditLog`, `AuditLog`, `DelegateAuditLog` and `NullAuditLog`; events use `AuditEvent`, and file reads return `AuditEntry`. `DataFenceUser` creates a caller principal, and `AuditCallerId` formats caller identifiers. Each component has its own independent audit destination.
- Options are copied at construction. Customer-provided connections, principals, callbacks and audit destinations must be safe for their intended use; do not use a connection concurrently unless its provider supports it.

`Validate` takes a `DataFenceInput` that holds the values of one request (Prompt, Sql, Variables, RequiredColumnValue, CorrelationId and User). `ValidateAsync` checks cancellation between stages and passes the token to the audit destination; a synchronous check or a destination that ignores cancellation must return before cancellation is observed. An audit event already written is not rolled back. Options hold shared settings and the input holds per-request values, so each call is explicit. `Submit` and `SubmitAsync` consume an approved result; both submit only once. A value that no turned-on layer uses would go unchecked, so it is rejected (DFP005).

