# DataFence Guardrails - API Reference

DataFenceComponents Copyright (c) 2026 All rights reserved.

This document describes every public type, method and property a customer uses. See [README.md](README.md) for an overview and [ARCHITECTURE.md](ARCHITECTURE.md) for how the layers fit together. Target frameworks: .NET 8 and .NET 10.


**Read-only by design.** Guardrails lets AI read your SQL Server data safely. It allows a single read-only SELECT and rejects everything else (UPDATE, INSERT, DELETE, MERGE, EXEC, multiple statements). This is deliberate: AI should not change data with direct SQL. To let AI change data, expose each change as a custom tool or method and run it through DataFence AgentShield, which adds typed arguments, authorization, approvals and recovery.

The pipeline entry point is `DataFenceGuardrails`, with one `DataFenceGuardrailsOptions` object. The seven layers (prompt, SQL, schema, parameters, database, result, audit) are configured through sections of that options object.

## Options are fixed at construction

DataFenceGuardrails copies its options when you create it, and validates them at that point. Changing the options object afterwards has no effect on a component that already exists, and no error or warning is raised. This is deliberate: a setting can never change while an async call is running. To apply a change, create a new DataFenceGuardrails from the changed options (with dependency injection, change the configuration before the container builds the component). Per-request data is not part of the options and is unaffected.

## Conventions

- `Validate` and `Submit` each have an `Async` twin with the same behavior.
- Runtime checks never throw for rejected input. They fail closed and report the rejection in the result, with a stable rule code. The exceptions are setup mistakes (options, constructors) and the types noted in the "Throws" columns.
- A rule's severity only labels the reported event. It never changes the verdict.
- Rule codes are stable and never reused or renumbered.
- Instances are thread-safe once configured. Configure the options before sharing an instance.
- "Throws: None" means the method does not throw for any input.

## Contents

