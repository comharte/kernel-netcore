namespace Comharte.Kernel.Components.Threading;

public interface ITaskHandler : IDisposable
{
    string Id { get; }

    void Start();

    void Stop();
}
