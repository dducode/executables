using Executables.Core.Executables;
using JetBrains.Annotations;

namespace Executables.Tests.Executables;

[TestSubject(typeof(RaceSuccessExecutable<,>))]
public class RaceSuccessExecutableTest {

  [Theory]
  [InlineData(true, 2)]
  [InlineData(false, 11)]
  public async Task SimpleRace(bool firstWins, int expected) {
    using var first = new RaceGate();
    using var second = new RaceGate();

    IAsyncExecutor<int, int> executor = AsyncExecutable
      .RaceSuccess<int, int>(
        (x, _) => first.ReturnWhenReleased(x * 2),
        (x, _) => second.ReturnWhenReleased(x + 10))
      .GetExecutor();

    Task<int> result = executor.Execute(1).AsTask();
    (firstWins ? first : second).Release();

    Assert.Equal(expected, await result.WaitAsync(TimeSpan.FromSeconds(5)));
  }

  [Theory]
  [InlineData(10, 1)]
  [InlineData(50, 5)]
  public async Task ManyRace(int expected, int value) {
    using var pending = new RaceGate();

    IAsyncExecutor<int, int> executor = AsyncExecutable
      .RaceSuccess<int, int>(
        (x, _) => pending.ReturnWhenReleased(x * 2),
        (x, _) => pending.ReturnWhenReleased(x + 10),
        (x, _) => ValueTask.FromResult(x * 10),
        (x, _) => pending.ReturnWhenReleased(x + 100),
        (x, _) => pending.ReturnWhenReleased(x * 100))
      .GetExecutor();

    Assert.Equal(expected, await executor.Execute(value).AsTask().WaitAsync(TimeSpan.FromSeconds(5)));
  }

  [Fact]
  public async Task ReturnSuccessResultWhenAnyFaulted() {
    var failure = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
    using var winner = new RaceGate();
    using var pending = new RaceGate();

    IAsyncExecutor<int, int> executor = AsyncExecutable
      .RaceSuccess<int, int>(
        (_, _) => throw new InvalidOperationException(),
        (_, _) => ValueTask.FromException<int>(new InvalidOperationException()),
        (_, _) => new ValueTask<int>(failure.Task),
        (x, _) => winner.ReturnWhenReleased(x + 2),
        (x, _) => pending.ReturnWhenReleased(x * 2))
      .GetExecutor();

    Task<int> result = executor.Execute(1).AsTask();
    failure.SetException(new InvalidOperationException());
    winner.Release();

    Assert.Equal(3, await result.WaitAsync(TimeSpan.FromSeconds(5)));
  }

  [Fact]
  public async Task ThrowAggregateExceptionWhenAllFaulted() {
    IAsyncExecutor<int, int> executor = AsyncExecutable
      .RaceSuccess<int, int>(
        (_, _) => throw new InvalidOperationException(),
        (_, _) => ValueTask.FromCanceled<int>(new CancellationToken(canceled: true)))
      .GetExecutor();

    await Assert.ThrowsAsync<AggregateException>(async () => await executor.Execute(0));
  }

  [Fact]
  public async Task ThrowAggregateExceptionWhenAllFaultedAsync() {
    var failure = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
    var canceled = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);

    IAsyncExecutor<int, int> executor = AsyncExecutable
      .RaceSuccess<int, int>(
        (_, _) => new ValueTask<int>(failure.Task),
        (_, _) => new ValueTask<int>(canceled.Task))
      .GetExecutor();

    Task<int> result = executor.Execute(0).AsTask();
    failure.SetException(new InvalidOperationException());
    canceled.SetCanceled();

    var ex = await Assert.ThrowsAsync<AggregateException>(() => result.WaitAsync(TimeSpan.FromSeconds(5)));
    Assert.Contains(ex.InnerExceptions, e => e is InvalidOperationException);
    Assert.Contains(ex.InnerExceptions, e => e is OperationCanceledException);
  }

  [Fact]
  public async Task ThrowOperationCanceledExceptionWhenAllCanceled() {
    using var cts = new CancellationTokenSource();

    IAsyncExecutor<int, int> executor = AsyncExecutable
      .RaceSuccess<int, int>(
        (_, _) => throw new OperationCanceledException(),
        (_, _) => ValueTask.FromCanceled<int>(new CancellationToken(canceled: true)),
        (_, token) => {
          cts.Cancel();
          return ValueTask.FromCanceled<int>(token);
        })
      .GetExecutor();

    var ex = await Assert.ThrowsAsync<OperationCanceledException>(async () => await executor.Execute(0, cts.Token));
    Assert.Equal(cts.Token, ex.CancellationToken);
  }

  [Fact]
  public async Task ThrowOperationCanceledExceptionWhenAllCanceledAsync() {
    using var cts = new CancellationTokenSource();
    var canceledCount = 0;

    async ValueTask<int> WaitForCancellation(int x, CancellationToken token) {
      try {
        await Task.Delay(Timeout.Infinite, token);
        return x;
      }
      catch (OperationCanceledException) {
        Interlocked.Increment(ref canceledCount);
        throw;
      }
    }

    IAsyncExecutor<int, int> executor = AsyncExecutable
      .RaceSuccess<int, int>(WaitForCancellation, WaitForCancellation, WaitForCancellation)
      .GetExecutor();

    Task<int> result = executor.Execute(0, cts.Token).AsTask();
    await cts.CancelAsync();

    var ex = await Assert.ThrowsAsync<OperationCanceledException>(() => result.WaitAsync(TimeSpan.FromSeconds(5)));
    Assert.Equal(3, canceledCount);
    Assert.Equal(cts.Token, ex.CancellationToken);
  }

}
