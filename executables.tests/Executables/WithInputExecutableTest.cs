using JetBrains.Annotations;

namespace Executables.Tests.Executables;

[TestSubject(typeof(Executable))]
public class WithInputExecutableTest {

  [Fact]
  public void SimpleAccumulate() {
    IExecutor<int, string> executor = Executable
      .Accumulate((int x) => x + x)
      .Accumulate((x, y) => x + y)
      .Accumulate((x, y, z) => x + y + z)
      .Merge((x, y, z, result) => $"{x}, {y}, {z}, {result}")
      .GetExecutor();

    Assert.Equal("1, 2, 3, 6", executor.Execute(1));
  }

  [Fact]
  public void AccumulateWithDiffTypes() {
    IExecutor<string, string> executor = Executable
      .Accumulate((string input) => int.Parse(input))
      .Accumulate((_, seconds) => TimeSpan.FromSeconds(seconds))
      .Merge((input, seconds, time) => $"{input}, {seconds}, {time}")
      .GetExecutor();

    Assert.Equal("1, 1, 00:00:01", executor.Execute("1"));
  }

}