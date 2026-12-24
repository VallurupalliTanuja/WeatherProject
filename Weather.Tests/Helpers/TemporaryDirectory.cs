namespace Weather.Tests.Helpers;

public sealed class TemporaryDirectory : IDisposable
{
    private readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory("weather-tests-");

    public string GetPath(string name)
    {
        return Path.Combine(_directory.FullName, name);
    }

    public void Dispose()
    {
        _directory.Delete(recursive: true);
    }
}
