using System.Globalization;

namespace Terranova.Tamm.Abstractions.Devices;

public class AemFirmwareVersion : DeviceFirmwareVersion
{
    public AemFirmwareVersion(string versions)
        : base(1, versions)
    {
    }

    public override bool Renew(string versions)
    {
        if (string.IsNullOrEmpty(versions))
            return false;
        // Es AMM510/AMC412
        // Considero il numero di versione solo le ultime 3 cifre del non metrologico (412)
        // Si spera che AMC sia invariante, comunque essendo un nome non potrei usarlo come progressivo         
        // Il numero è considerato esadecimale (0x412=1042)
        string[] parts = versions.Split(Separator);

        if (parts.Length != 2)
            return false;

        if (parts[1].Length != 6)
            return false;
        uint NonMetrologicalVF_Maj;

        if (!uint.TryParse(parts[1].Substring(3, 3), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out NonMetrologicalVF_Maj))
            return false;

        _innerVersions = new uint[2];
        _innerVersions[0] = NonMetrologicalVF_Maj;
        _innerVersions[1] = 0;
        return true;
    }
}
