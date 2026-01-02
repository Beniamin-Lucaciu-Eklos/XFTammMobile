using TammMobile.Common.Extensions;
using TammMobile.Contracts.Devices;
using TammMobile.Core.Devices;

namespace TammMobile.Common.Devices
{
    public class LdnSystemTitle
    {
        public virtual void SetValue(string ldn)
        {
            if (ldn != null && ldn.Length == 16)
            {
                ManufacturerID = ldn.Substring(0, 3);
                Type = ldn.Substring(4, 2);
                Version = ldn.Substring(6, 2);
                MajorVersion = Version.SubstringSafe(0, 1);
                MinorVersion = Version.SubstringSafe(1, 1);
                SerialNumber = ldn.Substring(8, 8);
            }
            else
            {
                ManufacturerID = null;
                Type = null;
                Version = null;
                MajorVersion = null;
                MinorVersion = null;
                SerialNumber = null;
            }

            //Verificare se è roba esclusiva SAMGAS  o DLMS, credo SAMGAS
            if (MinorVersion == "0")
                CommProfile = CommunicationProfile.PM1;
            else if (MinorVersion == "1")
                CommProfile = CommunicationProfile.PP4;
            else
                CommProfile = CommunicationProfile.Undefined;

            //Verificare se è roba esclusiva SAMGAS  o DLMS, credo SAMGAS
            if (MajorVersion == "1")
                Calibro = Calibro.G1To6;
            else if (MajorVersion == "2")
                Calibro = Calibro.G2To5;
            else if (MajorVersion == "4")
                Calibro = Calibro.G4;
            else if (MajorVersion == "6")
                Calibro = Calibro.G6;
            else if (MajorVersion == "10")
                Calibro = Calibro.G10;
            else if (MajorVersion == "16")
                Calibro = Calibro.G16;
            else if (MajorVersion == "25")
                Calibro = Calibro.G25;
            else
                Calibro = Calibro.Undefined;
        }

        public string ManufacturerID { get; private set; }

        public string Type { get; private set; }

        public string Version { get; private set; }

        public string MajorVersion { get; private set; }

        public string MinorVersion { get; private set; }

        public CommunicationProfile CommProfile { get; private set; }

        public Calibro Calibro { get; private set; }

        public string SerialNumber { get; private set; }
    }
}
