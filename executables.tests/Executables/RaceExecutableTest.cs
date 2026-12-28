using Executables.Core.Executables;
using JetBrains.Annotations;

namespace Executables.Tests.Executables;

[TestSubject(typeof(RaceExecutable<,>))]
public class RaceExecutableTest {

  [Theory]
  [InlineData(true, 2)]
  [InlineData(false, 11)]
  public async Task SimpleRace(bool firstWins, int expected) {
    using var first = new RaceGate();
    using var second = new RaceGate();

    IAsyncExecutor<int, int> executor = AsyncExecutable
      .Race<int, int>(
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
      .Race<int, int>(
        (x, _) => pending.ReturnWhenReleased(x * 2),
        (x, _) => pending.ReturnWhenReleased(x + 10),
        (x, _) => ValueTask.FromResult(x * 10),
        (x, _) => pending.ReturnWhenReleased(x + 100),
        (x, _) => pending.ReturnWhenReleased(x * 100))
      .GetExecutor();

    Assert.Equal(expected, await executor.Execute(value).AsTask().WaitAsync(TimeSpan.FromSeconds(5)));
  }

  [Fact]
  public async Task RaceWithLoserCancellation() {
    var cancellationObserved = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
    using var winner = new RaceGate();

    IAsyncExecutor<int, int> executor = AsyncExecutable
      .Race<int, int>(
        async (x, token) => {
          try {
            await Task.Delay(Timeout.Infinite, token);
          }
          catch (OperationCanceledException) {
            cancellationObserved.SetResult();
          }

          return x + 10;
        },
        (x, _) => winner.ReturnWhenReleased(x * 2))
      .GetExecutor()
      .WithPolicy(builder => builder.CancelAfterCompletion());

    Task<int> result = executor.Execute(1).AsTask();
    winner.Release();

    Assert.Equal(2, await result.WaitAsync(TimeSpan.FromSeconds(5)));
    await cancellationObserved.Task.WaitAsync(TimeSpan.FromSeconds(5));
  }

  [Fact]
  public async Task ThrowExceptionWhenAnyFaulted() {
    using var pending = new RaceGate();

    IAsyncExecutor<int, int> executor = AsyncExecutable
      .Race<int, int>(
        (x, _) => pending.ReturnWhenReleased(x + 2),
        (_, _) => throw new InvalidOperationException(),
        (x, _) => pending.ReturnWhenReleased(x * 2))
      .GetExecutor();

    await Assert.ThrowsAsync<InvalidOperationException>(
      () => executor.Execute(0).AsTask().WaitAsync(TimeSpan.FromSeconds(5)));
  }

  [Theory]
  [InlineData("meow", true)]
  [InlineData("woof", false)]
  public async Task CatEitherDogRace(string expectedSound, bool catWins) {
    using var cat = new RaceGate();
    using var dog = new RaceGate();

    IAsyncExecutor<Unit, string> executor = AsyncExecutable
      .Race<Unit, Animal>(
        (_, _) => cat.ReturnWhenReleased<Animal>(new Cat()),
        (_, _) => dog.ReturnWhenReleased<Animal>(new Dog()))
      .Then(animal => animal.MakeSound())
      .GetExecutor();

    Task<string> result = executor.Execute().AsTask();
    (catWins ? cat : dog).Release();

    Assert.Equal(expectedSound, await result.WaitAsync(TimeSpan.FromSeconds(5)));
  }

}

file abstract class Animal {

  public abstract string MakeSound();

}

file sealed class Cat : Animal {

  public override string MakeSound() {
    return "meow";
  }

}

file sealed class Dog : Animal {

  public override string MakeSound() {
    return "woof";
  }

}
