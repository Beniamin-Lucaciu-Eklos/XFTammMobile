using System;
using System.Globalization;
using System.Linq;

namespace Terranova.Tamm.Abstractions.Devices;

/// <summary>
/// Firmware version class for FIORENTINI devices.
/// </summary>
public class SamgasFirmwareVersion : DeviceFirmwareVersion
{
    //Dalla stringa di partenza occorre prendere il secondo elemento dei due presenti (che è composto da due numeri di versione)
    //e che rappresenta la versione metrologica del firmware.

    public SamgasFirmwareVersion(string versions)
        : base(1, versions)
    {
    }

    public override bool Renew(string versions)
    {
        if (string.IsNullOrEmpty(versions))
            return false;

        uint NonMetrologicalVF_Maj, NonMetrologicalVF_Min;

        //Esempio versione "1.09/2.24"  <- (Legacy) Con punto decimale
        if (versions.Contains('.'))
        {
            string[] parts = versions.Split(Separator);
            if (parts.Length != 2)
                return false;
            string[] parti = parts[1].Split('.');
            if (parti.Length != 2)
                return false;
            if (!uint.TryParse(parti[0], out NonMetrologicalVF_Maj))
                return false;
            if (!uint.TryParse(parti[1], out NonMetrologicalVF_Min))
                return false;
            _innerVersions = new uint[2];
            _innerVersions[0] = NonMetrologicalVF_Maj;
            _innerVersions[1] = NonMetrologicalVF_Min;
            return true;
        }

        //Esempio versione "0109/0224" <-Decimali senza spazi intono al /
        if (versions.Length == 9)
        {
            string[] parts = versions.Split(Separator);
            if (parts.Length != 2)
                return false;

            if (!uint.TryParse(parts[_index].Substring(0, 2), out NonMetrologicalVF_Maj))
                return false;
            if (!uint.TryParse(parts[_index].Substring(2, 2), out NonMetrologicalVF_Min))
                return false;

            _innerVersions = new uint[2];
            _innerVersions[0] = NonMetrologicalVF_Maj;
            _innerVersions[1] = NonMetrologicalVF_Min;
            return true;
        }

        //Esempio versione "0109 / 0218" <-Esadecimali con spazi intono al /
        if (versions.Length == 11)
        {
            string[] parts = versions.Split(Separator);
            if (parts.Length != 2)
                return false;
            if (!uint.TryParse(parts[_index].Substring(0, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out NonMetrologicalVF_Maj))
                return false;
            if (!uint.TryParse(parts[_index].Substring(2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out NonMetrologicalVF_Min))
                return false;
            _innerVersions = new uint[2];
            _innerVersions[0] = NonMetrologicalVF_Maj;
            _innerVersions[1] = NonMetrologicalVF_Min;
            return true;
        }
        return false;
    }
}
