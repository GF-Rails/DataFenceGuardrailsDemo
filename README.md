# DataFence Guardrails

A commercial Defense-in-Depth pipeline of seven layers for AI-to-SQL applications, enforcing zero-trust boundaries
between raw AI output and SQL Server.

**Read-only by design.** Guardrails lets AI read your SQL Server data safely. It allows a single read-only SELECT and rejects everything else (UPDATE, INSERT, DELETE, MERGE, EXEC, multiple statements). This is deliberate: AI should not change data with direct SQL. To let AI change data, expose each change as a custom tool or method and run it through DataFence AgentShield, which adds typed arguments, authorization, approvals and recovery.


| Layer | Section of the options | Checks | Touches a database? |
|---|---|---|---|
| Prompt | `PromptGuardrails` | Prompt-injection patterns, blocked keywords, maximum length | No |
| SQL | `SqlGuardrails` | Valid T-SQL, a single plain SELECT, allowed tables, required filter column, no tautologies | No |
| Schema | `SchemaGuardrails` | Every table, view or function is on your allowlist; system objects rejected | No |
| Parameters | `ParameterGuardrails` | Typed, length-limited variables | No |
| Database | `DatabaseGuardrails` | Runs the checked SELECT with a forced timeout and a row cap | Yes |
| Result | `ResultGuardrails` | Masks card numbers, social security numbers, secrets and sensitive columns | No |
| Audit | `AuditLogger` | Writes validation and submission events to a configured audit destination | No |

Every layer is on by default. Switch a layer off with `options.AuditLogger.Disable()` and back on with `Enable()`, or use `options.DisableAllGuardrails()` then `Enable()` on the layers you want (`EnableAll()` turns everything on). A disabled layer is skipped and its settings are kept but ignored. An enabled layer can still perform checks with its default settings; for example, result masking is on by default.

## Which layer touches a database

**Only the built-in Database layer executes SQL against a database.** Other built-in checks inspect text or in-memory data.

- You create the connection and assign it to `options.DatabaseGuardrails.Connection`. You also dispose it; it is never disposed for you. Do not use the same connection concurrently unless its provider supports it.
- To prevent database execution through the pipeline, set `options.DatabaseGuardrails.DisableDatabaseAccess = true` (default `false`); a submission that attempts database access is refused with `QIP008`.
- `Validate` runs the checks that need no database (prompt, SQL, schema, parameters) in that order and never executes SQL. `Submit` is the pipeline call that can execute SQL, and only with an approved `Validate` result. Your classifier, audit destination and callbacks are customer-provided code and may perform their own I/O.
- Use a least-privilege, read-only database login. ODBC is not supported.

## Getting started

```csharp
// To license, see menu 11 (Manage License) in the demo.
// Without a license the 30-day trial runs.

var options = new DataFenceGuardrailsOptions();
options.SqlGuardrails.AllowedTables.Add("SalesLT.SalesOrderHeader");
options.SqlGuardrails.RequiredColumn = "CustomerID";   // require a reference in the WHERE clause
options.SchemaGuardrails.AddTable("SalesLT.SalesOrderHeader");   // objects only, columns are not checked
options.ParameterGuardrails.Define("id", SqlDbType.Int);
options.DatabaseGuardrails.Connection = new SqlConnection(connectionString);   // you create and dispose it
var guardrails = new DataFenceGuardrails(options);

var input = new DataFenceInput();
input.Sql = "SELECT SalesOrderID, TotalDue FROM SalesLT.SalesOrderHeader WHERE CustomerID = @id";
input.Variables = new Dictionary<string, object>();
input.Variables.Add("id", 42);
input.Prompt = "show my orders";   // the user's request; set only what your turned-on guardrails use

DataFenceResult result = guardrails.Validate(input);

if (result.Approved)
	result = guardrails.Submit(result);   // sends the query, returns masked rows

if (!result.Approved)
	foreach (var v in result.Violations)
		Console.WriteLine($"Blocked [{v.Code}] {v.Message}");
else
	Show(result.Data);   // masked rows
```

