using Core.Abstractions;

namespace Cli.Notifications;

public sealed class FileSink : INotificationSink
{
    private readonly string _logPath;

    public FileSink(string logPath)
    {
        _logPath = logPath;
        Directory.CreateDirectory(Path.GetDirectoryName(_logPath)!);
    }

    public void Notify(string message) =>
        File.AppendAllText(_logPath, $"[Sink -> File] {message}{Environment.NewLine}");
}