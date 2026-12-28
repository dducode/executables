using JetBrains.Annotations;

namespace Executables.Tests;

[TestSubject(typeof(ExecutableExtensions))]
public class MapTest {

  [Theory]
  [InlineData("20", "10")]
  [InlineData("30", "15")]
  public void Map(string expected, string value) {
    IExecutor<string, string> executor = Executable
      .Create((int x) => x * 2)
      .Map((string s) => int.Parse(s), x => x.ToString())
      .GetExecutor();

    Assert.Equal(expected, executor.Execute(value));
  }

  [Theory]
  [InlineData(20, 10)]
  [InlineData(30, 15)]
  public void IdentityMap(int expected, int value) {
    IExecutor<int, int> executor = Executable
      .Create((int x) => x * 2)
      .Map((int t1) => t1, t2 => t2)
      .GetExecutor();

    Assert.Equal(expected, executor.Execute(value));
  }

}