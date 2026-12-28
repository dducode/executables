using Executables.Core.Policies;
using Executables.Policies;
using Executables.Validation;
using JetBrains.Annotations;

namespace Executables.Tests.Validation;

[TestSubject(typeof(ValidationPolicy<,>))]
public class ValidationPolicyTest {

  [Fact]
  public void ValidateRequestTest() {
    IExecutor<string, string> executor = Executable.Create((string request) => $"response: {request}").GetExecutor()
      .WithPolicy(builder => builder.ValidateInput(Validator.NotEmptyString));

    Assert.Throws<InvalidInputException>(() => executor.Execute(string.Empty));
    Assert.Equal("response: request", executor.Execute("request"));
  }

}