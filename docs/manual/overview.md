# Overview

`Executables` provides a small set of abstractions for making application behavior explicit.

The library is built around a few simple capabilities:

- describing work,
- composing work,
- executing work,
- decorating work with cross-cutting behavior.

Mapping, branching, validation, policy-based execution, and reversible contract adaptation all fit into the same core
model. `IIso<T1, T2>` makes bidirectional contract mapping explicit, while executors keep runtime concerns at the
execution boundary.

## What Problems It Solves

The library is most useful when application behavior starts spreading across UI callbacks, service methods, middleware,
validators, retry wrappers, and boundary adapters, making execution flow harder to reuse and reason about.

It is especially useful when you need to:

- wrap delegates into strongly typed reusable operations,
- compose logic from small steps,
- adapt the same logic to different contracts,
- apply guards, validation, retry, timeout, fallback, or context consistently,
- keep runtime behavior explicit without rewriting the composed flow.

## Design Goals

The API is built around a few practical principles:

- explicit execution instead of implicit call chains,
- composition over inheritance,
- small orthogonal abstractions,
- symmetry between synchronous and asynchronous usage,
- low-friction adaptation of existing code.

## When to Use It

`Executables` fits well in application-layer code where behavior should be:

- explicit,
- strongly typed,
- testable in isolation,
- reusable across multiple entry points,
- composable without introducing a heavy framework.

## When Not to Use It

The library is a better fit for systems that benefit from explicit composition and reusable execution rules. If the
application is small and straightforward direct method calls already express the behavior clearly, the extra abstraction
may not add much value.

It is also useful to be clear about what this library is not:

- a DI container,
- a distributed messaging system,
- a reactive stream library,
- a framework that dictates the full application architecture.
