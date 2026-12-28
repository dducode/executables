# Execution Runtime

This section describes the executor runtime.

`IExecutable<TIn, TOut>` defines composition. `IExecutor<TIn, TOut>` is where execution actually happens, and where
runtime behavior can be added, wrapped, or controlled.

In practice, most runtime customization is done through:

- executor extension methods,
- explicit branching,
- policy pipelines,
- middleware pipelines.

Low-level execution operators are the advanced layer.

## Executors as the Runtime Surface

Once an executable becomes an executor through `GetExecutor()`, the same composition can be run with different runtime
behavior.

That includes:

- validation and guards,
- retry, timeout, and fallback,
- exception mapping and suppression,
- context initialization,
- result wrapping,
- caching, metrics, throttling, and scheduling.

The important point is that the executable composition stays unchanged. Only the runtime wrapper changes.

```mermaid
flowchart LR
    A[IExecutable same composition] --> B[GetExecutor]
    B --> C[IExecutor]
    C --> D[WithPolicy]
    C --> E[WithContext]
    C --> F[WithResult]
    C --> G[SuppressException.OfType ]
    D --> H[Validated runtime]
    E --> I[Context-aware runtime]
    F --> J[Result runtime]
    G --> K[Optional runtime]
```

## Result and Optional Wrappers

`Optional<T>` and `Result<T>` represent two different runtime result shapes.

Use `Optional<T>` when selected exceptions should be suppressed and represented as absence of value.
The same shape is also used by branching chains built from `Branch.When(...)` and `OrWhen(...)` before they are closed
with `OrElse(...)`.

```csharp
IExecutor<string, Optional<int>> parse =
  Executable.Create((string text) => int.Parse(text))
    .GetExecutor()
    .SuppressException()
    .OfType<FormatException>();
```

Use `Result<T>` when you want to keep success and failure information in the return value.

```csharp
IExecutor<string, Result<int>> runtime =
  Executable.Create((string text) => int.Parse(text))
    .GetExecutor()
    .MapException((FormatException ex) => new InvalidOperationException("Invalid number", ex))
    .WithResult();
```

These wrappers are useful when exception flow should become an explicit part of the executor contract.

## Explicit Branching

Branching is part of the executor runtime.

For condition-based routing, start with `Branch.When(...)`, continue with `OrWhen(...)`, and finish with `OrElse(...)`.

`When(...)` and `OrWhen(...)` return `Optional<T>` because each branch may either produce a value or skip handling.
`OrElse(...)` closes the chain with the final fallback and returns a regular non-optional result.

```mermaid
flowchart TD
    A[Input] --> B{When condition}
    B -->|matched| C[Run first executable]
    B -->|not matched| D[Optional.None]
    C --> E[Optional value]
    D --> F{OrWhen condition}
    E --> G[Return current optional value]
    F -->|matched| H[Run next executable]
    F -->|not matched| I[Optional.None]
    H --> J[Optional value]
    I --> K[OrElse fallback]
    J --> G
    K --> L[Final non-optional result]
```

```csharp
int state = 1;

IExecutor<Unit, string> stateText =
  Branch.When(() => state == 0, Executable.Create(() => "Init"))
    .OrWhen(() => state == 1, Executable.Create(() => "Running"))
    .OrElse(Executable.Create(() => "Unknown"));
```

You can also keep the chain in its optional form when no final fallback is needed.

```csharp
IExecutor<int, Optional<string>> classify =
  Branch.When((int value) => value < 0, Executable.Create((int value) => "negative"))
    .OrWhen(value => value > 0, Executable.Create((int value) => "positive"));
```

Branching executors can also be nested, because each branch itself is just another executor.

```csharp
bool topConditional = true;
bool nestedConditional = false;

IExecutor<Unit, int> executor = Branch
  .When(() => topConditional, Branch
    .When(() => nestedConditional, Executable.Create(() => 0))
    .OrElse(Executable.Create(() => 1)))
  .OrElse(Branch
    .When(() => nestedConditional, Executable.Create(() => 2))
    .OrElse(Executable.Create(() => 3)));
```

This makes the branching contract explicit:

- each conditional branch may either produce a value or skip handling,
- later branches run only when earlier ones produce `Optional.None`,
- the final `OrElse(...)` turns the chain back into a required result.

