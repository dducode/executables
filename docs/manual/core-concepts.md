# Core Concepts

## Conceptual Areas

`Executables` is easiest to understand as a small set of related conceptual areas rather than as one flat API surface.

## Executable Core

`IExecutable<TIn, TOut>` represents behavior as a reusable typed value. `IExecutor<TIn, TOut>` is the object that
actually performs `Execute(...)`.

The asynchronous counterparts follow the same idea:

- `IAsyncExecutable<TIn, TOut>`
- `IAsyncExecutor<TIn, TOut>`

This is the foundation for reusable, strongly typed application behavior:

- executable objects define composition and contract shape,
- executor objects define runtime execution and runtime decoration.

Most composition starts on `IExecutable` through operators such as `Then(...)`, `Compose(...)`, `Fork(...)`, and
`Map(...)`.

For reversible transformations between two contracts, the library also provides `IIso<T1, T2>`.

## Contract Adaptation

The core model assumes that one executable contract can often be reused across several external boundaries.

That is why the API includes direct contract adaptation tools such as:

- `Map(...)` for one-way input/output adaptation,
- `IIso<T1, T2>` for explicit reversible adaptation,
- `ToAsyncExecutable()` for lifting sync composition into async form.

These tools keep adaptation explicit instead of hiding it inside delegate bodies.

## Operators and Policies

Operators and policies wrap execution around an executor.

They can either:

- preserve the contract, via `BehaviorOperator` / `AsyncBehaviorOperator`,
- adapt the contract, via `ExecutionOperator` / `AsyncExecutionOperator`.

Policies apply runtime rules such as validation, guards, retry, fallback, timeout, and cancellation.

## Result Shapes

Three common result shapes appear often in the library:

- `Unit` for "no meaningful value",
- `Optional<T>` for absence/presence flows,
- `Result<T>` for success/failure flows with preserved exception information.
