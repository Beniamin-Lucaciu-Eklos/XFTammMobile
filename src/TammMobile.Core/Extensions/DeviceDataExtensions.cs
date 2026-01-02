using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core;

public static class DeviceDataExtensions
{
    public static string FormatAsMinimumFourDigitsPin(this string pin)
    {
        const int minLength = 4;

        if (!pin.IsNullOrWhiteSpace())
            pin = pin.Trim().PadLeft(minLength, '0');
        else
            pin = null;

        return pin;
    }
}
