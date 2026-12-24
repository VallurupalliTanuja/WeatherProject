using Weather.Core.DTOs;

namespace Weather.Service.Interfaces;

public interface IDateInputReader
{
    Task<DateInputDto> ReadAsync(CancellationToken cancellationToken);
}
