namespace Executables.Tests.Executables;

internal sealed class RaceGate : IDisposable {

  private readonly TaskCompletionSource _source = new(TaskCreationOptions.RunContinuationsAsynchronously);

  public async ValueTask<T> ReturnWhenReleased<T>(T value) {
    await _source.Task;
    return value;
  }

  public void Release() => _source.SetResult();

  public void Dispose() => _source.TrySetCanceled();

}
