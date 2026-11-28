namespace WorldMusicSurvey.Seed;

/// <summary>Writes each message to the console and to a log file, prefixed with a UTC timestamp.</summary>
public sealed class FileLog : IAsyncDisposable
{
    private readonly StreamWriter _writer;
    private readonly TimeProvider _clock;

    public string Path { get; }

    public FileLog(string directory, TimeProvider clock)
    {
        _clock = clock;
        Directory.CreateDirectory(directory);
        Path = System.IO.Path.GetFullPath(
            System.IO.Path.Combine(directory, $"seed-{clock.GetUtcNow():yyyyMMdd'T'HHmmss'Z'}.log"));
        _writer = new StreamWriter(Path, append: true) { AutoFlush = true };
    }

    public void Write(string message)
    {
        var line = $"{_clock.GetUtcNow():O} {message}";
        Console.WriteLine(line);
        _writer.WriteLine(line);
    }

    public ValueTask DisposeAsync() => _writer.DisposeAsync();
}