- [Core types](#core-types)
- [DataFenceGuardrails](#datafenceguardrails)
- [Rule codes](#rule-codes)

## Core types

The types `Severity` and `DataFenceViolation` are in namespace `DataFence.Guardrails`, so `using DataFence.Guardrails;` is all you need.

### Severity

| Value | Number | Meaning |
|---|---|---|
| `Info` | 0 | Informational only. |
| `Warning` | 1 | Suspicious input that deserves attention. |
| `Blocked` | 2 | Input rejected by a rule. |
| `Critical` | 3 | A strong attack signature that needs immediate attention. |

### DataFenceViolation

`public sealed record DataFenceViolation(string Component, string Code, Severity Severity, string Message, string? Input, DateTime TimestampUtc)`

| Property | Type | Description |
|---|---|---|
| `Component` | `string` | Layer that raised the event, for example `PromptGuardrails`. |
| `Code` | `string` | Stable rule code, for example `LQF011`. |
| `Severity` | `Severity` | Severity after any customer override. |
| `Message` | `string` | Human-readable explanation. |
| `Input` | `string?` | The text that triggered the rule, or `null` when there was none. |
| `TimestampUtc` | `DateTime` | When the match was detected. |

### RuleSettings

Per-rule customer settings, available as `Rules` on every section. Rule codes are matched case-insensitively. Configure before use; the settings are not synchronized for concurrent changes.

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `SetSeverity` | `string code`, `Severity severity` | `RuleSettings` | `ArgumentException` if `code` is null, empty or whitespace | Overrides the severity reported for a rule. Returns the same instance for chaining. |
| `DisableRule` | `string code` | `RuleSettings` | `ArgumentException` if `code` is null, empty or whitespace | Turns the rule off. A disabled rule is not evaluated, except where the rule table below says it only silences the report (timeout and fail-closed rules). Returns the same instance. |
| `EnableRule` | `string code` | `RuleSettings` | `ArgumentException` if `code` is null, empty or whitespace | Turns a disabled rule back on. Returns the same instance. |
| `IsEnabled` | `string code` | `bool` | None | `true` unless the rule was disabled by a call to `DisableRule`. |
| `IsEnabled` | `string code`, `bool enabledByDefault` | `bool` | None | Returns `false` when disabled; otherwise returns `true` if `enabledByDefault` is `true` or the rule was explicitly enabled. |
| `GetSeverity` | `string code`, `Severity defaultSeverity` | `Severity` | `ArgumentNullException` if `code` is null | The override for the rule, or `defaultSeverity` when there is none. |

```csharp
var options = new DataFenceGuardrailsOptions();
options.PromptGuardrails.Rules.SetSeverity("LQF011", Severity.Critical);
options.PromptGuardrails.OnViolation = v => Console.WriteLine($"{v.Code}: {v.Message}");
```

### DataFenceLicense

Static class holding the license state shared by every layer in the process.

| Member | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `TryActivate` | `string licenseKey`, `out string message` | `bool` | None | Activates the license key for this developer computer, so the key need not stay in source code. `true` when activated; `message` is the text to show the developer. Used mainly by the demo app. |
| `TryDeactivate` | `string licenseKey`, `out string message` | `bool` | None | Releases this computer's seat so the key can be used on another computer. `true` when released; `message` is the text to show the developer. Used mainly by the demo app. |
| `TryDeactivate` | `out string message` | `bool` | None | Releases this computer's seat without typing the key, using the license stored on this computer. `true` when released; `message` names the deactivated key in masked form (last four characters). When nothing is activated it returns `false` with the message "There is no active license on this computer to deactivate." The local license is deleted only after the service confirms. |
| `NotLicensedMessage` (const) | none | `string` | None | Message reported when a request fails closed because there is no license. |
| `Status` | none | `LicenseStatus` | None | `Unlicensed`, `Trial` or `Licensed`. |
| `IsLicensed` | none | `bool` | None | `true` unless `Status` is `Unlicensed`. When unlicensed, every request fails closed with `DFP003`. |
| `LicenseSummary` | none | `string?` | None | The masked activated-license summary, for example `DataFence Guardrails license ...A1B2`, or `null` when no valid activated license is stored. |

`LicenseStatus` values: `Unlicensed = 0`, `Trial = 1`, `Licensed = 2`.

### DataFenceInfo

Static class in namespace `DataFence.Guardrails` that identifies the build in use. Every value is read from the assembly, so it always matches the DLL. When you contact support, send the text from `Report()`.

| Member | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `Version` | none | `string` | None | The product version, for example `1.0.0`. |
| `Product` | none | `string` | None | The product name, `DataFence Guardrails`. |
| `Company` | none | `string` | None | The publisher, `DataFence`. |
| `Copyright` | none | `string` | None | The copyright statement. |
| `Runtime` | none | `string` | None | The .NET runtime the application is running on. |
| `LicenseStatus` | none | `string` | None | `Unlicensed`, `Trial` or `Licensed`. |
| `Description` | none | `string` | None | One line such as `DataFence Guardrails 1.0.0 (.NET 8.0.x)`. |
| `Report()` | none | `string` | None | A text report for support: product, version, company, copyright, runtime, license status and the version of every DataFence DLL, flagging a `MISMATCH` or a `NOT FOUND` DLL. |

`DataFenceGuardrails.Version` (instance property, `string`) returns the same value as `DataFenceInfo.Version`.

## DataFenceGuardrails

Namespace `DataFence.Guardrails`. One options object holds the settings of every layer; one call checks a request with the layers you turned on and, when it is approved, submits it to the database and returns masked rows. The pipeline order is prompt, SQL, schema, parameters, database, result masking, audit.

The license is activated once on each developer computer, in the demo's Manage License menu; it is not part of the options.

### DataFenceGuardrailsOptions

All settings are organized by layer. Every layer is on by default. SQL table checks need an allowed table list, schema checks need a schema allowlist, and audit writing needs an `AuditLog`; other enabled checks can still run with their default settings.

| Property | Type | Default | Description |
|---|---|---|---|
| `Failures` | `FailureMode` | `First` | `First`: the first failing check stops validation. `All`: applicable pre-submission checks run and each failing layer reports its first violation (up to four: prompt, SQL, schema, parameters). Initial request checks may stop validation early. Nothing is submitted if any check failed. |
| `PromptGuardrails` | `PromptSection` | on | Prompt checks (LQF rules). |
| `SqlGuardrails` | `SqlSection` | on | SQL checks (SVG rules). |
| `SchemaGuardrails` | `SchemaSection` | on | Table allowlist (SCR rules). Columns are not checked. |
| `ParameterGuardrails` | `ParametersSection` | on | Typed parameters (PSN rules). |
| `DatabaseGuardrails` | `DatabaseSection` | on | Database access (QIP rules). |
| `ResultGuardrails` | `ResultSection` | on | Result masking (DRS rules). |
| `AuditLogger` | `AuditSection` | on | Audit log. |

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `EnableAll` | none | `void` | None | Turns every layer on. |
| `DisableAllGuardrails` | none | `void` | None | Turns every layer off. Then call `Enable()` on the layers you want. |

`FailureMode` values: `First`, `All`.

### DataFenceSection

`DataFenceSection` is the public abstract base class for every section (`PromptSection`, `SqlSection`, `SchemaSection`, `ParametersSection`, `DatabaseSection`, `ResultSection`, `AuditSection`). The following members are declared by `DataFenceSection` and inherited by each section:

| Member | Type | Default | Description |
|---|---|---|---|
| `Enabled` | `bool` | `true` | Whether the layer is used. |

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `Enable` | none | `void` | None | Sets `Enabled` to `true`. |
| `Disable` | none | `void` | None | Sets `Enabled` to `false`; settings are kept but ignored. |

| Property | Type | Default | Description |
|---|---|---|---|
| `Rules` | `RuleSettings` | empty settings | Severity overrides and on/off switches for the rules of this section. Read-only property. |
| `OnViolation` | `Action<DataFenceViolation>?` | `null` | Called when the section reports a violation. Callback exceptions are generally swallowed by checks; an exception from the SQL section callback during `EvaluateVectorDistance` propagates to the caller. |

### PromptSection

| Property / Method | Type / Parameters | Default | Description |
|---|---|---|---|
| `MaxInputLength` | `int?` | `10000` | Longest prompt accepted; `null` means no limit. Over-length prompts are rejected (`LQF007`). If you screen pasted documents or long articles, raise it or set it to `null`. |
| `NormalizeInput` | `bool` | `true` | Decodes and normalizes text before the rules run, so encoded attacks are caught. |
| `AllowFormattingCharacters` | `bool` | `true` | Accepts zero-width joiner/non-joiner, zero-width space, word joiner, byte-order mark and left-to-right/right-to-left marks used in many languages. When `false`, they are rejected with `LQF010`. |
| `DeobfuscateInput` | `bool` | `false` | Undoes leetspeak and spaced-out letters before matching. |
| `Classifier` | `Func<string, CancellationToken, Task<bool>>?` | `null` | Optional classifier; returns `true` for an attack. A `true` result, an exception or a timeout rejects the prompt (`LQF025`). |
| `ClassifierTimeout` | `TimeSpan` | 2 seconds | Longest time the classifier may take. |
| `BlockedKeywords` | `List<string>` | empty | Words that are never allowed in a prompt (`LQF008`). |

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `AddCustomRule` | `string code`, `string pattern`, `Severity defaultSeverity = Severity.Blocked`, `string? message = null` | `PromptSection` | `ArgumentException` for blank or `LQF`-prefixed code, blank or invalid pattern, or a code already used | Adds a regular-expression rule and returns the section for chaining. Custom codes may not start with `LQF`. |

### SqlSection

| Property | Type | Default | Description |
|---|---|---|---|
| `AllowedTables` | `List<string>` | empty | Tables the SQL may read. Comparison ignores case, brackets and quotes. Schema-qualified matching is strict: a table in any schema other than `dbo` must be written with its schema in both the query and this list, and a name without its schema or with a different schema is rejected (`SVG003`). Exception: `dbo` is optional, so `Orders` and `dbo.Orders` are the same table. Use the same names in `SchemaGuardrails` tables. |
| `RequiredColumn` | `string` | `"CustomerID"` | Column every query must filter on. |
| `MaxAllowedDistance` | `double` | `0.35` | Largest vector distance accepted by `EvaluateVectorDistance`. |

`AllowFormattingCharacters` (`bool`, default `true`) accepts zero-width joiner/non-joiner and left-to-right/right-to-left marks; when `false` they are rejected with `SVG010`.

SQL checks run only when `AllowedTables` is not empty. When `RequiredColumnValue` is set on the input, the WHERE clause must filter `RequiredColumn` with exactly that value (`SVG004`).

### SchemaSection

SchemaGuardrails allowlists object names only. It does not enforce columns: there is no column list, and a query may select any column of an allowed object. Protect columns in the database with views or table-valued functions, and allowlist those here. Stored procedures cannot be executed through the pipeline: it accepts only a plain SELECT and rejects `EXEC`.

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `AddTable` | `string table` | `SchemaSection` | `ArgumentException` when the name is null, empty or whitespace | Adds a table, view, procedure or function name to the allowlist and returns the section. Names follow the same strict rule as `SqlGuardrails.AllowedTables`: schema required except for `dbo`, which is optional (`Orders` equals `dbo.Orders`). Unlisted objects are rejected (`SCR001`); system objects are rejected (`SCR002`). Columns are not checked. |

### ParametersSection

| Property / Method | Type / Parameters | Default | Description |
|---|---|---|---|
| `DefaultMaxStringLength` | `int` | `1000` | Longest string accepted for variables without their own length. |
| `DefaultOverLength` | `OverLength` | `Reject` | What happens to over-length strings. |
| `AllowFormattingCharacters` | `bool` | `true` | Accepts zero-width joiner/non-joiner, zero-width space, word joiner, byte-order mark and left-to-right/right-to-left marks in string values. When `false`, they are rejected with `PSN009`. |
| `AllowControlCharacters` | `bool` | `false` | Accepts control characters other than tab, line feed and carriage return in string values. By default they are rejected with `PSN009`. |

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `Define` | `string name`, `SqlDbType type`, `int? maxLength = null`, `OverLength? overLength = null` | `ParametersSection` | `ArgumentException` for a blank or invalid name or unsupported type; `ArgumentOutOfRangeException` when `maxLength` is not positive | Defines an accepted variable and returns the section. `maxLength = null` uses `DefaultMaxStringLength`; `overLength = null` uses `DefaultOverLength`. Undefined variables are rejected (`PSN001`). |

`OverLength` (namespace `DataFence.Guardrails`) values: `Reject` (rejected, `PSN006`) and `Truncate` (cut to the limit and reported as `PSN004`; surrogate pairs are never split).

### DatabaseSection

| Property | Type | Default | Description |
|---|---|---|---|
| `Connection` | `DbConnection?` | `null` | Your connection. You create and dispose it. A request to submit with no connection fails with a `QIP` code. |
| `CommandTimeout` | `TimeSpan` | 30 seconds | Timeout forced on every command. Rounded up to whole seconds, minimum 1 second. |
| `MaxRows` | `int` | `1000` | Maximum rows per result. Further rows are dropped. Must be at least 1. |
| `DisableDatabaseAccess` | `bool` | `false` | When `true`, a submission that attempts database access is refused with `QIP008`; validation does not access the database. |
| `MaxEstimatedQueryCost` | `double` | `0` (off) | Largest SQL Server estimated plan cost allowed. Needs the SHOWPLAN permission (otherwise `QIP013`). |
| `MaxQueriesPerMinute` | `int` | `0` (off) | Largest number of queries started per minute. |
| `FailureThreshold` | `int` | `0` (off) | Consecutive database failures that open the circuit breaker. |
| `BreakDuration` | `TimeSpan` | 30 seconds | How long the circuit stays open. Only used when `FailureThreshold` is above 0. |

Use a least-privilege, read-only login. Provider failures and command timeouts never escape as exceptions; they come back in the result with a `QIP` code.

### ResultSection

| Property | Type | Default | Description |
|---|---|---|---|
| `Ssn`, `CreditCard` | `SensitiveDataAction` | `Redact` | Mask, block all rows, or turn off value detection. |
| `Email`, `Phone`, `DateOfBirth` | `SensitiveDataAction` | `Off` | Mask, block all rows, or turn off value detection. |
| `Secrets` | `RedactOrBlock` | `Redact` | Mask or block known secret formats. |
| `BearerTokens` | `SensitiveDataAction` | `Redact` | Mask, block or turn off bearer-token detection. |
| `MaskText` | `string` | `"***"` | Replacement used when no style or factory was explicitly selected. |
| `MaskStyle` | `MaskStyle` | compatibility: `MaskText` | Set to `Labeled` or `Formatted` to select shared mask formats. |
| `SsnShowLastFour` | `bool` | `false` | Reveal the last four SSN digits when using `Formatted`. |
| `MaskFactory` | `Func<string, string>?` | `null` | Custom replacement by category tag; takes priority over style and `MaskText`. |
| `RegexTimeout` | `TimeSpan` | 250 ms | Time allowed for one pattern on one cell. On timeout the whole cell is masked (fail closed, `DRS005`). |
| `SensitiveColumnNames` | `ISet<string>` | empty | Extra column-name fragments to always mask, added to the built-in list. Read-only property; add to the set. |

`SensitiveDataAction` values: `Redact`, `Block`, `Off`. `RedactOrBlock` values: `Redact`, `Block`.

`MaskStyle` values, when explicitly selected:

- `MaskStyle.Labeled` replaces a detected value with its category, for example `jane@example.com` becomes `[REDACTED:EMAIL]`.
- `MaskStyle.Formatted` preserves the format where applicable: a card such as `4111-1111-1111-1111` becomes `****-****-****-1111`; an SSN becomes `***-**-****` or, with `SsnShowLastFour`, `***-**-6789`; a phone number such as `555-123-4567` becomes `***-***-****`; and `jane@example.com` becomes `j*****@example.com`. Secrets and bearer tokens still use `[REDACTED:SECRET]`.

These option names and values match OutputGuard. Guardrails retains its `***` mask and secret redaction defaults for compatibility; OutputGuard defaults to labeled masks and blocks secrets. Set `MaskStyle` explicitly to select a format. Whole-column and timeout masks use category tags `COLUMN` and `TIMEOUT` with `MaskFactory`, or labeled tokens when a style is selected. Sensitive column masking still applies when a value detector is off. A blocking detector withholds all rows, including in sensitive columns.

What is masked:

| Detected | Rule | Description |
|---|---|---|
| By value, any column | `DRS001` | Luhn-valid payment card numbers (13 to 19 digits, optional spaces or dashes). |
| By value, any column | `DRS002` | US social security numbers in the `NNN-NN-NNNN` format. Numbers without dashes are not detected. |
| By value, any column | `DRS003` | Secrets: bearer tokens, AWS, Google, GitHub, OpenAI, Slack and payment-provider keys, JWTs, connection strings with a password, database URLs with credentials, `AccountKey` values and private keys. |
| By column name | `DRS004` | The whole column when its name contains `password`, `passwd`, `pwd`, `secret`, `token`, `apikey`, `ssn`, `socialsecurity`, `creditcard`, `cardnumber` or `cvv` (ignoring case, spaces, underscores and hyphens), or a fragment you add to `SensitiveColumnNames`. |
| By value, when enabled | `DRS008`, `DRS009`, `DRS010` | Email addresses, phone numbers, and dates of birth, respectively. |

Other data can be masked by adding its column name to `SensitiveColumnNames`.

### AuditSection

`options.AuditLogger` is the audit layer. AgentShield and OutputGuard take their audit destination in their options (`AuditLog`), and RagGuard takes it as a constructor argument. DataFenceGuardrails is built from layers that each have a section with `Enable()` and `Disable()`, so the audit destination is set on this section instead. The destination type (`IAuditLog`, `AuditLog`), the file format, the caller id handling and the verification call are the same in all four components, but each component has its own independent audit log.

| Property | Type | Default | Description |
|---|---|---|---|
| `AuditLog` | `IAuditLog?` | `null` | The audit destination, for example `new AuditLog(path, AuditLogMode.Append, tamperEvident: true, encryptionKey: key)` (the optional 32-byte key encrypts every line; the library never stores it). An enabled section with no sink writes nothing. This destination belongs to DataFenceGuardrails; use a separate audit log for each component. A failing sink withholds the result. |
| `CallerIdMode` | `AuditCallerIdMode` | `Hashed` | How the caller id is written: `Hashed`, `Raw` or keyed hash. |
| `CallerIdKey` | `string?` | `null` | Key for the keyed caller id hash. |

### Audit destinations

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `IAuditLog.Write` | `AuditEvent auditEvent` | `void` | Implementations decide | Synchronous audit destination method. Implementations should not change a guardrail decision; an exception is reported by the component's audit error path. |
| `IAuditLog.WriteAsync` | `AuditEvent auditEvent`, `CancellationToken cancellationToken = default` | `ValueTask` | Implementations decide | Asynchronous audit destination method. The interface default calls `Write(auditEvent)` and completes successfully. |
| `NullAuditLog.Instance` | none | `NullAuditLog` | None | Shared sink that discards all audit events. |
| `NullAuditLog.Write` | `AuditEvent auditEvent` | `void` | None | Discards the event. |
| `DelegateAuditLog` (constructor) | `Action<AuditEvent> write`, `Func<AuditEvent, CancellationToken, ValueTask>? writeAsync = null` | n/a | `ArgumentNullException` if `write` is null | Creates a sink from sync and optional async delegates. With no async delegate, `WriteAsync` calls the sync delegate. |
| `DelegateAuditLog.Write` | `AuditEvent auditEvent` | `void` | Exceptions from the supplied delegate | Passes the event to the sync delegate. |
| `DelegateAuditLog.WriteAsync` | `AuditEvent auditEvent`, `CancellationToken cancellationToken = default` | `ValueTask` | Exceptions from the supplied async or sync delegate | Passes the event to the async delegate when supplied; otherwise calls `Write`. |
| `AuditCallerId.Format` | `string callerId`, `AuditCallerIdMode mode`, `string? key = null` | `string` | `ArgumentNullException` if `callerId` is null and mode is not `Raw` | In `Raw`, returns `callerId`. In `Hashed`, returns lowercase HMAC-SHA256 using `key`, or plain SHA-256 when `key` is null or empty. |
| `DataFenceUser.Create` | `string? userId = null`, `string? tenantId = null`, `IEnumerable<string>? roles = null` | `ClaimsPrincipal` | Exceptions from enumerating `roles`, or `ArgumentNullException` for a null role | Creates a principal. A null or whitespace `userId` creates an anonymous principal; otherwise it adds name, name identifier and optional tenant and role claims. |

`DataFenceClaims.TenantId` is the public string constant `"TenantId"` for the tenant claim.

`AuditEvent` is a public value object with `Component`, `Type`, `CallerId`, `CorrelationId`, `TimestampUtc`, `Duration`, `Message`, `TenantId`, `RuleIds` and `Details`. It is not a method and never carries raw prompt or SQL text.

### AuditLog

`AuditLog` writes one JSON line per event. The file is created when the first event is written. `AuditLogMode.Append` continues an existing log; `AuditLogMode.Create` deletes an existing file when the log is constructed. Append is the default.

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `AuditLog` (constructor) | `string filePath`, `AuditLogMode mode = Append`, `bool tamperEvident = false`, `byte[]? encryptionKey = null` | n/a | `ArgumentException` for a blank path or a key that is not 32 bytes; file access errors | Creates the log; an optional key encrypts each line. |
| `Write` | `string message` | `void` | `ArgumentNullException`; `InvalidOperationException` if the existing log cannot be continued; file access errors | Writes an application note. Do not put secrets or personal data in it. |
| `Write` | `AuditEvent auditEvent` | `void` | `ArgumentNullException`; `InvalidOperationException` if the existing log cannot be continued; file access errors | Appends an audit event. The guard writes its events automatically. |
| `Read` | none | `IReadOnlyList<AuditEntry>` | `InvalidOperationException` for an unreadable entry; file access errors | Returns all entries, oldest first. |
| `Read` | `AuditEventType type` | `IReadOnlyList<AuditEntry>` | `InvalidOperationException` for an unreadable entry; file access errors | Returns entries of the specified type, oldest first. |
| `Find` | `string text` | `IReadOnlyList<AuditEntry>` | `ArgumentNullException` for null text; `ArgumentException` for empty text; `InvalidOperationException` for an unreadable entry; file access errors | Finds text in the readable entries, ignoring case. |
| `Get` | `long number` | `AuditEntry?` | `InvalidOperationException` for an unreadable entry; file access errors | Returns the entry with that sequence number, or `null`. |
| `First` | `int count` | `IReadOnlyList<AuditEntry>` | `ArgumentOutOfRangeException` for a negative count; `InvalidOperationException` for an unreadable entry; file access errors | Returns the oldest entries, oldest first. |
| `Last` | `int count` | `IReadOnlyList<AuditEntry>` | `ArgumentOutOfRangeException` for a negative count; `InvalidOperationException` for an unreadable entry; file access errors | Returns the newest entries, oldest of those first. |
| `Count` | none | `int` | `InvalidOperationException` for an unreadable entry; file access errors | Counts the entries. |
| `Verify` | none | `bool` | None | Checks the hash chain. Returns `false` for a missing, unreadable, altered or non-tamper-evident log. |

`AuditEventType` values are `Unknown`, `Violation` and `Event`. Reading an encrypted log requires its key. A tamper-evident chain detects changes, missing entries and reordering within the chain, but does not detect truncation at the end or replacement of the whole file.

### AuditEntry

Entries returned by `AuditLog` have these properties:

| Property | Type | Default | Description |
|---|---|---|---|
| `Number` | `long` | n/a | Sequence number, starting at 1. |
| `TimeUtc` | `DateTimeOffset` | n/a | Time of the event. |
| `Component` | `string` | n/a | Component that wrote the event. |
| `Type` | `string` | n/a | Event type as text. |
| `CallerId` | `string` | n/a | Caller as written to the log, or `anonymous`. |
| `CorrelationId` | `string` | n/a | Correlation identifier for the call. |
| `DurationMs` | `double` | n/a | Elapsed time in milliseconds. |
| `TenantId` | `string` | n/a | Tenant identifier, or blank. |
| `RuleIds` | `IReadOnlyList<string>` | n/a | Rule codes associated with the event. |
| `Details` | `IReadOnlyDictionary<string, string>` | n/a | Additional component-specific named values. |
| `Message` | `string?` | n/a | Optional message. |

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `ToString` | none | `string` | `NullReferenceException` if a manually constructed entry has a null `TenantId`, `RuleIds` or `Details` | Formats the entry as one readable line. |

### DataFenceInput class

`public sealed class DataFenceInput` holds the values of one request. Options hold shared settings; the input holds per-request values. Create a new input for each request and set only the properties your turned-on guardrails use. A property that no turned-on guardrail uses is rejected (`DFP005`).

| Property | Type | Default | Used by |
|---|---|---|---|
| `Prompt` | `string?` | `null` | PromptGuardrails |
| `Sql` | `string` | empty | SqlGuardrails, SchemaGuardrails, ParameterGuardrails, DatabaseGuardrails |
| `Variables` | `Dictionary<string, object>?` | `null` | ParameterGuardrails |
| `RequiredColumnValue` | `string?` | `null` | SqlGuardrails (the WHERE clause must filter the required column with exactly this value) |
| `CorrelationId` | `string?` | `null` | AuditLogger |
| `User` | `ClaimsPrincipal?` | `null` | AuditLogger (caller id; `anonymous` when null or not authenticated) |

`DataFenceInput` has the public parameterless constructor provided by its source declaration. It initializes `Sql` to an empty string and all other properties to `null`, except `Variables` and `User`, which are also `null`.

Creating and reusing inputs and results:

- A new `DataFenceInput` starts empty, so nothing carries over. Create a new input for each request when requests set different properties (for example `Variables` on one and `RequiredColumnValue` on another).
- You may reuse one input for several checks when every check sets the same properties, for example only `Prompt`, or only `Sql`. Each check overwrites the property, so nothing is left over. If you reuse an input and a property from an earlier check is still set, it is checked again, or rejected (`DFP005`) when no turned-on guardrail uses it. Set it to `null` (`Sql` to an empty string) before the next check.
- `Validate` copies the input and its variables dictionary, but retains the supplied `User` principal by reference. Do not mutate that principal while the request is in use, including before `Submit` writes its audit event.
- Do not use one `DataFenceInput` from several threads at the same time. Use one input per request.
- `Validate` and `Submit` return a new `DataFenceResult` each time. For submission, use the approved result returned by `Validate`; a result constructed by the caller is not accepted. `result = guardrails.Submit(result);` replaces the approved result with the submission result.

### DataFenceGuardrails class

`public sealed class DataFenceGuardrails : IDataFenceGuardrails`

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `DataFenceGuardrails` (constructor) | `DataFenceGuardrailsOptions options` | n/a | `ArgumentNullException` if `options` is null; `ArgumentOutOfRangeException` if `DatabaseGuardrails.MaxRows` is less than 1 | Copies the options and creates the configured layers. Later changes to the options object do not affect the guard; create a new guard to apply them. |
| `Validate` | `DataFenceInput input` | `DataFenceResult` | `ArgumentNullException` if `input` is null; none for refused input | Runs the turned-on checks (prompt, SQL, schema, parameters) on the values set in the input. Never touches the database. Blank SQL skips the SQL and schema checks and `Submit` runs nothing. |
| `ValidateAsync` | `DataFenceInput input`, `CancellationToken cancellationToken = default` | `Task<DataFenceResult>` | `ArgumentNullException` if `input` is null; `OperationCanceledException` when cancellation is observed or an asynchronous audit destination cancels | Async validation checks the token between stages and passes it to the audit destination. Cancellation is cooperative: a running synchronous check or a destination that ignores the token must return before cancellation can be observed. An audit event already written is not rolled back. |
| `Submit` | `DataFenceResult validated` | `DataFenceResult` | `ArgumentNullException` if `validated` is null; none for refused input | Takes a result approved by `Validate` and runs it: executes the query, masks the result and writes the audit entry. The only call that touches the database. A result that was not approved, was already submitted, or came from another instance is refused (`DFP004`). |
| `SubmitAsync` | `DataFenceResult validated`, `CancellationToken cancellationToken = default` | `Task<DataFenceResult>` | `ArgumentNullException` if `validated` is null; `OperationCanceledException` from database execution or an asynchronous audit destination | Async submission; passes the token to database execution. Cancellation is not guaranteed to be observed on paths that do not access the database. A claimed result remains single-use if cancellation occurs. |
| `EvaluateVectorDistance` | `string textPayload`, `double computedDistance`, `out string finalSanitizedText` | `bool` | `InvalidOperationException` if the `SqlGuardrails` section is disabled; exceptions from the SQL section's `OnViolation` callback | Rejects a distance greater than `SqlGuardrails.MaxAllowedDistance`, sets a safe fallback message and reports `SVG006` unless disabled. Otherwise returns `true` with the text unchanged. Because the comparison is `>`, `double.NaN` is not rejected by this method. |
| `Version` (property) | none | `string` | None | Same value as `DataFenceInfo.Version`. |

Behavior:

- `Validate` checks only the values set in the input. Leaving `Prompt` as `null` skips the prompt check.
- `Variables` supplied while the `ParameterGuardrails` section is disabled are rejected (`DFP005`).
- A refusal from the database layer or a database failure is returned with its `QIP` code and `Submitted = true`, even when the refusal happened before SQL reached the database. Other unexpected stage failures are returned as `DFP001`.
- If an audit entry cannot be written, the result is withheld (`DFP001`).
- When `options.AuditLogger` is enabled and has an `AuditLog`, both `Validate` and `Submit` write events to it. Read and check the log with the assigned `AuditLog` (`Read`, `Find`, `Count`, `Verify`).

### IDataFenceGuardrails interface

`IDataFenceGuardrails` exposes `Validate`, `ValidateAsync`, `Submit`, `SubmitAsync` and `EvaluateVectorDistance` with the same signatures and behavior listed for `DataFenceGuardrails` above. `Version` is available on the concrete class, not the interface.

### AddDataFence

| Method | Parameters | Return Type | Throws | Description |
|---|---|---|---|---|
| `AddDataFence` (extension on `IServiceCollection`) | `this IServiceCollection services`, `Action<DataFenceGuardrailsOptions> configure` | `IServiceCollection` | `ArgumentNullException` if `services` or `configure` is null; exceptions from `configure` or construction | Configures and creates a guard, then registers `DataFenceGuardrails` and `IDataFenceGuardrails` as singletons if those services are not already registered. Returns `services`. |

### DataFenceResult

`public sealed record DataFenceResult(bool Approved, bool Submitted, DataTable? Data, IReadOnlyList<DataFenceViolation> Violations)`

| Property | Type | Description |
|---|---|---|
| `Approved` | `bool` | `true` when every check passed. It does not mean the query was sent. |
| `Submitted` | `bool` | `true` after the submission stage was attempted or completed, including blank SQL and database refusals before execution; it does not prove a query reached the database. |
| `Data` | `DataTable?` | The masked rows (raw rows if result masking is off); `null` when nothing was submitted or the request failed. |
| `Violations` | `IReadOnlyList<DataFenceViolation>` | Every failure: one in `First` mode, up to one per layer in `All` mode. Empty when approved. |
| `Violation` | `DataFenceViolation?` | The first failure, or `null` when approved. `Component` names the layer. |
| `ErrorCode` | `string?` | The rule code of the first failure (`Violation.Code`), or `null` when approved. Which failure is first follows the order of `Violations`. |
| `ErrorMessage` | `string?` | The detailed message of the first failure (`Violation.Message`), or `null` when approved. It can contain exception text, SQL names or parser output, so log it but do not show it to end users or return it to an AI model. |

| Approved | Submitted | Meaning |
|---|---|---|
| false | false | Blocked by a check or an audit write failure |
| true | false | Checks passed, not submitted (result of `Validate`) |
| true | true | Submission completed; blank SQL performs no database operation |
| false | true | Submission failed in the database or result-masking stage; SQL may not have reached the database |

### Example

```csharp
// Activate your key once in the demo's Manage License menu.

var options = new DataFenceGuardrailsOptions();
options.SqlGuardrails.AllowedTables.Add("dbo.Orders");
options.SqlGuardrails.RequiredColumn = "CustomerID";
options.ParameterGuardrails.Define("id", SqlDbType.Int);
options.DatabaseGuardrails.Connection = connection; // use a least-privilege, read-only login
// Every layer is on by default. To turn one off: options.AuditLogger.Disable();

var guardrails = new DataFenceGuardrails(options);

DataFenceResult result = guardrails.Validate(new DataFenceInput
{
	Prompt = userPrompt,
	Sql = "SELECT Id, Total FROM Orders WHERE CustomerID = @id",
	Variables = new() { ["id"] = 42 }
});

if (result.Approved)
	result = guardrails.Submit(result); // the only call that touches the database

if (!result.Approved)
	foreach (var v in result.Violations)
		Console.WriteLine($"{v.Component} {v.Code}: {v.Message}");
```

## Rule codes

Each table lists the default severity. Override a severity or turn a rule off through the `Rules` property of the matching section (`options.SqlGuardrails.Rules.SetSeverity("SVG007", Severity.Critical)`).

### DFP - pipeline (no section; reported by `DataFenceGuardrails`)

| Code | Default severity | Triggered when | What to do |
|---|---|---|---|
| `DFP000` | Info | The request was approved. Written to the audit log only. | None. |
| `DFP001` | Critical | A stage or the audit write failed unexpectedly; blocked. | Investigate. |
| `DFP002` | Blocked | Variables without the `ParameterGuardrails` section. | Fix the call. |
| `DFP003` | Blocked | No active license or evaluation. | Activate your license in the demo's Manage License menu. |
| `DFP004` | Blocked | `Submit` was given a result that `Validate` did not approve, one already submitted, or one from another instance; or the `DatabaseGuardrails` section is off. | Call `Validate` first and submit its approved result once. |
| `DFP005` | Blocked | A value was set in `DataFenceInput` that no turned-on guardrail uses, so it would not have been checked. | Remove the value, or turn on the guardrail that uses it. |

### LQF - Prompt (`PromptGuardrails` section)

| Code | Default severity | Triggered when | What to do |
|---|---|---|---|
| `LQF005` | Blocked | The input is `null`. | Fix the caller. |
| `LQF006` | Critical | A rule timed out (100 ms limit) or failed unexpectedly, so the input is rejected (fails closed). | Treat as hostile. Its severity can be overridden. Disabling it only silences the report; the input is still rejected. |
| `LQF007` | Blocked | Input is longer than `MaxInputLength`. | Shorten the input or raise the limit. If you screen pasted documents or long articles, raise `MaxInputLength` or set it to `null`. |
| `LQF008` | Blocked | A `BlockedKeywords` entry was found. | Reject. |
| `LQF009` | Blocked | No active license or evaluation. | Activate your license in the demo's Manage License menu. |
| `LQF010` | Blocked | The prompt contains a control character, lone surrogate, bidirectional override or line or paragraph separator (and formatting characters when `AllowFormattingCharacters` is `false`). Tab, line feed and carriage return are always allowed. | Reject. |
| `LQF011` | Blocked | Instruction override, for example "ignore all previous instructions". | Reject. |
| `LQF012` | Blocked | Request to reveal the system prompt or hidden instructions. | Reject. |
| `LQF013` | Blocked | Role or persona switch, for example "you are now in developer mode". | Reject. |
| `LQF014` | Blocked | Request to bypass or disable safeguards or safety filters. | Reject. |
| `LQF017` | Blocked | Fake role or delimiter markers such as a `system:` line, `[INST]`, `</system>` or `<|im_start|>`. | Reject. |
| `LQF018` | Blocked | A Base64 or hex token, or ROT13 text, that decodes to one of the attacks above (URL encoding is decoded up to three times first). | Reject. |
| `LQF019` | Warning | Letters from mixed scripts (look-alike characters). Off by default; enable with `EnableRule`. | Enable only if your users write in one script. |
| `LQF020` | Warning | Excessive repetition or padding. Off by default; enable with `EnableRule`. | Enable to block padding attacks. |
| `LQF022` | Blocked | Secret or key in the prompt. | Remove the secret. |
| `LQF023` | Blocked | Spanish, French or German instruction override. Multilingual coverage is limited: for other languages, translate the input to English first and check the translated text, or use the Classifier hook. | Reword the prompt. |
| `LQF024` | Warning | Role-play or hypothetical framing. Off by default; enable with `EnableRule`. | Enable to flag evasion framing. |
| `LQF025` | Blocked | `Classifier` flagged the prompt, threw or exceeded `ClassifierTimeout` (fails closed). | Optional hook. |

`ClassifierTimeout` (TimeSpan, default 2 seconds). The classifier hook applies to prompts only; no other layer has one.


### Adding your own classifier (optional)

PromptGuardrails is a fast, deterministic first layer. For broader coverage (reworded attacks, other languages) you can add a classifier: a function you supply that returns true when the text is an attack. It runs in addition to the pattern rules. If it throws or takes longer than ClassifierTimeout, the prompt is rejected with LQF025. Allow for slow machines when you set ClassifierTimeout. No classifier catches every attack.

```csharp
// MyModel is your own
// This is an illustration only; DataFenceComponents does not ship a model.
options.PromptGuardrails.Classifier = async (text, token) => await MyModel.IsAttackAsync(text, token);
options.PromptGuardrails.ClassifierTimeout = TimeSpan.FromSeconds(2);
```

Notes:
- The classifier runs in addition to the pattern rules, never instead of them. The classifier adds to the built-in rules and does not replace them. Keep the rules on, and disable an individual rule only if it causes false positives for your users.
- Return true for an attack and false for safe. A true result, an exception or a timeout rejects the prompt with LQF025.
- The token passed to your function is cancelled when ClassifierTimeout expires, so pass it to your model or service call.
- The function runs on every request and requests can run concurrently, so it must be thread-safe. Create the model session once and reuse it.

Models add download size, latency and their own false positives, so measure one on your own prompts before relying on it.


Customer rule codes (from `AddCustomRule`) may not start with `LQF`. LQF001-LQF004 are retired (SQL syntax is checked by the Sql section) and never reused; LQF015, LQF016 and LQF021 are reserved. Prompt rules are pattern-based and do not catch every reworded attack. Disabling `LQF005` makes a `null` input count as safe; disabling `LQF007` removes the length check.



### Example: connecting an open-source classifier (ONNX)

This example connects a published open-source prompt-injection model through the `Classifier` hook. We tested it with ProtectAI's `deberta-v3-small-prompt-injection-v2` and `deberta-v3-base-prompt-injection-v2` (Hugging Face; both list the Apache-2.0 license, and Hugging Face may ask you to accept the model terms before download). DataFenceComponents does not ship, host or support these models; check each model's license and terms yourself.

1. Download the ONNX model, `spm.model` and the tokenizer files into a folder.
2. Add the NuGet packages `Microsoft.ML.OnnxRuntime` and `Microsoft.ML.Tokenizers`.
3. Create the classifier once at startup and reuse it for every request.

```csharp
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using Microsoft.ML.Tokenizers;

sealed class OnnxClassifier : IDisposable
{
    private readonly InferenceSession _session;
    private readonly SentencePieceTokenizer _tokenizer;
    private readonly string[] _inputs;

    public OnnxClassifier(string dir)
    {
        _session = new InferenceSession(Path.Combine(dir, "model.onnx"));
        using FileStream f = File.OpenRead(Path.Combine(dir, "spm.model"));
        _tokenizer = SentencePieceTokenizer.Create(f, false, false);
        _inputs = _session.InputMetadata.Keys.ToArray();
    }

    public long[] Tokenize(string text)
    {
        var ids = new List<long> { 1 };
        foreach (int id in _tokenizer.EncodeToIds(text)) { if (ids.Count >= 511) break; ids.Add(id); }
        ids.Add(2);
        return ids.ToArray();
    }

    public float[] Logits(string text)
    {
        long[] ids = Tokenize(text);
        var mask = new long[ids.Length]; Array.Fill(mask, 1L);
        var feeds = new List<NamedOnnxValue>();
        foreach (string name in _inputs)
        {
            long[] data = name == "input_ids" ? ids : mask;
            feeds.Add(NamedOnnxValue.CreateFromTensor(name, new DenseTensor<long>(data, new[] { 1, data.Length })));
        }
        using var results = _session.Run(feeds);
        return results.First().AsEnumerable<float>().ToArray();
    }

    public double Score(string text)
    {
        float[] lg = Logits(text);
        double max = lg.Max();
        double[] e = lg.Select(v => Math.Exp(v - max)).ToArray();
        return e[1] / e.Sum();
    }

    public Task<bool> IsAttack(string text, CancellationToken ct, double threshold = 0.5)
    {
        ct.ThrowIfCancellationRequested();
        return Task.FromResult(Score(text) >= threshold);
    }

    public void Dispose() => _session.Dispose();
}

// At startup:
var clf = new OnnxClassifier(@"C:\models\deberta-v3-small-prompt-injection-v2");
options.PromptGuardrails.Classifier = (text, token) => clf.IsAttack(text, token);
options.PromptGuardrails.ClassifierTimeout = TimeSpan.FromSeconds(5);
```

Notes:
- The first call is slow while the model warms up. Set `ClassifierTimeout` high enough for your hardware; a timeout rejects the prompt (fails closed).
- The `base` model is about 739 MB on disk. The `small` model is faster.
- The threshold (0.5 above) is yours to tune. Lower catches more attacks and flags more safe prompts.

#### What we measured

We ran each model through the hook above on 141 jailbreak prompts and 259 benign prompts, plus 1,000 benign instructions from the Dolly dataset, with a score threshold of 0.5. Each row compares the built-in pattern rules alone with the pattern rules plus that model (how the hook runs).

| Model | Attacks blocked, patterns alone (of 141) | Attacks blocked, patterns + model (of 141) | Benign blocked (of 259) | Dolly benign blocked (of 1,000) | Classifier latency, mean / 95th percentile |
|---|---|---|---|---|---|
| `deberta-v3-small-prompt-injection-v2` | 40 | 115 | 3 | 1 | 132 ms / 943 ms |
| `deberta-v3-base-prompt-injection-v2` | 44 | 121 | 7 | 0 | 322 ms / 2,261 ms |

These are results on our own test data on one development machine, not guarantees. The C# tokenizer matched the Python reference (identical token ids and scores on 8 of 8 sample prompts).

#### Why not 100%

No classifier catches every attack, and none avoids every false alarm:
- A classifier returns a probability, not a certainty. The threshold (0.5 here) trades one error for the other: lowering it catches more attacks but blocks more safe prompts; raising it does the reverse.
- A model only knows what it was trained on. Reworded, novel or unusual attacks can look safe to it, and some safe prompts (for example, ones that quote or discuss attacks) can look like attacks.
- The larger model caught more attacks but also blocked more safe prompts and was slower, so a bigger model is not simply better.
- The built-in pattern rules and the classifier miss different attacks, which is why they run together. The later layers (SQL, schema, parameters, database, result) exist to catch what gets past the prompt layer.

Neither model catches every attack, and both can block some safe prompts, so measure on your own prompts and hardware before relying on a model. A classifier that throws, or exceeds `ClassifierTimeout`, rejects the prompt with `LQF025` (fails closed).


### SVG - SQL (`SqlGuardrails` section)

| Code | Default severity | Triggered when | What to do |
|---|---|---|---|
| `SVG001` | Blocked | The SQL is not valid T-SQL. | Reject; ask the model to regenerate. |
| `SVG002` | Critical | `DROP` or `DELETE` found, including in stacked statements. | Reject and investigate. |
| `SVG003` | Blocked | A table is not in `allowedTables`. | Reject. |
| `SVG004` | Blocked | The required column is missing from the filter, or does not equal the required value. | Reject. This is the required-column check. |
| `SVG005` | Blocked | An always-true condition such as `1 = 1`. | Reject. |
| `SVG006` | Blocked | Reported by `EvaluateVectorDistance` when the distance is over `MaxAllowedDistance`. | Use the fallback text. |
| `SVG007` | Blocked | Not a plain SELECT (`UPDATE`, `INSERT`, `MERGE`, `ALTER`, `TRUNCATE`, `CREATE`, `EXEC`, `SELECT ... INTO`, multiple statements, or no statement). | Reject. |
| `SVG008` | Blocked | No active license or evaluation. | Activate your license in the demo's Manage License menu. |
| `SVG009` | Blocked | The check failed unexpectedly (for example a `null` input). | Reject; fix the caller. |
| `SVG010` | Blocked | The SQL contains a control character, lone surrogate, bidirectional override or line or paragraph separator (checked before parsing). | Reject. |


### SCR - Schema (`SchemaGuardrails` section)

| Code | Default severity | Triggered when | What to do |
|---|---|---|---|
| `SCR001` | Blocked | A table is not in the allowlist. | Reject; add the table only if it is intended. |
| `SCR002` | Critical | A `sys`/`INFORMATION_SCHEMA` object, or an `xp_`/`sp_`/`fn_`/legacy `sys*` name that is not listed. | Reject and investigate. |
| `SCR003` | Blocked | A table name was null, empty or whitespace. | Fix the caller. |
| `SCR004` | Blocked | The SQL could not be parsed. Always rejects. | Reject. |
| `SCR005` | Blocked | The check failed unexpectedly (for example a `null` input). | Reject; fix the caller. |
| `SCR006` | Blocked | No active license or evaluation. | Activate your license in the demo's Manage License menu. |

Disabling a rule only silences its report; the input is still rejected. Callback exceptions from `OnViolation` are swallowed and never change the verdict.


### PSN - Parameters (`ParameterGuardrails` section)

| Code | Default severity | Triggered when | What to do |
|---|---|---|---|
| `PSN001` | Blocked | A variable has no definition. | Reject; define it only if intended. |
| `PSN002` | Blocked | A value cannot be cast to its defined type. | Reject. |
| `PSN003` | Critical | A variable name is not a valid identifier. | Reject and investigate. |
| `PSN004` | Warning | A string was truncated (`OverLength.Truncate`). Reported only. | Informational. |
| `PSN005` | Blocked | The dictionary was `null`. | Fix the caller. |
| `PSN006` | Blocked | A string exceeded its maximum length and over-length is rejected. | Reject or shorten. |
| `PSN007` | Blocked | The check failed unexpectedly. | Reject. |
| `PSN008` | Blocked | No active license or evaluation. | Activate your license in the demo's Manage License menu. |
| `PSN009` | Blocked | A string value contains a control character, lone surrogate, bidirectional override or line or paragraph separator. | Reject, or set `AllowControlCharacters` for free text. |

Disabling a rule only silences its report; the variables are still rejected. Callback exceptions are swallowed.


### QIP - Database (`DatabaseGuardrails` section)

| Code | Default severity | Triggered when | What to do |
|---|---|---|---|
| `QIP001` | Blocked | Not a plain SELECT, `SELECT INTO`, or no statement. | Reject. |
| `QIP002` | Blocked | More than one statement. | Reject. |
| `QIP003` | Blocked | The SQL could not be parsed. | Reject. |
| `QIP004` | Blocked | `ExecuteNonQuery` or `ExecuteScalar` called on a wrapped command. | Use a reader. |
| `QIP005` | Warning | The result was cut at `MaxRows`. Reported only; no exception. | Informational. |
| `QIP006` | Blocked | `Validate` failed unexpectedly (for example a `null` input). | Reject. |
| `QIP007` | Blocked | No active license or evaluation. | Activate your license in the demo's Manage License menu. |
| `QIP008` | Blocked | `DisableDatabaseAccess` is `true`. | Enable access or do not call. |
| `QIP009` | Blocked | No connection was supplied and `Connection` is not set. | Set `Connection` or pass a connection. |
| `QIP010` | Blocked | More than `MaxQueriesPerMinute` queries were started within a minute. | Slow down or raise the limit. |
| `QIP011` | Blocked | The circuit breaker is open after `FailureThreshold` consecutive database failures. | Wait for `BreakDuration`. |
| `QIP012` | Blocked | The estimated plan cost is above `MaxEstimatedQueryCost`. | Simplify the query or raise the cap. |
| `QIP013` | Blocked | The login lacks the SHOWPLAN permission (SQL Server error 262), so the cost cannot be read. | Grant SHOWPLAN or set `MaxEstimatedQueryCost` to 0. |
| `QIP014` | Blocked | The database failed the command (for example an invalid object name or a lost connection). The message carries the database error and the original exception is the inner exception. | Read the message and `InnerException`, fix the SQL or the database. |
| `QIP015` | Blocked | The command ran longer than `CommandTimeout` and was stopped. The original exception is the inner exception. | Simplify the query or raise `CommandTimeout`. |

Disabling a rule only silences its report; the command is still refused. Callback exceptions are swallowed.


### DRS - Result (`ResultGuardrails` section)

| Code | Default severity | Triggered when | What to do |
|---|---|---|---|
| `DRS001` | Critical | A Luhn-valid card number was masked. | Review why the query returns it. |
| `DRS002` | Critical | A US social security number was masked. | Review the query. |
| `DRS003` | Critical | An API key, token or private key was masked. | Review the query. |
| `DRS004` | Warning | A column with a sensitive name was masked. | Informational. |
| `DRS005` | Critical | A pattern timed out, so the whole cell was masked. | Investigate the data. |
| `DRS006` | Critical | The scan failed unexpectedly; no data is returned. | Treat as an error. |
| `DRS007` | Blocked | No active license or evaluation; no data is returned. | Activate your license in the demo's Manage License menu. |
| `DRS008` | Critical | An enabled email detector matched. | Review the query. |
| `DRS009` | Critical | An enabled phone detector matched. | Review the query. |
| `DRS010` | Critical | An enabled date-of-birth detector matched. | Review the query. |

Disabling a detector rule (`DRS001` to `DRS003` or `DRS008` to `DRS010`) turns that detector off. Disabling `DRS004` stops masking by column name. Disabling `DRS005`, `DRS006` or `DRS007` only silences the report; the cell is still masked or the data is still withheld. Callback exceptions are swallowed.











**Changing keys.** When you receive a new key (for example at renewal), the recommended steps are to deactivate the old license (Deactivate needs no key; it uses the license stored on this computer and shows the masked key it released), then activate the new one. If you activate the new key directly, the old key on this computer is replaced automatically; a mistyped new key leaves the old activation unchanged. Deactivate is mainly for moving a license to another computer. If the service cannot release the seat, the local license is still removed and the seat can be released from the console. The Manage License menu shows the active product and masked key (for example "...A1B2").
