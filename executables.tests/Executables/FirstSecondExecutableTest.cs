using Executables.Core.Executables;
using JetBrains.Annotations;

namespace Executables.Tests.Executables;

[TestSubject(typeof(FirstMapExecutable<,,>))]
[TestSubject(typeof(SecondMapExecutable<,,>))]
public class FirstSecondExecutableTest {

  [Fact]
  public void FirstSecond() {
    IExecutor<int, int> executor = Executable
      .Identity<int>()
      .Fork(x => x + 1, x => x + 2)
      .First(x => x * 10)
      .Second(x => x * 100)
      .Merge((a, b) => a + b)
      .GetExecutor();

    Assert.Equal(320, executor.Execute(1));
  }

}