namespace Terranova.Tamm.Abstractions.Devices;

public class DresserFirmwareVersion : DeviceFirmwareVersion
{
    public DresserFirmwareVersion(string versions)
        : base(1, versions)
    {
    }

    public override bool Renew(string versions)
    {
        // Es M07/A206
        // Considero il numero di versione solo le ultime 3 cifre del non metrologico (206)
        // Si spera che A sia invariante      
        // Il numero è considerato decimale  
        if (versions.Length != 8)
            return false;

        string[] parts = versions.Split(Separator);
        if (parts.Length != 2)
            return false;
        uint NonMetrologicalVF_Maj;
        if (!uint.TryParse(parts[1].Substring(1, 3), out NonMetrologicalVF_Maj))
            return false;
        _innerVersions = new uint[1];
        _innerVersions[0] = NonMetrologicalVF_Maj;
        return true;
    }
}
