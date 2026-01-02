using System.Globalization;

namespace Terranova.Tamm.Abstractions.Devices;

public class FiorentiniAquoNBioTFirmwareVersion : DeviceFirmwareVersion
{
    public FiorentiniAquoNBioTFirmwareVersion(string version)
        : base(1, version)
    {
    }

    /*
     * Esempio versione F0.17-00.00 / F0.17. Come da mail di Cosimo del 30-09-2024 consideriamo solo la seconda parte. (17)
    */
    public override bool Renew(string versions)
    {
        _innerVersions = null;

        if (string.IsNullOrEmpty(versions))
            return false;

        //Se è nel nuovo formato, ovvero uniforme a tutte le verisoni Firmware fiorentini, è stato salvato in decimale non in esadecimale,
        //quindi non si deve tentare una conversione
        if (versions.Contains("/"))
        {
            try
            {
                string Version = versions.Split('/')[0];
                string Number = Version.Split('.')[1];
                uint VF_Min = uint.Parse(Number);

                _innerVersions = new uint[] { VF_Min };
                return true;
            }
            catch (System.Exception)
            {
                return false;
            }
        }
        else
        {
            string[] parti = versions.Split('-')[0].Split('.');
            if (parti.Length != 2)
                return false;

            if (!uint.TryParse(parti[1], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uint NonMetrologicalVF_Min))
                return false;
            _innerVersions = new uint[] { NonMetrologicalVF_Min };
        }

        return true;
    }
}
