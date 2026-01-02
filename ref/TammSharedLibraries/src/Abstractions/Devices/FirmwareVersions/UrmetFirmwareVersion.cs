using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.Tamm.Abstractions.Devices;

public class UrmetFirmwareVersion : DeviceFirmwareVersion
{
    public UrmetFirmwareVersion(string versions)
        : base(0, versions)
    {
        /*Edit: Se la versione firmaware non è nota non la leggiamo dal LDN ma la richiediamo
        Non chiederemo mai la VF se la leggiamo dal LDN*/
        //Una prima versione di memorizzazione delle VF prevedeva l'uso esclusivo dei valori esadecimali
        //Esempio versione "322E352E36" <-ASCII Esadecimali di 2.5.6
        if (!versions.Contains('.'))
        {
            versions = StringByteHelper.DecodeOctetStringAsAsciiString(versions, false);
            Renew(versions);
        }
    }

    public override bool Renew(string versions)
    {
        //27/06/2024 Abbiamo visto su SEI alcune versioni URMET che finiscono con il carattere 'S'  (tipo: '3.6.4S')
        if (versions.Count(t => t == '.') == 2)
            versions = StripChars(versions);
        return base.Renew(versions);
    }
    private static string StripChars(string txt)
    {
        return new string(txt.Where(t => t == '.' || (t >= '0' && t <= '9')).ToArray());
    }
    //public Version_Helper_Urmet(String version, string idtlt) : base(0, version)
    //{
    //    //Se la vesione non è ancora nota è possibile scoprire qualcosa dal LDN
    //    if (string.IsNullOrEmpty(version))
    //    {
    //        if (string.IsNullOrEmpty(idtlt))
    //            return;
    //        //Versioni HW note: (2) Originale
    //        //                  (3) Universal segnalata con mail di Scarano Nazario mercoledì 01/06/2016 17:53
    //        //                  (6) Compact   segnalata con Mail di Scarano Nazario mercoledì 19/12/2018 12:30 
    //        int HW_vers;
    //        int.TryParse(idtlt.Substring(6, 2), out HW_vers);
    //        version = string.Format("{0}.0.0", HW_vers);
    //        Renew(version);
    //    }
    //    //Una prima versione di memorizzazione delle VF prevedeva l'uso esclusivo dei valori esadecimali
    //    //Esempio versione "322E352E36" <-ASCII Esadecimali di 2.5.6
    //    else if (!version.Contains('.'))
    //    {
    //        version = StringByteHelper.DecodeOctetStringAsAsciiString(version, false);
    //        Renew(version);
    //    }
    //}
}
