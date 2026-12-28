using Executables.Core.Executables;
using JetBrains.Annotations;

namespace Executables.Tests.Executables;

[TestSubject(typeof(ForkExecutable<,,>))]
public class ForkExecutableTest {

  [Fact]
  public void SimpleFork() {
    IExecutor<int, string> executor = Executable
      .Identity<int>()
      .Fork(x => x * 2, x => x + 10)
      .Merge((a, b) => $"{a}:{b}")
      .GetExecutor();

    Assert.Equal("20:20", executor.Execute(10));
  }

  [Fact]
  public void NestedFork() {
    IExecutable<int, int> branchSum = Executable
      .Identity<int>()
      .Fork(x => x * 2, x => x + 10)
      .Merge((a, b) => a + b);

    IExecutable<int, int> branchDiff = Executable
      .Identity<int>()
      .Fork(x => x * 2, x => x + 10)
      .Merge((a, b) => a - b);

    IExecutor<int, string> executor = Executable
      .Identity<int>()
      .Fork(branchSum, branchDiff)
      .Merge((a, b) => $"{a}:{b}")
      .GetExecutor();

    Assert.Equal("40:0", executor.Execute(10));
  }

  [Fact]
  public void CompositionLaw() {
    IExecutor<int, int> first = Executable
      .Identity<int>()
      .Fork(x => x * 2, x => x + 10)
      .Merge((a, b) => a + b)
      .GetExecutor();

    IExecutor<int, int> second = Executable
      .Identity<int>()
      .Then(x => x * 2 + x + 10)
      .GetExecutor();

    const int value = 10;

    Assert.Equal(first.Execute(value), second.Execute(value));
  }

}