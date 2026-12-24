using Microsoft.Extensions.Options;
using Weather.Core.Options;
using Weather.Service.Services;

namespace Weather.Tests.Services;

public class DateParserTests
{
    private readonly DateParser _parser = new(Options.Create(new DateInputOptions
    {
        Formats = ["MM/dd/yyyy", "MMMM d, yyyy", "MMM-dd-yyyy"]
    }));

    [Theory]
    [InlineData("02/27/2021", 2021, 2, 27)]
    [InlineData("June 2, 2022", 2022, 6, 2)]
    [InlineData("Jul-13-2020", 2020, 7, 13)]
    [InlineData("02/29/2020", 2020, 2, 29)]
    public void TryParse_SupportedDate_ReturnsDate(string input, int year, int month, int day)
    {
        var parsed = _parser.TryParse(input, out var date);

        Assert.True(parsed);
        Assert.Equal(new DateOnly(year, month, day), date);
    }

    [Theory]
    [InlineData("April 31, 2022")]
    [InlineData("02/29/2021")]
    [InlineData("27/02/2021")]
    [InlineData("2021-02-27")]
    [InlineData("not a date")]
    [InlineData("")]
    public void TryParse_InvalidOrUnsupportedDate_ReturnsFalse(string input)
    {
        Assert.False(_parser.TryParse(input, out _));
    }
}
