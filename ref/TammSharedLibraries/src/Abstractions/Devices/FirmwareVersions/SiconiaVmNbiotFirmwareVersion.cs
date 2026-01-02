using System.Globalization;
using System.Linq;

namespace Terranova.Tamm.Abstractions.Devices;

public class SiconiaVmNbiotFirmwareVersion : DeviceFirmwareVersion
{
    public SiconiaVmNbiotFirmwareVersion(string versions)
        : base(1, versions)
    {
    }

    public override bool Renew(string versions)
    {
        if (string.IsNullOrEmpty(versions))
            return false;

        // Divido metrologico e non metrologico
        int separatorIndex = versions.IndexOf(Separator);
        if (separatorIndex == -1 || separatorIndex == versions.Length - 1)
            return false;

        // Parte non metrologica
        string vNonMet = versions.Substring(separatorIndex + 1);

        //Non mi fido che sia sempre così (anche se ce lo hanno assicurato) preferisco non terminare se la N non c'è
        // Controlla se il terzo carattere è 'N'
        // ad es. 5.N.41.33
        //if (vNonMet.Length < 6 || vNonMet[2] != 'N')
        //    return false;

        // Split della parte non metrologica usando il punto
        string[] numbers = vNonMet.Split('.');
        if (numbers.Length != 4)
            return false;

        if (!uint.TryParse(numbers[0], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uint number0) ||
            !uint.TryParse(numbers[2], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uint number2) ||
            !uint.TryParse(numbers[3], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uint number3))
        {
            return false;
        }

        _innerVersions = new uint[4];
        _innerVersions[0] = number0;
        _innerVersions[1] = (uint)numbers[1].First();// (uint)vNonMet[2];
        _innerVersions[2] = number2;
        _innerVersions[3] = number3;

        return true;
    }
}
