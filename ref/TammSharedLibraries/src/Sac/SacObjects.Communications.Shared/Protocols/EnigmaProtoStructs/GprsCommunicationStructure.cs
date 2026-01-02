using SharedDataStore;
using System.IO;
using Tsm.TShield.DataType;

namespace SACObjects.Communications.Protocols
{
    public class GprsCommunicationStructure : EnigmaStructure
    {
        public readonly TShieldQualifiedByteArray QGprsPrimaryClientNumber = new TShieldQualifiedByteArray(7);
        public readonly TShieldQualifiedByteArray QGprsBackupClientNumber = new TShieldQualifiedByteArray(7);
        public readonly TShieldQualifiedByteArray QGprsConnectionParams = new TShieldQualifiedByteArray(59);

        public GprsCommunicationStructure(EnigmaDeviceType devType) : base(EnigmaStructID.ConfigGPRS, devType)
        {
        }

        public override void ReadFrom(Stream src)
        {
            QGprsPrimaryClientNumber.ReadFrom(src);
            QGprsBackupClientNumber.ReadFrom(src);
            QGprsConnectionParams.ReadFrom(src);
        }

        public override void WriteTo(Stream dst)
        {
            QGprsPrimaryClientNumber.WriteTo(dst);
            QGprsBackupClientNumber.WriteTo(dst);
            QGprsConnectionParams.WriteTo(dst);
        }

        public override void SetValue(EnigmaObject dkObject, byte channel, object value)
        {
            switch (dkObject)
            {
                case EnigmaObject.PrimaryDestination:
                    QGprsPrimaryClientNumber.Value = (byte[])value;
                    break;

                case EnigmaObject.SecondaryDestination:
                    QGprsBackupClientNumber.Value = (byte[])value;
                    break;

                case EnigmaObject.APN:
                    QGprsConnectionParams.Value = (byte[])value;
                    break;

            }
        }

        public override bool ExtractData(IStrategyResult sr)
        {
            return true;
        }
    }
}