The same pattern is available for asynchronous execution through `AsyncBranch.When(...)`.

## Execution Context

`WithContext(...)` runs an executor inside a new `ExecutableContext`.

Inside execution, the ambient context is available through `ExecutableContext.Current`.
That availability is a runtime concern, not a property of executable composition by itself.

```csharp
IExecutor<int, string> getUser =
  Executable.Create((int id) =>
  {
    string tenant = ExecutableContext.Current?.GetOrDefault("tenant", "default") ?? "default";
    return $"{tenant}:{id}";
  })
  .GetExecutor()
  .WithContext(context =>
  {
    context.Name = "GetUser";
    context.Set("tenant", "eu-1");
  });
```

Nested contexts preserve the outer execution flow while creating a deeper scope for inner execution.

Context initialization is always unwound correctly, even when initialization or execution throws.

## Policies

Policies are the main structured way to add runtime rules around an executor.

Use them when execution should be constrained or controlled by reusable rules such as:

- validation,
- guards,
- retry,
- timeout,
- fallback,
- cancellation behavior.

```csharp
IAsyncExecutor<string, Result<int>> runtime =
  AsyncExecutable.Create(async (string text, CancellationToken token) =>
  {
    await Task.Delay(10, token);
    return int.Parse(text);
  })
    .GetExecutor()
    .WithPolicy(policy => policy
      .ValidateInput(text => !string.IsNullOrWhiteSpace(text), "Value is required")
      .Timeout(TimeSpan.FromSeconds(1)))
    .WithResult();
```

Policies belong to the runtime layer even when the underlying executable composition stays simple.

## Pipelines and Middlewares

`Pipeline` and `AsyncPipeline` build middleware-style executors.

Each `Use(...)` adds middleware that receives a typed `next` delegate and, when needed, an input value.
Calling `next` invokes the next middleware or, in the last step, the operation passed to `End(...)`.
Middleware can transform the input before calling `next` and the result after it returns.

`End(...)` returns an executor for the whole pipeline. Import `Executables.Pipelines` to pass a delegate
or an executable directly. The last middleware's `next` determines the input and output types of the
final operation.

```mermaid
flowchart LR
    A[Input] --> B[Use middleware 1]
    B --> C[Use middleware 2]
    C --> D[End operation]
    D --> E[Result to middleware 2]
    E --> F[Result to middleware 1]
    F --> G[Final result]
```

### Choose the final operation

Match the delegate passed to `End` to the last middleware's `next`. A missing input or result
corresponds to `Unit` in the builder. The delegate can omit that argument or return value.

| Final operation | `Pipeline` | `AsyncPipeline` |
| --- | --- | --- |
| Transform an input | `Func<TIn, TOut>` | `AsyncFunc<TIn, TOut>` |
| Produce a value without input | `Func<TOut>` | `AsyncFunc<TOut>` |
| Consume an input without returning a value | `Action<TIn>` | `AsyncAction<TIn>` |
| Run an action without input or result | `Action` | `AsyncAction` |

All four async delegates take a `CancellationToken` as their last parameter. Even when there is
no input value, the lambda still takes the token. Functions return `ValueTask<TOut>` and actions
return `ValueTask`.

To reuse an existing operation, pass an `IExecutable<TIn, TOut>` or `IExecutor<TIn, TOut>` to `End`.
The async equivalents are `IAsyncExecutable<TIn, TOut>` and `IAsyncExecutor<TIn, TOut>`.

### Transform an input

Here the last middleware passes an `int` to `next` and expects an `int` back. The outer middleware
handles strings, so the complete pipeline still maps `string` to `string`.

```csharp
using Executables;
using Executables.Pipelines;

IExecutor<string, string> executor = Pipeline
  .Use((string text, Func<string, int> next) =>
  {
    string normalized = text.Trim();
    int doubled = next(normalized);
    return $"Double length: {doubled}";
  })
  .Use((string text, Func<int, int> next) =>
  {
    int length = text.Length;
    return next(length);
  })
  .End(length => length * 2);

string result = executor.Execute("  demo  "); // "Double length: 8"
```

Pass the middleware's cancellation token to `next` to forward it to the final delegate.