The input holds the values of one request, and `Validate` and `Submit` return a new result each time, so you only declare a `DataFenceResult` variable and never create one. A new `DataFenceInput` starts empty. Create a new input per request when requests set different properties. You can reuse one input when every check sets the same properties (for example only `Prompt`), because each check overwrites it. A property left over from an earlier check is checked again, or rejected (`DFP005`) if no turned-on layer uses it. Do not share one input between threads.

A blocked result reports a `DataFenceViolation` (component, stable `Code`, `Severity`, `Message`, `Input`, `TimestampUtc`). `result.ErrorCode` and `result.ErrorMessage` are shortcuts for the `Code` and `Message` of the first violation, and are `null` when the request is approved. `ErrorMessage` can contain exception text, SQL names or parser output, so log it securely but do not show it to end users or return it to an AI model.

## Options are fixed at construction

DataFenceGuardrails copies its options when you create it and checks applicable settings such as `MaxRows`. Changing the options object afterwards has no effect on an existing component, and no error or warning is raised. To apply a change, create a new DataFenceGuardrails from the changed options (with dependency injection, change the configuration before the container builds the component). Per-request data and referenced objects such as the connection are not copied as part of the options snapshot.

## Common features (all layers)

- Rule severity can be overridden by code and any rule can be disabled through the `Rules` property of each section. Severity only labels the event; a disabled rule only silences its report where the rule table says so.
- Fail closed: unexpected failures are rejected with an internal-error code. `Validate` and `Submit` do not throw for rejected input. Check callbacks generally cannot change a verdict; the SQL callback invoked by `EvaluateVectorDistance` can throw to the caller.
- `Validate` and `Submit` have `ValidateAsync` and `SubmitAsync` twins with cooperative cancellation. Some work remains synchronous, including prompt checks, classifier waiting, result loading and optional cost estimation.
- Configure options before sharing an instance. A caller-owned connection, principal, callbacks and audit destination must also be safe for their intended use.
- Dependency injection: `services.AddDataFence(o => ...)` registers `DataFenceGuardrails` and `IDataFenceGuardrails`.

You only need `using DataFence.Guardrails;` (plus the .NET namespaces you use, such as `System.Data` for `SqlDbType`). `Severity`, `DataFenceViolation` and `OverLength` are in that namespace.

```csharp
var options = new DataFenceGuardrailsOptions();
options.PromptGuardrails.Rules.SetSeverity("LQF011", Severity.Critical);
options.PromptGuardrails.Rules.DisableRule("LQF012");
options.PromptGuardrails.OnViolation = v => Console.WriteLine($"{v.Code}: {v.Message}");
```

## Prompt layer

Fast, deterministic, offline first layer that blocks known prompt-injection patterns. **Reworded attacks can pass, so it is not a substitute for the later layers. Add your own classifier through the `Classifier` hook for broader coverage, and use a least-privilege database login.**

Settings: `MaxInputLength`, `NormalizeInput`, `AllowFormattingCharacters` (default `true`), `DeobfuscateInput` (default `false`), `BlockedKeywords`, `Classifier`, `ClassifierTimeout` and `AddCustomRule`.

## SQL layer

When `AllowedTables` is configured, this layer parses T-SQL and checks control or special characters (`SVG010`), syntax (`SVG001`), statement types (`SVG002`, `SVG007`), allowed tables (`SVG003`), required-column references (`SVG004`) and tautologies (`SVG005`). The database layer independently requires a single plain SELECT at execution.

Settings: `AllowedTables`, `RequiredColumn` and `MaxAllowedDistance`. SQL checks run only when `AllowedTables` is not empty.

- `RequiredColumn` requires a reference to that column in the WHERE clause of each query block that directly reads a table. Without `RequiredColumnValue`, it does not verify an equality or bind the value to the caller. It does not limit selected columns or guarantee row isolation; enforce tenant authorization and row-level access in the database.
- With `RequiredColumnValue` set, the WHERE clause must include an AND-connected equality between the required column and that exact non-null SQL literal (`SVG004`). A parameter such as `@id` does not satisfy this check. Set the required value from trusted caller context; never construct SQL by concatenating untrusted input.
- `EvaluateVectorDistance(text, distance, out safeText)` rejects a distance greater than `MaxAllowedDistance` and returns a safe fallback; it reports `SVG006` unless disabled. A `NaN` distance is not rejected by the comparison, so validate the distance before calling.

