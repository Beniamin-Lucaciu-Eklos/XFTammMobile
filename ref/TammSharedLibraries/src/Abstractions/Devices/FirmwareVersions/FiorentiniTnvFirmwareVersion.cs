namespace Terranova.Tamm.Abstractions.Devices;

/// <summary>
/// Version Helper per FIORENTINI_HM_ICON, sia NBIOT che GPRS
/// </summary>
//public class FiorentiniTnvFirmwareVersion : DeviceFirmwareVersion
//{
//    protected ulong[] UlInnerVersion;

//    public FiorentiniTnvFirmwareVersion(string versions)
//        : base(1, versions)
//    {
//    }

//    public override bool Renew(string versions)
//    {
//        if (string.IsNullOrEmpty(versions))
//            return false;

//        //Esempio versione 1.02/1.03 <- Decimali senza spazi intono al /
//        string[] parts = versions.Split(Separator);
//        if (parts.Length != 2)
//            return false;

//        string[] NonMetrVer = parts[_index].Split('.');
//        if (NonMetrVer.Length != 2)
//            return false;

//        if (!uint.TryParse(NonMetrVer[0], out uint NonMetrologicalVF_Maj))
//            return false;
//        if (!uint.TryParse(NonMetrVer[1], out uint NonMetrologicalVF_Min))
//            return false;

//        _innerVersions = new uint[2];
//        _innerVersions[0] = NonMetrologicalVF_Maj;
//        _innerVersions[1] = NonMetrologicalVF_Min;
//        return true;
//    }


/*
 *  [Lorenzo, 12/05/25]: Come da ticket di Simon Williams (tramite Antonio Villano): 
 *      "[..] In realtà, leggendo i relativi oggetti DLMS, le versioni sono 0101/0201 e 0102/0103 e in maniera similare vanno interpretate le release successive.
        Potete rendere la presentazione delle versioni coerente con quanto estratto dai relativi oggetti?"

    Commento quindi la sottostante renew() (che lascio perchè inizialmente così era stato voluto)
 */
//public override bool Renew(string versions)
//{
//if (string.IsNullOrEmpty(versions))
//return false;

////Esempio versione "1.0/1.0.0" <-Decimali senza spazi intono al /
//string[] parts = versions.Split(Separator);
//if (parts.Length != 2)
//return false;

//string[] parti = parts[_index].Split('.');
//if (parti.Length != 3)
//return false;

//if (!uint.TryParse(parti[0], out uint NonMetrologicalVfMaj))
//return false;
//if (!uint.TryParse(parti[1], out uint NonMetrologicalVfMin))
//return false;
//if (!uint.TryParse(parti[2], out uint NonMetrologicalVfBuild))
//return false;

//_innerVersions = new uint[3];
//_innerVersions[0] = NonMetrologicalVfMaj;
//_innerVersions[1] = NonMetrologicalVfMin;
//_innerVersions[2] = NonMetrologicalVfBuild;
//return true;
//}
//}
