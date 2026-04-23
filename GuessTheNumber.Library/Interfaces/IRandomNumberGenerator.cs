
namespace GuessTheNumber.Library.Interfaces;

public interface IRandomNumberGenerator
{
    int Next(int minInclusive, int maxExclusive);
}