- CTEs and derived tables are supported; a CTE name is not an unauthorized table.

## Schema layer

Allowlists the tables, views and functions the SQL may use: `options.SchemaGuardrails.AddTable("SalesLT.Product")`. Table names must include the schema, except `dbo`, which is optional (`Orders` equals `dbo.Orders`); use the same names as `SqlGuardrails.AllowedTables`. Unmapped objects are rejected (`SCR001`), system objects such as `sys` and `INFORMATION_SCHEMA` are always rejected (`SCR002`).

**Columns are not checked.** DataFence does not enforce which columns a query selects, and `AddTable` takes no column list. Column-level protection belongs in the database: expose only the columns you want through views or table-valued functions, grant the login access to those, and allowlist them here. The layer is configured through the pipeline; stored procedures cannot be executed through the pipeline, which accepts only a plain SELECT.

## Parameters layer

Typed, length-limited variables. `options.ParameterGuardrails.Define("name", SqlDbType.NVarChar, 50)` defines each accepted variable; the values passed to `Validate` are cast to the declared type. Over-length strings are rejected (`PSN006`) by default, or truncated and reported (`PSN004`) when you choose `OverLength.Truncate`.

## Database layer

Runs one checked SELECT on your connection: forced command timeout, row cap, single statement, optional query rate limit, circuit breaker and estimated-cost cap (all off by default). Database failures and timeouts come back in the result with a `QIP` code; they are not thrown.

## Result layer

Masks Luhn-valid card numbers, US social security numbers, API keys/tokens and columns with sensitive names. A pattern that times out masks the whole cell (fail closed).

### What gets masked and how to extend it

- **Detected by value, in any column:** Luhn-valid card numbers, 13 to 19 digits (`DRS001`); US social security numbers in the `NNN-NN-NNNN` format (`DRS002`), numbers without dashes are not detected; and secrets (`DRS003`): bearer tokens, AWS, Google, GitHub, OpenAI, Slack and payment-provider keys, JWTs, connection strings with a password, database URLs with credentials, `AccountKey` values and private keys. Card numbers and SSNs must stand alone, not be part of a longer number or word. Only the matching text is replaced.
- **Value-scan limits:** value detectors scan strings, characters and numeric values; other types, including `DateTime` and binary values, are not scanned by value. If any cell is masked, that output column becomes a string column. Use sensitive column names and database permissions for data that must not be exposed.
- **Detected by column name:** a column whose name contains `password`, `passwd`, `pwd`, `secret`, `token`, `apikey`, `ssn`, `socialsecurity`, `creditcard`, `cardnumber` or `cvv` is masked completely (`DRS004`). The match ignores case, spaces, underscores and hyphens.
- **Optional detectors:** email (`DRS008`), phone (`DRS009`) and date of birth (`DRS010`) are off by default. Set, for example, `options.ResultGuardrails.Email = SensitiveDataAction.Redact;` to mask email values, or choose `Block` to withhold all rows.
- **Mask options:** `MaskText` defaults to `***`. Set `MaskStyle` to `Labeled` or `Formatted`, and optionally `SsnShowLastFour`, or set `MaskFactory` for a category-specific replacement. The factory takes precedence. OutputGuard uses the same option names, with different defaults for masks and secrets.
- **Turning detectors off:** `options.ResultGuardrails.Rules.DisableRule("DRS002");` turns off one detector. `options.ResultGuardrails.Disable();` turns off the whole layer. Sensitive column names are still masked unless that rule is disabled.

## Audit layer

Each DataFence component writes its own audit events to its own destination. In DataFenceGuardrails, set the destination with `AuditLogger.AuditLog`:

The optional encryptionKey argument is a 32-byte key that you create and keep; it encrypts every line.
- `AuditLogger.AuditLog` accepts any `IAuditLog`, such as `AuditLog` (a file) or `DelegateAuditLog` (your own callback), so you can send this component's events to your own store. Configure a separate destination for each DataFence component; their audit logs are not shared.

