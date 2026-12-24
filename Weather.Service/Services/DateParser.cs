using System.Globalization;
using Microsoft.Extensions.Options;
using Weather.Core.Options;
using Weather.Service.Interfaces;

namespace Weather.Service.Services;

public sealed class DateParser(IOptions<DateInputOptions> options) : IDateParser
{
    private readonly string[] _formats = options.Value.Formats;

    public bool TryParse(string input, out DateOnly date)
    {
        return DateOnly.TryParseExact(input, _formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
    }
}
