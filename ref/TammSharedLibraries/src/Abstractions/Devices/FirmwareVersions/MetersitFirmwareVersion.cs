using System.Globalization;

namespace Terranova.Tamm.Abstractions.Devices;

public class MetersitFirmwareVersion : DeviceFirmwareVersion
{
    public MetersitFirmwareVersion(string versions)
        : base(1, versions)
    {
        _isFirstAModel = true;
    }

    public override bool Renew(string versions)
    {
        if (string.IsNullOrEmpty(versions))
            return false;

        string[] parts = versions.Split(Separator);

        if (parts.Length < 2 || parts[1].Length < 4)
        {
            return false;
        }

        //Il Formato è xABC.... -> VF a.b.c ogni carattere corrisponde ad una cifra esadecimale
        uint a, b, c;
        if (!uint.TryParse(parts[1].Substring(1, 1), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out a))
            return false;
        if (!uint.TryParse(parts[1].Substring(2, 1), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out b))
            return false;
        if (!uint.TryParse(parts[1].Substring(3, 1), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out c))
            return false;

        _innerVersions = new uint[4];
        _innerVersions[0] = parts[1][0];
        _innerVersions[1] = a;
        _innerVersions[2] = b;
        _innerVersions[3] = c;
        return true;
    }
}
