using System.Diagnostics.Contracts;
using Executables.Core.Pipelines;
using Executables.Internal;

namespace Executables.Pipelines;

/// <summary>
/// Extension methods for building pipelines.
/// </summary>
public static class PipelineBuilderExtensions {

  /// <summary>
  /// Appends middleware step expressed as function with next func.
  /// </summary>
  /// <typeparam name="T1">Input type of the final composed executor.</typeparam>
  /// <typeparam name="T2">Input type accepted by current step.</typeparam>
  /// <typeparam name="T3">Input type of downstream function.</typeparam>
  /// <typeparam name="T4">Output type of downstream function.</typeparam>
  /// <typeparam name="T5">Output type produced by current step.</typeparam>
  /// <typeparam name="T6">Output type of the final composed executor.</typeparam>
  /// <param name="builder">Builder being extended.</param>
  /// <param name="middleware">Middleware delegate with downstream function access.</param>
  /// <returns>Builder with updated downstream type pair <typeparamref name="T3" />/<typeparamref name="T4" />.</returns>
  public static PipelineBuilder<T1, T3, T4, T6> Use<T1, T2, T3, T4, T5, T6>(
    this PipelineBuilder<T1, T2, T5, T6> builder,
    Func<T2, Func<T3, T4>, T5> middleware) {
    ExceptionsHelper.ThrowIfNull(middleware, nameof(middleware));
    return builder.Use(new AnonymousMiddleware<T2, T3, T4, T5>((input, executor) => middleware(input, executor.Execute)));
  }

  /// <summary>
  /// Appends middleware step expressed as function with downstream parameterless function.
  /// </summary>
  /// <typeparam name="T1">Input type of the final composed executor.</typeparam>
  /// <typeparam name="T2">Input type accepted by current step.</typeparam>
  /// <typeparam name="T3">Output type of downstream parameterless function.</typeparam>
  /// <typeparam name="T4">Output type produced by current step.</typeparam>
  /// <typeparam name="T5">Output type of the final composed executor.</typeparam>
  /// <param name="builder">Builder being extended.</param>
  /// <param name="middleware">Middleware delegate with downstream parameterless function access.</param>
  /// <returns>Builder with downstream input fixed to <see cref="Unit" />.</returns>
  public static PipelineBuilder<T1, Unit, T3, T5> Use<T1, T2, T3, T4, T5>(
    this PipelineBuilder<T1, T2, T4, T5> builder,
    Func<T2, Func<T3>, T4> middleware) {
    ExceptionsHelper.ThrowIfNull(middleware, nameof(middleware));
    return builder.Use(new AnonymousMiddleware<T2, Unit, T3, T4>((input, executor) => {
      return middleware(input, () => executor.Execute(default));
    }));
  }

  /// <summary>
  /// Appends middleware step expressed as function with next action.
  /// </summary>
  /// <typeparam name="T1">Input type of the final composed executor.</typeparam>
  /// <typeparam name="T2">Input type accepted by current step.</typeparam>
  /// <typeparam name="T3">Input type of downstream action.</typeparam>
  /// <typeparam name="T4">Output type produced by current step.</typeparam>
  /// <typeparam name="T5">Output type of the final composed executor.</typeparam>
  /// <param name="builder">Builder being extended.</param>
  /// <param name="middleware">Middleware delegate with downstream action access.</param>
  /// <returns>Builder with downstream output fixed to <see cref="Unit" />.</returns>
  public static PipelineBuilder<T1, T3, Unit, T5> Use<T1, T2, T3, T4, T5>(
    this PipelineBuilder<T1, T2, T4, T5> builder,
    Func<T2, Action<T3>, T4> middleware) {
    ExceptionsHelper.ThrowIfNull(middleware, nameof(middleware));
    return builder.Use(new AnonymousMiddleware<T2, T3, Unit, T4>((input, executor) => {
      return middleware(input, i => executor.Execute(i));
    }));
  }

  /// <summary>
  /// Appends middleware step expressed as function with no args.
  /// </summary>
  /// <typeparam name="T1">Input type of the final composed executor.</typeparam>
  /// <typeparam name="T2">Input type accepted by current step.</typeparam>
  /// <typeparam name="T3">Output type produced by current step.</typeparam>
  /// <typeparam name="T4">Output type of the final composed executor.</typeparam>
  /// <param name="builder">Builder being extended.</param>
  /// <param name="middleware">Middleware delegate with parameterless downstream action access.</param>
  /// <returns>Builder with downstream input/output fixed to <see cref="Unit" />.</returns>
  public static PipelineBuilder<T1, Unit, Unit, T4> Use<T1, T2, T3, T4>(
    this PipelineBuilder<T1, T2, T3, T4> builder,
    Func<T2, Action, T3> middleware) {
    ExceptionsHelper.ThrowIfNull(middleware, nameof(middleware));
    return builder.Use(new AnonymousMiddleware<T2, Unit, Unit, T3>((input, executor) => {
      return middleware(input, () => executor.Execute(default));
    }));
  }

