# Changes

## 2.1.0

- `Pipeline` and `AsyncPipeline` now accept delegates directly in `End(...)`. Use `Func<TIn, TOut>`,
  `Func<TOut>`, `Action<TIn>`, or `Action` for synchronous pipelines and `AsyncFunc<TIn, TOut>`,
  `AsyncFunc<TOut>`, `AsyncAction<TIn>`, or `AsyncAction` for asynchronous pipelines.

## 2.0.0

### Breaking changes

- **Interaction APIs moved to the separate `Interactions` package.** This includes queries, commands, events,
  subscribers, handlers, handleables, and disposable helpers. If you use these APIs, reference `Interactions`
  and update your imports. Use `Interactions` for the core types and `Interactions.Executables` for
  `AsQuery()`, `AsCommand()`, `AsHandler()`, and `AsSubscriber()`.
- **Removed `Select()` and both `Where()` overloads from `Executables.Linq`.** LINQ query syntax over
  executables is no longer supported. Replace `Select(selector)` with `Then(selector)`. For filtering,
  use `Then(...)` to return an `Optional<T>` with the value when the predicate succeeds or `Optional<T>.None`
  otherwise. Executor enumeration through `ForEach()` and `ForEachMany()` is unchanged.
- **Removed `PreventReentrance()` from `PolicyBuilder` and `AsyncPolicyBuilder` along with `ReentranceException`.**
  If you need to block nested execution, implement the check in a custom policy and update any code that
  catches `ReentranceException`.

## 1.0.0

Initial public release under the `Executables` package name.

Highlights:

- executable and executor abstractions promoted to the center of the library model,
- execution operators added,
- policies and maps added,
- policy handlers deprecated,
- direct handler-based data transformation deprecated in favor of executable maps,
- executable and handleable interfaces extracted,
- event handling model revised,
- multiple bug fixes and API refinements.