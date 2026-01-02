using SharedDataStore;
using System.IO;
using Tsm.TShield.DataType;

namespace SACObjects.Communications.Protocols
{
    public class DataAndSmsPhoneNumbersStructure : EnigmaStructure
    {
        public readonly TShieldQualifiedByteArray QPrimaryDataClientNumber = new TShieldQualifiedByteArray(14);
        public readonly TShieldQualifiedByteArray QBackupDataClientNumber = new TShieldQualifiedByteArray(14);
        public readonly TShieldQualifiedByteArray QSmaMainClientNumber = new TShieldQualifiedByteArray(14);
        public readonly TShieldQualifiedByteArray QSmsPostcardsClientNumber = new TShieldQualifiedByteArray(14);
        public readonly TShieldQualifiedByteArray QSmsAlarmsClientNumber = new TShieldQualifiedByteArray(14);

        public DataAndSmsPhoneNumbersStructure(EnigmaDeviceType devType) : base(EnigmaStructID.ConfigTelNumDataSms, devType)
        {
        }

        public override void ReadFrom(Stream src)
        {
            QPrimaryDataClientNumber.ReadFrom(src);
            QBackupDataClientNumber.ReadFrom(src);
            QSmaMainClientNumber.ReadFrom(src);
            QSmsPostcardsClientNumber.ReadFrom(src);
            QSmsAlarmsClientNumber.ReadFrom(src);
        }

        public override void WriteTo(Stream dst)
        {
            QPrimaryDataClientNumber.WriteTo(dst);
            QBackupDataClientNumber.WriteTo(dst);
            QSmaMainClientNumber.WriteTo(dst);
            QSmsPostcardsClientNumber.WriteTo(dst);
            QSmsAlarmsClientNumber.WriteTo(dst);
        }

        public override void SetValue(EnigmaObject dkObject, byte channel, object value)
        {
            switch (dkObject)
            {
                case EnigmaObject.PrimaryDataClientNumber:
                    QPrimaryDataClientNumber.Value = (byte[])value;
                    break;

                case EnigmaObject.BackupDataClientNumber:
                    QBackupDataClientNumber.Value = (byte[])value;
                    break;

                case EnigmaObject.SMSMainClientNumber:
                    QSmaMainClientNumber.Value = (byte[])value;
                    break;

                case EnigmaObject.SMSPostcardsClientNumber:
                    QSmsPostcardsClientNumber.Value = (byte[])value;
                    break;

                case EnigmaObject.SMSAlarmsClientNumber:
                    QSmsAlarmsClientNumber.Value = (byte[])value;
                    break;
            }
        }

        public override bool ExtractData(IStrategyResult sr)
        {
            return true;
        }
    }
}