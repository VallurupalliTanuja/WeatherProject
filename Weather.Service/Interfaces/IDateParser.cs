namespace Weather.Service.Interfaces;

public interface IDateParser
{
    bool TryParse(string input, out DateOnly date);
}