```csharp
using Executables;
using Executables.Pipelines;

IAsyncExecutor<string, string> executor = AsyncPipeline
  .Use(async (string text, AsyncFunc<int, int> next, CancellationToken token) =>
  {
    int length = text.Trim().Length;
    int doubled = await next(length, token);
    return $"Double length: {doubled}";
  })
  .End((length, token) =>
  {
    token.ThrowIfCancellationRequested();
    return ValueTask.FromResult(length * 2);
  });

string result = await executor.Execute("  demo  "); // "Double length: 8"
```

### Omit an input or result

The following pipelines share a queue. The first uses `Action<string>` to store a trimmed message.
The second uses `Func<string>` to read a message. The third uses `Action` to clear the queue.

```csharp
using Executables;
using Executables.Pipelines;

var messages = new Queue<string>();

var store = Pipeline
  .Use((string text, Action<string> next) => next(text.Trim()))
  .End(messages.Enqueue);

var read = Pipeline
  .Use((Func<string> next) => $"Message: {next()}")
  .End(messages.Dequeue);

var clear = Pipeline
  .Use((Action next) => next())
  .End(messages.Clear);

store.Execute("  hello  ");
string result = read.Execute(); // "Message: hello"
clear.Execute();
```

The same three delegate shapes work with asynchronous I/O. Here `AsyncFunc<string>` reads
a line, `AsyncAction<string>` writes it, and `AsyncAction` flushes the writer. Each operation
receives the token forwarded by its middleware.

```csharp
using Executables;
using Executables.Pipelines;

using var reader = new StringReader("  hello  ");
using var writer = new StringWriter();

var read = AsyncPipeline
  .Use(async (AsyncFunc<string> next, CancellationToken token) => (await next(token)).Trim())
  .End(async token => await reader.ReadLineAsync(token) ?? string.Empty);

var write = AsyncPipeline
  .Use((string text, AsyncAction<string> next, CancellationToken token) => next($"Message: {text}", token))
  .End(async (text, token) => await writer.WriteAsync(text.AsMemory(), token));

var flush = AsyncPipeline
  .Use((AsyncAction next, CancellationToken token) => next(token))
  .End(async token => await writer.FlushAsync(token));

await write.Execute(await read.Execute());
await flush.Execute();
string result = writer.ToString(); // "Message: hello"
```

Keep each middleware chain synchronous or asynchronous. To combine both kinds of work, use
[executable composition](sync-and-async.md).

## Custom Execution Operators

Execution operators are useful when runtime behavior should be expressed as a reusable wrapper around an
executor.

The core abstractions are:

- `ExecutionOperator<TInOp, TInExec, TOutExec, TOutOp>`
- `BehaviorOperator<TIn, TOut>`
- `AsyncExecutionOperator<TInOp, TInExec, TOutExec, TOutOp>`
- `AsyncBehaviorOperator<TIn, TOut>`

`BehaviorOperator` preserves the contract. `ExecutionOperator` can adapt it.

Attach them with `Apply(...)`:

```csharp
IExecutor<string, string> executor =
  Executable.Create((string text) => int.Parse(text))
    .GetExecutor()
    .Apply(ExecutionOperator.Create((string text, IExecutor<string, int> next) =>
    {
      int value = next.Execute(text);
      return $"Parsed: {value}";
    }));
```

Async version:

```csharp
IAsyncExecutor<string, string> executor =
  AsyncExecutable.Create((string input, CancellationToken _) => ValueTask.FromResult(input.Trim()))
    .GetExecutor()
    .Apply(AsyncExecutionOperator.Create(async (string input, IAsyncExecutor<string, string> next, CancellationToken token) =>
    {
      string result = await next.Execute(input, token);
      return result.ToUpperInvariant();
    }));
```

For most application code, executor extensions, policies, and middleware are the more natural tools. Reach for custom
operators when you need a lower-level reusable runtime wrapper.

## Partial Execution

Executors also support partial execution for tuple-shaped inputs.

```csharp
IExecutor<(int, int), int> sum =
  Executable.Create((int x, int y) => x + y)
    .GetExecutor();

IExecutor<int, int> addFive = sum.Execute(5);
int first = addFive.Execute(3);   // 8
int second = addFive.Execute(10); // 15
int third = addFive.Execute(-2);  // 3
```

The same shape exists for async executors as well.