  /// <summary>
  /// Appends middleware step to a parameterless chain as function with downstream function.
  /// </summary>
  /// <typeparam name="T1">Input type of the final composed executor.</typeparam>
  /// <typeparam name="T2">Output type produced by current step.</typeparam>
  /// <typeparam name="T3">Input type of downstream function.</typeparam>
  /// <typeparam name="T4">Output type of downstream function.</typeparam>
  /// <typeparam name="T5">Output type of the final composed executor.</typeparam>
  /// <param name="builder">Builder being extended.</param>
  /// <param name="middleware">Middleware delegate with downstream function access.</param>
  /// <returns>Builder with updated downstream type pair <typeparamref name="T3"/>/<typeparamref name="T4"/>.</returns>
  public static PipelineBuilder<T1, T3, T4, T5> Use<T1, T2, T3, T4, T5>(
    this PipelineBuilder<T1, Unit, T2, T5> builder,
    Func<Func<T3, T4>, T2> middleware) {
    ExceptionsHelper.ThrowIfNull(middleware, nameof(middleware));
    return builder.Use(new AnonymousMiddleware<Unit, T3, T4, T2>((_, executor) => middleware(executor.Execute)));
  }

  /// <summary>
  /// Appends middleware step to a parameterless chain as function with downstream parameterless function.
  /// </summary>
  /// <typeparam name="T1">Input type of the final composed executor.</typeparam>
  /// <typeparam name="T2">Output type produced by current step.</typeparam>
  /// <typeparam name="T3">Output type of downstream parameterless function.</typeparam>
  /// <typeparam name="T4">Output type of the final composed executor.</typeparam>
  /// <param name="builder">Builder being extended.</param>
  /// <param name="middleware">Middleware delegate with downstream parameterless function access.</param>
  /// <returns>Builder with downstream input fixed to <see cref="Unit" />.</returns>
  public static PipelineBuilder<T1, Unit, T3, T4> Use<T1, T2, T3, T4>(
    this PipelineBuilder<T1, Unit, T2, T4> builder,
    Func<Func<T3>, T2> middleware) {
    ExceptionsHelper.ThrowIfNull(middleware, nameof(middleware));
    return builder.Use(new AnonymousMiddleware<Unit, Unit, T3, T2>((_, executor) => middleware(() => executor.Execute(default))));
  }

  /// <summary>
  /// Appends middleware step to a parameterless chain as function with downstream action.
  /// </summary>
  /// <typeparam name="T1">Input type of the final composed executor.</typeparam>
  /// <typeparam name="T2">Output type produced by current step.</typeparam>
  /// <typeparam name="T3">Input type of downstream action.</typeparam>
  /// <typeparam name="T4">Output type of the final composed executor.</typeparam>
  /// <param name="builder">Builder being extended.</param>
  /// <param name="middleware">Middleware delegate with downstream action access.</param>
  /// <returns>Builder with downstream output fixed to <see cref="Unit" />.</returns>
  public static PipelineBuilder<T1, T3, Unit, T4> Use<T1, T2, T3, T4>(
    this PipelineBuilder<T1, Unit, T2, T4> builder,
    Func<Action<T3>, T2> middleware) {
    ExceptionsHelper.ThrowIfNull(middleware, nameof(middleware));
    return builder.Use(new AnonymousMiddleware<Unit, T3, Unit, T2>((_, executor) => middleware(i => executor.Execute(i))));
  }

  /// <summary>
  /// Appends middleware step to a parameterless chain as function with downstream parameterless action.
  /// </summary>
  /// <typeparam name="T1">Input type of the final composed executor.</typeparam>
  /// <typeparam name="T2">Output type produced by current step.</typeparam>
  /// <typeparam name="T3">Output type of the final composed executor.</typeparam>
  /// <param name="builder">Builder being extended.</param>
  /// <param name="middleware">Middleware delegate with downstream parameterless action access.</param>
  /// <returns>Builder with downstream input/output fixed to <see cref="Unit" />.</returns>
  public static PipelineBuilder<T1, Unit, Unit, T3> Use<T1, T2, T3>(
    this PipelineBuilder<T1, Unit, T2, T3> builder,
    Func<Action, T2> middleware) {
    ExceptionsHelper.ThrowIfNull(middleware, nameof(middleware));
    return builder.Use(new AnonymousMiddleware<Unit, Unit, Unit, T2>((_, executor) => middleware(() => executor.Execute(default))));
  }

