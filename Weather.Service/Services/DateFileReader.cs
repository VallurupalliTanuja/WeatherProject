using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Weather.Core.Constants;
using Weather.Core.DTOs;
using Weather.Core.Options;
using Weather.Service.Interfaces;

namespace Weather.Service.Services;

public sealed class DateFileReader(
    IDateParser dateParser,
    IOptions<DateInputOptions> options,
    ILogger<DateFileReader> logger) : IDateInputReader
{
    private readonly string _filePath = options.Value.FilePath;

    public async Task<DateInputDto> ReadAsync(CancellationToken cancellationToken)
    {
        var validDates = new List<DateOnly>();
        var invalidDates = new List<string>();

        foreach (var line in await File.ReadAllLinesAsync(_filePath, cancellationToken))
        {
            var input = line.Trim();

            if (input.Length == 0)
            {
                continue;
            }

            if (dateParser.TryParse(input, out var date))
            {
                validDates.Add(date);
                continue;
            }

            logger.LogWarning(LogMessages.InvalidDate, input);
            invalidDates.Add(input);
        }

        return new DateInputDto([.. validDates.Distinct()], invalidDates);
    }
}