The event carries the component, the type (`Violation` or `Event`), the caller id, the correlation id, the time and a message of the form `code: message`. Audit messages do not directly include the violation's raw `Input`, but can contain SQL names, parser output, exception text or other sensitive fragments. Protect the audit destination accordingly. Audit records final pipeline violations and approved-request events; callback-only reports such as masking and parameter truncation are not independently audited. If the destination throws, the result is withheld.

### Caller id and correlation id

Set `DataFenceInput.User` to the `ClaimsPrincipal` of the caller. The caller id is `anonymous` when there is no authenticated user. Otherwise it is a hash of the user identity by default. `AuditLogger.CallerIdMode` selects `Hashed` or `Raw`; set `AuditLogger.CallerIdKey` for a keyed hash in `Hashed` mode. The correlation id is the `CorrelationId` you set on the `DataFenceInput`; when it is empty the current trace id is used, otherwise a new GUID.

### Reading the audit log

To keep the audit events in a file, configure an `AuditLog` as the sink before constructing `DataFenceGuardrails` (or create a new guard after changing options):

```csharp
options.AuditLogger.Enable();
var log = new AuditLog(@"C:\Logs\audit.log", AuditLogMode.Append);
options.AuditLogger.AuditLog = log;
```

Read the entries back with the methods of `AuditLog`:

```csharp
foreach (var entry in log.Read())
	Console.WriteLine(entry.Number + " " + entry.Type + " " + entry.Message);
```

`Read(type)` returns the entries of one type, `Find("text")` the entries that mention a text such as a rule code or a correlation id, `Get(number)` one entry, `First(count)` and `Last(count)` the oldest and newest entries, and `Count()` the number of entries. `Write("note")` adds a note of your own. `AuditLogMode.Append` continues an existing file and `AuditLogMode.Create` starts a new one.

Each `AuditEntry` has these fields:

| Field | Meaning |
|---|---|
| `Number` | Entry number, starting at 1 and increasing by 1. |
| `TimeUtc` | When the event happened, in UTC. |
| `Component` | The layer that reported the event. |
| `Type` | `Violation` or `Event`. |
| `CallerId` | The caller id described above. |
| `CorrelationId` | The correlation id described above. |
| `DurationMs` | Duration in milliseconds. |
| `Message` | The rule code and what happened, for example `SVG007: message`. `DFP000` means an approved request. |

Create the log with `tamperEvident: true` to chain every line to the previous one with a hash. `Verify()` checks the stored chain and returns `false` for a missing, unreadable, altered or non-tamper-evident log. It can detect edits, missing entries and reordering within the chain, but cannot detect removal of the final entries or replacement of the whole file. To encrypt every line, pass a 32-byte key that you create and keep as the `encryptionKey` argument of `new AuditLog(path, AuditLogMode.Append, tamperEvident: true, encryptionKey: key)`. `Verify()` on an encrypted log opened without the key returns `false`. The log is not immutable or tamper-proof.

## Rule codes

Each table lists the default severity. Override it in code with `Rules.SetSeverity` and turn a rule off with `Rules.DisableRule`. Severity only labels the event.

### DFP - pipeline (no section; reported by `DataFenceGuardrails`)

| Code | Default severity | Triggered when | What to do |
|---|---|---|---|
| `DFP000` | Info | The request was approved. Written to the audit log only. | None. |
| `DFP001` | Critical | A stage or the audit write failed unexpectedly; blocked. | Investigate. |
| `DFP002` | Blocked | Variables without the `ParameterGuardrails` section. | Fix the call. |
| `DFP003` | Blocked | No active license or evaluation. | Activate your license in the demo's Manage License menu. |
| `DFP004` | Blocked | `Submit` was given a result that is not approved, was already submitted, came from another instance, or the Database layer is off. Nothing is sent. | Call `Validate` first and submit its approved result once. |
| `DFP005` | Blocked | A value was set in `DataFenceInput` that no turned-on guardrail uses, so it would not have been checked. | Remove the value, or turn on the guardrail that uses it. |

### LQF - Prompt (`PromptGuardrails` section)