  /// <summary>
  /// Appends middleware step expressed as action with next func.
  /// </summary>
  /// <typeparam name="T1">Input type of the final composed executor.</typeparam>
  /// <typeparam name="T2">Input type accepted by current step.</typeparam>
  /// <typeparam name="T3">Input type of downstream function.</typeparam>
  /// <typeparam name="T4">Output type of downstream function.</typeparam>
  /// <typeparam name="T5">Output type of the final composed executor.</typeparam>
  /// <param name="builder">Builder being extended.</param>
  /// <param name="middleware">Middleware action with downstream function access.</param>
  /// <returns>Builder with updated downstream type pair <typeparamref name="T3" />/<typeparamref name="T4" />.</returns>
  public static PipelineBuilder<T1, T3, T4, T5> Use<T1, T2, T3, T4, T5>(
    this PipelineBuilder<T1, T2, Unit, T5> builder,
    Action<T2, Func<T3, T4>> middleware) {
    ExceptionsHelper.ThrowIfNull(middleware, nameof(middleware));
    return builder.Use(new AnonymousMiddleware<T2, T3, T4, Unit>((input, executor) => {
      middleware(input, executor.Execute);
      return default;
    }));
  }

  /// <summary>
  /// Appends middleware step expressed as action with downstream parameterless function.
  /// </summary>
  /// <typeparam name="T1">Input type of the final composed executor.</typeparam>
  /// <typeparam name="T2">Input type accepted by current step.</typeparam>
  /// <typeparam name="T3">Output type of downstream parameterless function.</typeparam>
  /// <typeparam name="T4">Output type of the final composed executor.</typeparam>
  /// <param name="builder">Builder being extended.</param>
  /// <param name="middleware">Middleware action with downstream parameterless function access.</param>
  /// <returns>Builder with downstream input fixed to <see cref="Unit" />.</returns>
  public static PipelineBuilder<T1, Unit, T3, T4> Use<T1, T2, T3, T4>(
    this PipelineBuilder<T1, T2, Unit, T4> builder,
    Action<T2, Func<T3>> middleware) {
    ExceptionsHelper.ThrowIfNull(middleware, nameof(middleware));
    return builder.Use(new AnonymousMiddleware<T2, Unit, T3, Unit>((input, executor) => {
      middleware(input, () => executor.Execute(default));
      return default;
    }));
  }

  /// <summary>
  /// Appends middleware step expressed as action with next action.
  /// </summary>
  /// <typeparam name="T1">Input type of the final composed executor.</typeparam>
  /// <typeparam name="T2">Input type accepted by current step.</typeparam>
  /// <typeparam name="T3">Input type of downstream action.</typeparam>
  /// <typeparam name="T4">Output type of the final composed executor.</typeparam>
  /// <param name="builder">Builder being extended.</param>
  /// <param name="middleware">Middleware action with downstream typed action access.</param>
  /// <returns>Builder with downstream output fixed to <see cref="Unit" />.</returns>
  public static PipelineBuilder<T1, T3, Unit, T4> Use<T1, T2, T3, T4>(
    this PipelineBuilder<T1, T2, Unit, T4> builder,
    Action<T2, Action<T3>> middleware) {
    ExceptionsHelper.ThrowIfNull(middleware, nameof(middleware));
    return builder.Use(new AnonymousMiddleware<T2, T3, Unit, Unit>((input, executor) => {
      middleware(input, i => executor.Execute(i));
      return default;
    }));
  }

  /// <summary>
  /// Appends middleware step expressed as action with no args.
  /// </summary>
  /// <typeparam name="T1">Input type of the final composed executor.</typeparam>
  /// <typeparam name="T2">Input type accepted by current step.</typeparam>
  /// <typeparam name="T3">Output type of the final composed executor.</typeparam>
  /// <param name="builder">Builder being extended.</param>
  /// <param name="middleware">Middleware action with parameterless downstream action access.</param>
  /// <returns>Builder with downstream input/output fixed to <see cref="Unit" />.</returns>
  public static PipelineBuilder<T1, Unit, Unit, T3> Use<T1, T2, T3>(
    this PipelineBuilder<T1, T2, Unit, T3> builder,
    Action<T2, Action> middleware) {
    ExceptionsHelper.ThrowIfNull(middleware, nameof(middleware));
    return builder.Use(new AnonymousMiddleware<T2, Unit, Unit, Unit>((input, executor) => {
      middleware(input, () => executor.Execute(default));
      return default;
    }));
  }

