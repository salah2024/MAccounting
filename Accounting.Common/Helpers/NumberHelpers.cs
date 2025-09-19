namespace Accounting.Common.Helpers;

public static class NumberHelpers
{
    public static int GenerateRandomNumberSafely(int from,int to)
    {
        return Random.Shared.Next(from, to + 1);
    }
}