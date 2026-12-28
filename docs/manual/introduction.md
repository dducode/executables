# Introduction

`Executables` is a composable .NET library for modeling application behavior as reusable executable units.

The core idea is simple: define behavior once as composition, and decide later how that behavior should run.

That makes it possible to keep the same composition while executing it through different runtimes, with different
policies, operators, context setup, or error-handling behavior.

The library centers around a few related conceptual areas:

- `Executable` for pure composition and contract shape
- `Executor` for runtime behavior, policies, operators, and execution control
- `Pipeline` for middleware-style runtime assembly
- `Policy` for reusable runtime constraints and recovery rules
- `Iso` for explicit reversible adaptation between contracts

As a rule of thumb:

- start with `Executable`, `Then(...)`, and `Compose(...)` when defining behavior,
- move to `Executor` when execution needs policies, operators, context, or error handling,
- use `Pipeline`, `Policy`, and `Iso` when runtime composition or contract adaptation should stay explicit.

The rest of the manual expands this model from different angles:

- `Getting Started` shows the smallest useful workflow,
- `Overview` explains what the library is good at,
- `Conceptual Model` explains how the abstractions fit together.
