# Creating API Objects

## Creating Executables

`Executable.Create(...)` is the main sync entry point. `AsyncExecutable.Create(...)` is the async counterpart.

```csharp
IExecutable<int, int> square =
  Executable.Create((int x) => x * x);

IAsyncExecutable<int, int> doubleAsync =
  AsyncExecutable.Create(async (int x, CancellationToken token) =>
  {
    await Task.Delay(10, token);
    return x * 2;
  });
```

For multi-argument delegates, input is represented as a tuple.

```csharp
IExecutable<(int, int), int> sum =
  Executable.Create((int a, int b) => a + b);
```

## Identity Executables

`Executable.Identity<T>()` and `AsyncExecutable.Identity<T>()` create pass-through executables.

```csharp
IExecutable<int, int> identity = Executable.Identity<int>();
```

## Creating Executors

Executors are the runtime entry point for execution.

```csharp
IExecutor<int, string> getUser =
  Executable.Create((int id) => $"User-{id}")
    .GetExecutor();
```

## Creating Isomorphisms

`IIso<T1, T2>` models a reversible mapping between two contract shapes.

```csharp
IIso<Guid, string> guidText = Iso.Create<Guid, string>(
  guid => guid.ToString("N"),
  text => Guid.ParseExact(text, "N"));
```
