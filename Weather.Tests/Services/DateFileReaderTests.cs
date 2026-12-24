using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Weather.Core.Options;
using Weather.Service.Services;
using Weather.Tests.Helpers;

namespace Weather.Tests.Services;

public sealed class DateFileReaderTests : IDisposable
{
    private readonly TemporaryDirectory _directory = new();
    private readonly string _filePath;
    private readonly DateFileReader _reader;

    public DateFileReaderTests()
    {
        _filePath = _directory.GetPath("dates.txt");
        var options = Options.Create(new DateInputOptions { FilePath = _filePath, Formats = ["MM/dd/yyyy"] });
        _reader = new DateFileReader(new DateParser(options), options, NullLogger<DateFileReader>.Instance);
    }

    [Fact]
    public async Task ReadAsync_MixedLines_SeparatesValidAndInvalidDates()
    {
        await File.WriteAllLinesAsync(_filePath, ["02/27/2021", "02/30/2021", "06/02/2022"]);

        var input = await _reader.ReadAsync(CancellationToken.None);

        Assert.Equal([new DateOnly(2021, 2, 27), new DateOnly(2022, 6, 2)], input.ValidDates);
        Assert.Equal(["02/30/2021"], input.InvalidDates);
    }

    [Fact]
    public async Task ReadAsync_BlankLinesAndWhitespace_AreIgnored()
    {
        await File.WriteAllLinesAsync(_filePath, ["", "  02/27/2021  ", "   "]);

        var input = await _reader.ReadAsync(CancellationToken.None);

        Assert.Equal([new DateOnly(2021, 2, 27)], input.ValidDates);
        Assert.Empty(input.InvalidDates);
    }

    [Fact]
    public async Task ReadAsync_RepeatedDate_IsReturnedOnce()
    {
        await File.WriteAllLinesAsync(_filePath, ["02/27/2021", "02/27/2021"]);

        var input = await _reader.ReadAsync(CancellationToken.None);

        Assert.Equal([new DateOnly(2021, 2, 27)], input.ValidDates);
    }

    [Fact]
    public async Task ReadAsync_MissingFile_Throws()
    {
        await Assert.ThrowsAsync<FileNotFoundException>(async () =>
        {
            await _reader.ReadAsync(CancellationToken.None);
        });
    }

    public void Dispose()
    {
        _directory.Dispose();
    }
}
