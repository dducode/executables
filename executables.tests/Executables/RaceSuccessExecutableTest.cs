using Executables.Core.Executables;
using JetBrains.Annotations;

namespace Executables.Tests.Executables;

[TestSubject(typeof(RaceSuccessExecutable<,>))]
public class RaceSuccessExecutableTest {

  [Theory]
  [InlineData(10, 100, 2, 1)]
  [InlineData(100, 10, 11, 1)]
  public async Task SimpleRace(int firstDelay, int secondDelay, int expected, int value) {
    IAsyncExecutor<int, int> executor = AsyncExecutable
      .RaceSuccess<int, int>(
        async (x, token) => {
          await Task.Delay(firstDelay, token);
          return x * 2;
        },
        async (x, token) => {
          await Task.Delay(secondDelay, token);
          return x + 10;
        })
      .GetExecutor();

    Assert.Equal(expected, await executor.Execute(value));
  }

  [Theory]
  [InlineData(10, 1)]
  [InlineData(50, 5)]
  public async Task ManyRace(int expected, int value) {
    IAsyncExecutor<int, int> executor = AsyncExecutable
      .RaceSuccess<int, int>(
        async (x, token) => {
          await Task.Delay(10, token);
          return x * 2;
        },
        async (x, token) => {
          await Task.Delay(50, token);
          return x + 10;
        },
        (x, _) => ValueTask.FromResult(x * 10),
        async (x, token) => {
          await Task.Delay(250, token);
          return x + 100;
        },
        async (x, token) => {
          await Task.Delay(100, token);
          return x * 100;
        })
      .GetExecutor();

    Assert.Equal(expected, await executor.Execute(value));
  }

  [Fact]
  public async Task ReturnSuccessResultWhenAnyFaulted() {
    IAsyncExecutor<int, int> executor = AsyncExecutable
      .RaceSuccess<int, int>(
        (_, _) => throw new InvalidOperationException(),
        async (_, _) => throw new InvalidOperationException(),
        async (_, token) => {
          await Task.Delay(10, token);
          throw new InvalidOperationException();
        },
        async (x, token) => {
          await Task.Delay(50, token);
          return x + 2;
        },
        async (x, token) => {
          await Task.Delay(100, token);
          return x * 2;
        })
      .GetExecutor();

    Assert.Equal(3, await executor.Execute(1));
  }

  [Fact]
  public async Task ThrowAggregateExceptionWhenAllFaulted() {
    IAsyncExecutor<int, int> executor = AsyncExecutable
      .RaceSuccess<int, int>(
        ValueTask<int> (_, _) => throw new InvalidOperationException(),
        async ValueTask<int> (_, _) => throw new OperationCanceledException()
      )
      .GetExecutor();

    await Assert.ThrowsAsync<AggregateException>(async () => await executor.Execute(0));
  }

  [Fact]
  public async Task ThrowAggregateExceptionWhenAllFaultedAsync() {
    IAsyncExecutor<int, int> executor = AsyncExecutable
      .RaceSuccess<int, int>(
        async ValueTask<int> (_, token) => {
          await Task.Delay(10, token);
          throw new InvalidOperationException();
        },
        async ValueTask<int> (_, token) => {
          await Task.Delay(50, token);
          throw new OperationCanceledException();
        })
      .GetExecutor();

    await Assert.ThrowsAsync<AggregateException>(async () => await executor.Execute(0));
  }

  [Fact]
  public async Task ThrowOperationCanceledExceptionWhenAllCanceled() {
    var cts = new CancellationTokenSource();

    IAsyncExecutor<int, int> executor = AsyncExecutable
      .RaceSuccess<int, int>(
        ValueTask<int> (_, _) => throw new OperationCanceledException(),
        async ValueTask<int> (_, _) => throw new OperationCanceledException(),
        ValueTask<int> (_, token) => {
          cts.Cancel();
          return ValueTask.FromCanceled<int>(token);
        })
      .GetExecutor();

    var ex = await Assert.ThrowsAsync<OperationCanceledException>(async () => await executor.Execute(0, cts.Token));
    Assert.Equal(cts.Token, ex.CancellationToken);
  }

  [Fact]
  public async Task ThrowOperationCanceledExceptionWhenAllCanceledAsync() {
    var cts = new CancellationTokenSource();
    var canceledCount = 0;

    IAsyncExecutor<int, int> executor = AsyncExecutable
      .RaceSuccess<int, int>(
        async (x, token) => {
          try {
            await Task.Delay(50, token);
            return x * 2;
          }
          catch (OperationCanceledException) {
            Interlocked.Increment(ref canceledCount);
            throw;
          }
        },
        async (_, token) => {
          await cts.CancelAsync();
          try {
            await Task.Delay(10, token);
            return 0;
          }
          catch (OperationCanceledException) {
            Interlocked.Increment(ref canceledCount);
            throw;
          }
        },
        async (x, token) => {
          try {
            await Task.Delay(100, token);
            return x * 2;
          }
          catch (OperationCanceledException) {
            Interlocked.Increment(ref canceledCount);
            throw;
          }
        })
      .GetExecutor();

    var ex = await Assert.ThrowsAsync<OperationCanceledException>(async () => await executor.Execute(0, cts.Token));
    Assert.Equal(3, canceledCount);
    Assert.Equal(cts.Token, ex.CancellationToken);
  }

}