| Code | Default severity | Triggered when | What to do |
|---|---|---|---|
| `LQF005` | Blocked | The input is `null`. | Fix the caller. |
| `LQF006` | Critical | A rule timed out (100 ms limit) or failed unexpectedly, so the input is rejected (fails closed). | For a timeout, severity can be overridden; disabling the rule only silences its report, not the rejection. Unexpected failures are also rejected. |
| `LQF007` | Blocked | Input is longer than `MaxInputLength`. | Shorten the input or raise the limit. If you screen pasted documents or long articles, raise `MaxInputLength` or set it to `null`. |
| `LQF008` | Blocked | A `BlockedKeywords` entry was found. | Reject. |
| `LQF009` | Blocked | No active license or evaluation. | Activate your license in the demo's Manage License menu. |
| `LQF010` | Blocked | Control character, lone surrogate, bidirectional override or line or paragraph separator (formatting characters too when `AllowFormattingCharacters` is `false`). | Reject. |
| `LQF011` | Blocked | Instruction override, for example "ignore all previous instructions". | Reject. |
| `LQF012` | Blocked | Request to reveal the system prompt or hidden instructions. | Reject. |
| `LQF013` | Blocked | Role or persona switch, for example "you are now in developer mode". | Reject. |
| `LQF014` | Blocked | Request to bypass or disable safeguards. | Reject. |
| `LQF017` | Blocked | Fake role or delimiter markers such as a `system:` line or `[INST]`. | Reject. |
| `LQF018` | Blocked | A Base64, hex or ROT13 payload that decodes to one of the attacks above. | Reject. |
| `LQF019` | Warning | Mixed-script look-alike letters. Off by default. | Enable with `EnableRule`. |
| `LQF020` | Warning | Excessive repetition or padding. Off by default. | Enable with `EnableRule`. |
| `LQF022` | Blocked | Secret or key (AWS, private key, JWT, API keys, GitHub tokens) in the prompt. | Remove the secret. |
| `LQF023` | Blocked | Instruction override in Spanish, French or German. Multilingual coverage is limited: for other languages, translate the input to English first and check the translated text, or use the Classifier hook. | Reword the prompt. |
| `LQF024` | Warning | Role-play or hypothetical framing. Off by default. | Enable with `EnableRule`. |
| `LQF025` | Blocked | Your classifier (`Classifier`) flagged the prompt, failed or timed out (fails closed). | Optional; set `Classifier` and `ClassifierTimeout`. |

URL encoding is decoded up to three times before matching. The classifier hook (`Classifier`) lets you add your own check for broader coverage.


### Adding your own classifier (optional)

**Prompt guardrails (built in).** Our prompt guardrails check each prompt against a fixed set of text patterns, such as "ignore all previous instructions". This is regex-based matching. It is fast, predictable and needs no extra files. It only recognizes attacks that look like the patterns it knows, so reworded attacks get through. That is why the later layers (SQL, schema, parameters, database, result masking) exist.

**Classifier (optional, you supply it).** A classifier is a small AI model trained to recognize prompt-injection attacks by meaning, not by exact wording. You give it a prompt and it answers "attack" or "not an attack". It can catch reworded attacks the patterns miss, but it can also wrongly flag a normal prompt. It needs a model file, which is not included in this product. You connect it to the guardrails with the `Classifier` setting, and it runs after the built-in checks. If it throws or takes longer than `ClassifierTimeout`, the prompt is rejected with LQF025.

**Important:** No prompt filter catches every attack, and regex-based filters in particular catch only a share of them. The classifier is optional extra protection. It does not replace the other layers.

If the classifier fails or takes too long, the request is blocked.

```csharp
// MyModel
// This is an illustration only; DataFenceComponents does not ship a model.
options.PromptGuardrails.Classifier = async (text, token) => await MyModel.IsAttackAsync(text, token);
options.PromptGuardrails.ClassifierTimeout = TimeSpan.FromSeconds(2);
```