  /// <summary>
  /// Appends middleware step to a parameterless chain as action with downstream function.
  /// </summary>
  /// <typeparam name="T1">Input type of the final composed executor.</typeparam>
  /// <typeparam name="T2">Input type of downstream function.</typeparam>
  /// <typeparam name="T3">Output type of downstream function.</typeparam>
  /// <typeparam name="T4">Output type of the final composed executor.</typeparam>
  /// <param name="builder">Builder being extended.</param>
  /// <param name="middleware">Middleware action with downstream function access.</param>
  /// <returns>Builder with updated downstream type pair <typeparamref name="T2"/>/<typeparamref name="T3"/>.</returns>
  public static PipelineBuilder<T1, T2, T3, T4> Use<T1, T2, T3, T4>(
    this PipelineBuilder<T1, Unit, Unit, T4> builder,
    Action<Func<T2, T3>> middleware) {
    ExceptionsHelper.ThrowIfNull(middleware, nameof(middleware));
    return builder.Use(new AnonymousMiddleware<Unit, T2, T3, Unit>((_, executor) => {
      middleware(executor.Execute);
      return default;
    }));
  }

  /// <summary>
  /// Appends middleware step to a parameterless chain as action with downstream parameterless function.
  /// </summary>
  /// <typeparam name="T1">Input type of the final composed executor.</typeparam>
  /// <typeparam name="T2">Output type of downstream parameterless function.</typeparam>
  /// <typeparam name="T3">Output type of the final composed executor.</typeparam>
  /// <param name="builder">Builder being extended.</param>
  /// <param name="middleware">Middleware action with downstream parameterless function access.</param>
  /// <returns>Builder with downstream input fixed to <see cref="Unit" />.</returns>
  public static PipelineBuilder<T1, Unit, T2, T3> Use<T1, T2, T3>(
    this PipelineBuilder<T1, Unit, Unit, T3> builder,
    Action<Func<T2>> middleware) {
    ExceptionsHelper.ThrowIfNull(middleware, nameof(middleware));
    return builder.Use(new AnonymousMiddleware<Unit, Unit, T2, Unit>((_, executor) => {
      middleware(() => executor.Execute(default));
      return default;
    }));
  }

  /// <summary>
  /// Appends middleware step to a parameterless chain as action with downstream typed action.
  /// </summary>
  /// <typeparam name="T1">Input type of the final composed executor.</typeparam>
  /// <typeparam name="T2">Input type of downstream action.</typeparam>
  /// <typeparam name="T3">Output type of the final composed executor.</typeparam>
  /// <param name="builder">Builder being extended.</param>
  /// <param name="middleware">Middleware action with downstream typed action access.</param>
  /// <returns>Builder with downstream output fixed to <see cref="Unit" />.</returns>
  public static PipelineBuilder<T1, T2, Unit, T3> Use<T1, T2, T3>(
    this PipelineBuilder<T1, Unit, Unit, T3> builder,
    Action<Action<T2>> middleware) {
    ExceptionsHelper.ThrowIfNull(middleware, nameof(middleware));
    return builder.Use(new AnonymousMiddleware<Unit, T2, Unit, Unit>((_, executor) => {
      middleware(i => executor.Execute(i));
      return default;
    }));
  }

  /// <summary>
  /// Appends middleware step to a parameterless continuation chain.
  /// </summary>
  /// <typeparam name="T1">Input type of the final composed executor.</typeparam>
  /// <typeparam name="T2">Output type of the final composed executor.</typeparam>
  /// <param name="builder">Builder being extended.</param>
  /// <param name="middleware">Middleware action with parameterless downstream action access.</param>
  /// <returns>Builder with downstream input/output fixed to <see cref="Unit" />.</returns>
  public static PipelineBuilder<T1, Unit, Unit, T2> Use<T1, T2>(
    this PipelineBuilder<T1, Unit, Unit, T2> builder,
    Action<Action> middleware) {
    ExceptionsHelper.ThrowIfNull(middleware, nameof(middleware));
    return builder.Use(new AnonymousMiddleware<Unit, Unit, Unit, Unit>((_, executor) => {
      middleware(() => executor.Execute(default));
      return default;
    }));
  }

