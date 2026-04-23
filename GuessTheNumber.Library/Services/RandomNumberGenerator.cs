
using GuessTheNumber.Library.Interfaces;

namespace GuessTheNumber.Library.Services;

public sealed class RandomNumberGenerator : IRandomNumberGenerator
{
    public int Next(int minInclusive, int maxExclusive)
    {
        return Random.Shared.Next(minInclusive, maxExclusive);
    }
}