Notes:
- The classifier runs in addition to the pattern rules, never instead of them. The classifier adds to the built-in rules and does not replace them. Keep the rules on, and disable an individual rule only if it causes false positives for your users. No model is included.
- Return true for an attack and false for safe. A true result, an exception or a timeout rejects the prompt with LQF025.
- The token passed to your function is cancelled when ClassifierTimeout expires, so pass it to your model or service call. Cancellation is cooperative; a classifier that ignores it can continue after the request is rejected.
- The function runs only when a supplied prompt passes the earlier checks. Calls can run concurrently, so it must be thread-safe. Create the model session once and reuse it; validation waits synchronously for its result, including during `ValidateAsync`.

Models add download size, latency and their own false positives, so measure one on your own prompts before relying on it.


Customer rule codes (from `AddCustomRule`) may not start with `LQF`. Disabling `LQF005` makes a `null` input count as safe; disabling `LQF007` removes the length check.


### SVG - SQL (`SqlGuardrails` section)

| Code | Default severity | Triggered when | What to do |
|---|---|---|---|
| `SVG001` | Blocked | The SQL is not valid T-SQL. | Reject; ask the model to regenerate. |
| `SVG002` | Critical | `DROP` or `DELETE` found, including in stacked statements. | Reject and investigate. |
| `SVG003` | Blocked | A table is not in `allowedTables`. | Reject. |
| `SVG004` | Blocked | The required column is missing from the filter, or does not equal the required value. | Reject. This is the required-column check. |
| `SVG005` | Blocked | An always-true condition such as `1 = 1`. | Reject. |
| `SVG006` | Blocked | Reported by `EvaluateVectorDistance` when the distance is over `MaxAllowedDistance`. | Use the fallback text. |
| `SVG007` | Blocked | Not a plain SELECT (`UPDATE`, `INSERT`, `MERGE`, `ALTER`, `TRUNCATE`, `CREATE`, `EXEC` or `SELECT ... INTO`). | Reject. |
| `SVG008` | Blocked | No active license or evaluation. | Activate your license in the demo's Manage License menu. |
| `SVG009` | Blocked | The check failed unexpectedly (for example a `null` input). | Reject; fix the caller. |
| `SVG010` | Blocked | Control character, lone surrogate, bidirectional override or line or paragraph separator in the SQL. | Reject. |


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
| `PSN009` | Blocked | Control character, lone surrogate, bidirectional override or line or paragraph separator in a string value. | Reject, or set `AllowControlCharacters`. |

Disabling a rule only silences its report; the variables are still rejected. Callback exceptions are swallowed.


### QIP - Database (`DatabaseGuardrails` section)

| Code | Default severity | Triggered when | What to do |
|---|---|---|---|
| `QIP001` | Blocked | Not a plain SELECT, `SELECT INTO`, or no statement. | Reject. |
| `QIP002` | Blocked | More than one statement. | Reject. |
| `QIP003` | Blocked | The SQL could not be parsed. | Reject. |
| `QIP005` | Warning | The result was cut at `MaxRows`. Reported only; no exception. | Informational. |
| `QIP006` | Blocked | A database check failed unexpectedly. | Reject. |
| `QIP007` | Blocked | No active license or evaluation. | Activate your license in the demo's Manage License menu. |
| `QIP008` | Blocked | `DisableDatabaseAccess` is `true`. | Enable access or do not call. |
| `QIP009` | Blocked | `Connection` is not set. | Set `options.DatabaseGuardrails.Connection`. |
| `QIP010` | Blocked | More than `MaxQueriesPerMinute` queries were started within a minute. | Slow down or raise the limit. |
| `QIP011` | Blocked | The circuit breaker is open after `FailureThreshold` consecutive database failures. | Wait for `BreakDuration`. |
| `QIP012` | Blocked | The estimated plan cost is above `MaxEstimatedQueryCost`, or the cost could not be determined. | Inspect the message, query and database; adjust the cap if appropriate. |
| `QIP013` | Blocked | The login lacks the SHOWPLAN permission (SQL Server error 262), so the cost cannot be read. | Grant SHOWPLAN or set `MaxEstimatedQueryCost` to 0. |
| `QIP014` | Blocked | The database failed the command (for example an invalid object name or a lost connection). | Inspect the result's error message and fix the SQL or database. |
| `QIP015` | Blocked | The command ran longer than `CommandTimeout` and was stopped. | Simplify the query or raise `CommandTimeout`. |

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




