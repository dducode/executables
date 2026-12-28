using JetBrains.Annotations;

namespace Executables.Tests.Extensions;

[TestSubject(typeof(Result<>))]
public class ResultTest {

  [Fact]
  public void ResultEquality() {
    const string errorMessage = "Some error was occurred";

    Assert.Equal(Result<int>.FromResult(1), Result<int>.FromResult(1));
    Assert.NotEqual(Result<int>.FromResult(1), Result<int>.FromResult(2));
    Assert.NotEqual(
      Result<int>.FromException(new InvalidOperationException(errorMessage)),
      Result<int>.FromResult(2)
    );
    Assert.NotEqual(
      Result<int>.FromException(new InvalidOperationException(errorMessage)),
      Result<int>.FromException(new InvalidOperationException(errorMessage))
    );
  }

  [Fact]
  public void FromResult() {
    var result = Result<int>.FromResult(10);
    Assert.False(result.IsFailure);
    Assert.True(result.IsSuccess);
    Assert.True(result.TryGetValue(out _));

    Assert.Null(result.Exception);
    result.ThrowIfFailure();
    Assert.Equal(10, result.Value);
  }

  [Fact]
  public void FromException() {
    Result<Unit> result = Result<Unit>.FromException(new TestException());
    Assert.True(result.IsFailure);
    Assert.False(result.IsSuccess);
    Assert.False(result.TryGetValue(out _));

    Assert.NotNull(result.Exception);
    Assert.Throws<TestException>(() => result.ThrowIfFailure());
    var invalidOperationException = Assert.Throws<InvalidOperationException>(() => result.Value);
    Assert.Equal(invalidOperationException.InnerException, result.Exception);
  }

  [Fact]
  public void DefaultResultIsSuccess() {
    var result = (Result<object>)default;

    Assert.False(result.IsFailure);
    Assert.True(result.IsSuccess);
    Assert.Null(result.Value);
    Assert.Null(result.Exception);
    Assert.True(result.TryGetValue(out _));
  }

}

file class TestException : Exception;