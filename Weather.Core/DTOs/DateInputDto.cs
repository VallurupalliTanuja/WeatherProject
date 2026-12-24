namespace Weather.Core.DTOs;

public sealed record DateInputDto(IReadOnlyList<DateOnly> ValidDates, IReadOnlyList<string> InvalidDates);