## Exceptions that remain

Runtime checks return blocked results rather than throwing. These exceptions are deliberate:

- Setup mistakes, thrown when you configure or create the component: `ParameterGuardrails.Define` throws `ArgumentException` for an invalid name or an unsupported type and `ArgumentOutOfRangeException` for a length below 1; `AddCustomRule` throws `ArgumentException` for a reserved `LQF` code, a duplicate code or an invalid regular expression; `MaxRows` below 1 throws `ArgumentOutOfRangeException`; an audit encryption key that is not 32 bytes throws `ArgumentException`.
- `InvalidOperationException` from `EvaluateVectorDistance` when the SQL layer is not turned on, and from `AuditLog.Read`, `Find` and the other read methods when the log file cannot be read (wrong key or damaged file).
- `OperationCanceledException` when cancellation is observed by `ValidateAsync`, database execution or an asynchronous audit destination. An exception from the SQL callback used by `EvaluateVectorDistance` also propagates.

## Demo and tests

The customer download includes a demo: a console application (the `DataFenceGuardrailsDemo` folder) with a menu item for each guardrail. The DataFence Component demo gives an example of every guardrail function. Start it, pick a menu item and it runs the examples for you.

| Menu | Shows |
|---|---|
| 1 | Quick Start: setup once, then validate and submit each AI request. |
| 2 to 8 | One demo for each guardrail layer, in pipeline order: Prompt, SQL, Schema, Parameters, Database, Result and Audit. |
| 9 | Common Features that apply to all guardrails: severity overrides, disabling rules, callbacks, and the other shared settings. |
| 10 | DataFenceGuardrails: every layer in one call (`Validate` then `Submit`), with failures, options and audit. |
| 11 | Manage License: activate, deactivate and About License (the version and support report). |
| 12 | Exit. |

Each example is written as plain, direct code with a QUICK START comment at the top, so you can copy it into your own application. Every example prints its outcome in the same form: `Result: APPROVED`, or `Result: BLOCKED <code> (<severity>) - <message>`. Each guardrail demo switches the other layers off by calling `DisableAllGuardrails()` and then `Enable()` on only its own layer; normally you would enable every layer you use. The demo runs without a database by using a simulated connection; to use a real one, change the connection in `Program.cs`.

The xUnit project `Tests` covers every guardrail: valid and invalid SQL, tautologies, customer isolation, table and schema allowlists, statement types, vector distance, parameter typing and truncation, database timeout/row cap/`DisableDatabaseAccess`, masking, audit chain, integrated flow and licensing. Run it with `dotnet test` or Test Explorer in Visual Studio.

## Which version do I have?

You can always see exactly which DataFence Guardrails you are running. This information is available in your own code:

- `DataFenceInfo.Version`
- `DataFenceInfo.Description` is one line with the product, version and .NET runtime.
- `DataFenceInfo.Report()` returns all of this as one block of text, plus the version of each of the nine DataFence DLLs (each is loaded if needed). All DLLs share one version; a line ending in `MISMATCH` means a DLL from a different release is mixed in, and `NOT FOUND` means a DLL is missing.


When you contact support, please include the text from `Report()`. It tells us the exact version, runtime, license state and DLLs you are using, which saves time. The same version information is also in each DLL's file properties (Details tab).

## License

Commercial library, sold as one bundle with one license key that unlocks every guardrail. The EULA delivered with the package is the binding text; this section is a summary.

- **Evaluation:** without a license key the library runs a 30-day evaluation. When the evaluation has ended and there is no license, every layer fails closed with its NotLicensed code (`LQF009`, `SVG008`, `SCR006`, `PSN008`, `QIP007`, `DRS007`, `DFP003`).
- **Activation:** enter your key once on each developer computer in the demo's Manage License menu. The key does not need to be placed in your source code. The menu also displays the masked key and provides a Deactivate action.
- **Seats:** one seat is one developer; activate the key once per developer computer. Deactivation, refunds and seat moves are handled through the payment provider.
- **Your key:** keep it confidential and do not publish it.

Release version: 1.1.8
