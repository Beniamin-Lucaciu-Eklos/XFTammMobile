using System.Diagnostics.CodeAnalysis;

namespace Terranova.CrossPlatform.Core.Abstractions;

[ExcludeFromCodeCoverage]
public static class NumbersExtensions
{
    public static int CountDigits(this int number)
    {
        return CountDigitsCore(number);
    }

    public static int CountDigits(this long number)
    {
        return CountDigitsCore(number);
    }

    private static int CountDigitsCore(long number)
    {
        int count = 0;

        while (number != 0)
        {
            number /= 10;
            count++;
        }

        return count;
    }
}