using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System.IO;
using Tsm.TShield.DataType;

namespace SACObjects.Communications.Protocols
{
    public class DeviceStatusStructureDk : EnigmaStructure
    {
        public readonly TShieldQualifiedByteArray QDateTime = new TShieldQualifiedByteArray(14);
        public readonly TShieldQualifiedByteArray QReadingsStatus = new TShieldQualifiedByteArray(24);
        public readonly TShieldQualifiedByteArray QModemAndSDCardStatus = new TShieldQualifiedByteArray(11);

        public DeviceStatusStructureDk(EnigmaDeviceType devType) : base(EnigmaStructID.Status, devType) { }

        public override void ReadFrom(Stream src)
        {
            QDateTime.ReadFrom(src);
            QReadingsStatus.ReadFrom(src);
            QModemAndSDCardStatus.ReadFrom(src);
        }

        public override void WriteTo(Stream dst)
        {
            QDateTime.WriteTo(dst);
            QReadingsStatus.WriteTo(dst);
            QModemAndSDCardStatus.WriteTo(dst);
        }

        public override void SetValue(EnigmaObject dkObject, byte channel, object value)
        {
            switch (dkObject)
            {
                case EnigmaObject.DateTime:
                    QDateTime.Value = (byte[])value;
                    break;

                case EnigmaObject.ReadingsStatus:
                    QReadingsStatus.Value = (byte[])value;
                    break;

                case EnigmaObject.ModemStatus:
                    QModemAndSDCardStatus.Value = (byte[])value;
                    break;

            }
        }

        public override bool ExtractData(IStrategyResult sr)
        {
            byte[] dateTimeByteArray = QDateTime.Value;
            uint dateTimeUint = UintHelper.ByteArrToUInt(dateTimeByteArray, 0, (uint)dateTimeByteArray.Length);

            //Unix time
            sr.InternalInfo.clockValue = new ClockValue();
            //Prima l'orario era espresso in ZipTime (numero di secondi dall'1-1-2000) è stato corretto 
            //ed è stato riportato a UnixTime nella versione 0.1.18 del firmware del Drone
            sr.InternalInfo.clockValue.When = EpochLibrary.Unix.ToDateTime(dateTimeUint);
            sr.InternalInfo.clockValue.IsLegal = false;
            sr.InternalInfo.clockValue.Gmt = 0;

            //Ultima lettura effettuata sui 12 canali
            //Non le importo in sr

            //Livello GSM
            byte[] modemStatus = QModemAndSDCardStatus.Value;
            sr.MeterInfo.RadioSignal1 = DataManagers.EnigmaDataManager.ExtractGsmLevelIndbm(modemStatus[1], deviceType);

            return true;
        }
    }
}