# Conceptual Model

## Executables as the Core Abstraction

The model starts from one decision: treat behavior as a typed value with an explicit contract.

Once behavior has an explicit input and output contract, it can be composed, adapted, branched, reused, and exposed
through different runtime shapes without rewriting the logic itself.

## Separating Definition from Invocation

An `IExecutable<TIn, TOut>` describes behavior. An `IExecutor<TIn, TOut>` is the runtime object that actually performs
`Execute(...)`.

This split keeps the model flexible:

- executables are reusable, pure composition building blocks,
- executors are the runtime invocation boundary where policies and execution control are applied.

Because of that split, one executable composition can be reused with multiple runtime configurations. The same
`IExecutable<TIn, TOut>` can be turned into different executors with different policies, operators, context handling,
or result behavior, without changing the composition itself.

```mermaid
flowchart LR
    A[IExecutable] --> B[GetExecutor]
    B --> C[IExecutor]
    C --> D[Policies]
    C --> E[Context]
    C --> F[Result]
    C --> G[Operators]
    D --> H[Execute]
    E --> H
    F --> H
    G --> H
```

## Contract Adaptation and Reuse

Once behavior is expressed as an executable, the same composition can be reused in several ways without changing the
original flow:

- executed directly through an executor,
- adapted to a different input/output contract with `Map(...)`,
- lifted into async composition,
- decorated with policies, context, or result-shaping behavior.

```mermaid
flowchart TD
    A[Executable core] --> B[Compose]
    A --> C[Map]
    A --> D[ToAsyncExecutable]
    A --> E[GetExecutor]
    E --> F[Policies]
    E --> G[Context]
    E --> H[Result shaping]
```

## Composition Over Inheritance

The library prefers building behavior from small composable operations rather than embedding it into service
hierarchies or tightly coupled object graphs.

That has two practical effects:

- behavior can be assembled from reusable pieces without moving logic into inheritance structures,
- the same composed behavior can later be adapted, executed, or regrouped without rewriting the core flow.

## Sync and Async as Parallel APIs

Synchronous and asynchronous pipelines are modeled as parallel APIs with matching mental models.

The distinction stays explicit:

- sync chains stay simple,
- async chains stay strongly typed,
- mixed sync/async flows are supported through explicit adaptation.
