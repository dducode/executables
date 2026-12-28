using Executables.Pipelines;
using JetBrains.Annotations;

namespace Executables.Tests.Pipelines;

[TestSubject(typeof(PipelineBuilderExtensions))]
[TestSubject(typeof(AsyncPipelineBuilderExtensions))]
public class PipelineEndTest {

  [Fact]
  public void FunctionTransformsDownstreamInput() {
    IExecutor<string, string> executor = Pipeline
      .Use((string text, Func<int, int> next) => next(text.Length).ToString())
      .End(length => length * 2);

    Assert.Equal("8", executor.Execute("demo"));
  }

  [Fact]
  public void ParameterlessFunctionRunsOnEachCallToNext() {
    var count = 0;
    IExecutor<string, string> executor = Pipeline
      .Use((string prefix, Func<int> next) => $"{prefix}{next()}{next()}")
      .End(() => ++count);

    Assert.Equal("v12", executor.Execute("v"));
  }

  [Fact]
  public void ActionReceivesDownstreamInput() {
    var lengths = new List<int>();
    IExecutor<string, Unit> executor = Pipeline
      .Use((string text, Action<int> next) => next(text.Length))
      .End(lengths.Add);

    executor.Execute("demo");
    Assert.Equal(4, Assert.Single(lengths));
  }

  [Fact]
  public void ParameterlessActionRunsOnlyWhenNextIsCalled() {
    var calls = 0;
    IExecutor<bool, Unit> executor = Pipeline
      .Use((bool enabled, Action next) => {
        if (enabled)
          next();
      })
      .End(() => calls++);

    executor.Execute(false);
    Assert.Equal(0, calls);
    executor.Execute(true);
    Assert.Equal(1, calls);
  }

  [Fact]
  public async Task AsyncFunctionTransformsDownstreamInput() {
    using var cts = new CancellationTokenSource();
    IAsyncExecutor<string, int> executor = AsyncPipeline
      .Use((string text, AsyncFunc<int, int> next, CancellationToken token) => next(text.Length, token))
      .End((length, token) => {
        Assert.Equal(cts.Token, token);
        return ValueTask.FromResult(length * 2);
      });

    Assert.Equal(8, await executor.Execute("demo", cts.Token));
  }

  [Fact]
  public async Task AsyncFunctionReceivesTokenChosenByMiddleware() {
    using var cts = new CancellationTokenSource();
    IAsyncExecutor<string, string> executor = AsyncPipeline
      .Use(async (string prefix, AsyncFunc<int> next, CancellationToken _) => prefix + await next(cts.Token))
      .End(token => {
        Assert.Equal(cts.Token, token);
        return ValueTask.FromResult(42);
      });

    Assert.Equal("v42", await executor.Execute("v", cts.Token));
  }

  [Fact]
  public async Task AsyncActionReceivesDownstreamInputAndToken() {
    using var cts = new CancellationTokenSource();
    var received = 0;
    IAsyncExecutor<string, Unit> executor = AsyncPipeline
      .Use((string text, AsyncAction<int> next, CancellationToken token) => next(text.Length, token))
      .End(async (length, token) => {
        await Task.Yield();
        Assert.Equal(cts.Token, token);
        received = length;
      });

    await executor.Execute("demo", cts.Token);
    Assert.Equal(4, received);
  }

  [Fact]
  public async Task AsyncActionPropagatesCancellation() {
    using var cts = new CancellationTokenSource();
    IAsyncExecutor<Unit, Unit> executor = AsyncPipeline
      .Use((next, token) => next(token))
      .End(token => {
        cts.Cancel();
        return ValueTask.FromCanceled(token);
      });

    var error = await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await executor.Execute(default, cts.Token));
    Assert.Equal(cts.Token, error.CancellationToken);
  }

  [Fact]
  public void NullDelegatesAreRejectedWhenBuilding() {
    PipelineBuilder<Unit, Unit, Unit, Unit> builder = Pipeline.Use(next => next());
    Assert.Throws<ArgumentNullException>("func", () => builder.End((Func<Unit, Unit>)null));
    Assert.Throws<ArgumentNullException>("func", () => builder.End((Func<Unit>)null));
    Assert.Throws<ArgumentNullException>("action", () => builder.End((Action<Unit>)null));
    Assert.Throws<ArgumentNullException>("action", () => builder.End((Action)null));
  }

  [Fact]
  public void NullAsyncDelegatesAreRejectedWhenBuilding() {
    AsyncPipelineBuilder<Unit, Unit, Unit, Unit> builder = AsyncPipeline.Use((next, token) => next(token));
    Assert.Throws<ArgumentNullException>("func", () => builder.End((AsyncFunc<Unit, Unit>)null));
    Assert.Throws<ArgumentNullException>("func", () => builder.End((AsyncFunc<Unit>)null));
    Assert.Throws<ArgumentNullException>("action", () => builder.End((AsyncAction<Unit>)null));
    Assert.Throws<ArgumentNullException>("action", () => builder.End((AsyncAction)null));
  }

}