  /// <summary>
  /// Finalizes pipeline composition with a terminal executable.
  /// </summary>
  /// <typeparam name="T1">Input type of the final composed executor.</typeparam>
  /// <typeparam name="T2">Input type expected by current downstream segment.</typeparam>
  /// <typeparam name="T3">Output type produced by current downstream segment.</typeparam>
  /// <typeparam name="T4">Output type of the final composed executor.</typeparam>
  /// <param name="builder">Builder being finalized.</param>
  /// <param name="executable">Terminal executable invoked when pipeline reaches the end.</param>
  /// <returns>Composed executor that represents the entire pipeline chain.</returns>
  /// <exception cref="ArgumentNullException"><paramref name="executable"/> is <see langword="null"/>.</exception>
  [Pure]
  public static IExecutor<T1, T4> End<T1, T2, T3, T4>(this PipelineBuilder<T1, T2, T3, T4> builder, IExecutable<T2, T3> executable) {
    ExceptionsHelper.ThrowIfNull(executable, nameof(executable));
    return builder.End(executable.GetExecutor());
  }

  /// <summary>
  /// Completes the pipeline with a synchronous delegate.
  /// </summary>
  /// <typeparam name="T1">Input type of the complete pipeline.</typeparam>
  /// <typeparam name="T2">Input type of the final delegate.</typeparam>
  /// <typeparam name="T3">Result type of the final delegate.</typeparam>
  /// <typeparam name="T4">Result type of the complete pipeline.</typeparam>
  /// <param name="builder">Builder being finalized.</param>
  /// <param name="func">Delegate that receives the input passed to the last middleware's <c>next</c>.</param>
  /// <returns>An executor for the complete pipeline.</returns>
  /// <exception cref="ArgumentNullException"><paramref name="func"/> is <see langword="null"/>.</exception>
  [Pure]
  public static IExecutor<T1, T4> End<T1, T2, T3, T4>(this PipelineBuilder<T1, T2, T3, T4> builder, Func<T2, T3> func) {
    ExceptionsHelper.ThrowIfNull(func, nameof(func));
    return builder.End(Executable.Create(func));
  }

  /// <summary>
  /// Completes the pipeline with a parameterless function.
  /// </summary>
  /// <typeparam name="T1">Input type of the complete pipeline.</typeparam>
  /// <typeparam name="T2">Result type of the final function.</typeparam>
  /// <typeparam name="T3">Result type of the complete pipeline.</typeparam>
  /// <param name="builder">Builder being finalized.</param>
  /// <param name="func">Function that supplies the result of <c>next</c>.</param>
  /// <returns>An executor for the complete pipeline.</returns>
  /// <exception cref="ArgumentNullException"><paramref name="func"/> is <see langword="null"/>.</exception>
  [Pure]
  public static IExecutor<T1, T3> End<T1, T2, T3>(this PipelineBuilder<T1, Unit, T2, T3> builder, Func<T2> func) {
    ExceptionsHelper.ThrowIfNull(func, nameof(func));
    return builder.End(Executable.Create(func));
  }

  /// <summary>
  /// Completes the pipeline with an action that consumes the downstream input.
  /// </summary>
  /// <typeparam name="T1">Input type of the complete pipeline.</typeparam>
  /// <typeparam name="T2">Input type of the final action.</typeparam>
  /// <typeparam name="T3">Result type of the complete pipeline.</typeparam>
  /// <param name="builder">Builder being finalized.</param>
  /// <param name="action">Action that receives the input passed to <c>next</c>.</param>
  /// <returns>An executor for the complete pipeline.</returns>
  /// <exception cref="ArgumentNullException"><paramref name="action"/> is <see langword="null"/>.</exception>
  [Pure]
  public static IExecutor<T1, T3> End<T1, T2, T3>(this PipelineBuilder<T1, T2, Unit, T3> builder, Action<T2> action) {
    ExceptionsHelper.ThrowIfNull(action, nameof(action));
    return builder.End(Executable.Create(action));
  }

  /// <summary>
  /// Completes the pipeline with a parameterless action.
  /// </summary>
  /// <typeparam name="T1">Input type of the complete pipeline.</typeparam>
  /// <typeparam name="T2">Result type of the complete pipeline.</typeparam>
  /// <param name="builder">Builder being finalized.</param>
  /// <param name="action">Action to invoke when the last middleware calls <c>next</c>.</param>
  /// <returns>An executor for the complete pipeline.</returns>
  /// <exception cref="ArgumentNullException"><paramref name="action"/> is <see langword="null"/>.</exception>
  [Pure]
  public static IExecutor<T1, T2> End<T1, T2>(this PipelineBuilder<T1, Unit, Unit, T2> builder, Action action) {
    ExceptionsHelper.ThrowIfNull(action, nameof(action));
    return builder.End(Executable.Create(action));
  }

}