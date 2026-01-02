using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.Tamm.Abstractions.Devices;

public class MeteritaliaFirmwareVersion : DeviceFirmwareVersion
{
    public MeteritaliaFirmwareVersion(string versions)
        : base(1, versions)
    {
    }

    public override bool Renew(string versions)
    {
        if (string.IsNullOrEmpty(versions))
            return false;
        // Es 343931313030/324130453130     (Prima versione, rimasta attuale per il 169 MHz)
        // Es 491100/2A0E10                 (Seconda versione, usata nel PP)
        // Es 4.9.11.00/2.A.0E.10           (Ultima versione, come da mail di KUMAR Ashesh di giovedì 30/07/2020 15:48)
        // Considero il numero di versione solo il non metrologico (2.A.0E.10 inteso come cifre esadecimali)
        // Il numero è considerato decimale
        string[] parts = versions.Split(Separator);
        if (parts.Length != 2)
            return false;

        string versione = parts[1];
        if (versione.Length == 12)
            versione = StringByteHelper.ConvertHexToAscii(versione);
        if (versione.Length == 6)
            versione = $"{versione.Substring(0, 1)}.{versione.Substring(1, 1)}.{versione.Substring(2, 2)}.{versione.Substring(4, 2)}";

        uint[] v = ExtractHexVersion(versione);
        if (v?.Length == 4)
        {
            _innerVersions = v;
            return true;
        }
        return false;
    }
}