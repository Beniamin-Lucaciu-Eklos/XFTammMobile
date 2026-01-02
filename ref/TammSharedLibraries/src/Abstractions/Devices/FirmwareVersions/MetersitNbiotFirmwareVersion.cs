using System.Globalization;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.Tamm.Abstractions.Devices;

public class MetersitNbiotFirmwareVersion : DeviceFirmwareVersion
{
    public MetersitNbiotFirmwareVersion(string versions)
        : base(1, versions)
    {
        _isFirstAModel = true;
    }

    public override bool Renew(string versions)
    {
        if (string.IsNullOrEmpty(versions))
            return false;
        // Es GL01/U308
        // Considero il numero di versione solo del non metrologico (U308)
        // La lettera identifica il Modello ed il numero è interpretato come esadecimale  
        // La versione firmware potrebbe essere stata memorizzata nel DB nella forma 474C3031/55333038, provo a convertirla in Ascii
        if (versions.Length != 9 && versions.Length != 17 && versions.Length != 7) //Aggiunta la possibilità che sia nota solo la non metrologica (--/O701)
        {
            //Codice per il recupero dei casi 
            //--/ Y1GL45O702
            //--/[GL40O702
            uint letter = versions[versions.Length - 4];
            if (letter < 'A' || letter > 'Z')
                return false;
            if (!uint.TryParse(versions.Substring(versions.Length - 3), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out uint numbers))
                return false;

            _innerVersions = new uint[3];
            _innerVersions[0] = letter;
            _innerVersions[1] = numbers;
            _innerVersions[2] = 0;
            return true;
        }
        uint NonMetrologicalVF_Maj;
        NonMetrologicalVF_Maj = 0;
        _innerVersions = null;
        string[] parts = versions.Split(Separator);
        if (parts.Length != 2)
            return false;
        if (parts[1].Length == 8)
        {
            byte[] sVersion = StringByteHelper.StringToByteArray(parts[1]);
            parts[1] = Encoding.ASCII.GetString(sVersion);
        }
        if (parts[1].Length == 4 && !uint.TryParse(parts[1].Substring(1, 3), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out NonMetrologicalVF_Maj))
        {
            return false;
        }
        _innerVersions = new uint[3];
        _innerVersions[0] = parts[1][0];
        _innerVersions[1] = NonMetrologicalVF_Maj;
        _innerVersions[2] = 0;
        return true;
    }
}
