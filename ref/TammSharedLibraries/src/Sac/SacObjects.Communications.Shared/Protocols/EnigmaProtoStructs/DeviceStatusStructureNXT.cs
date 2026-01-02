using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System.IO;
using Tsm.TShield.DataType;

namespace SACObjects.Communications.Protocols
{
    public class DeviceStatusStructureNxt : EnigmaStructure
    {
        public readonly TShieldQualifiedByteArray QDateTime = new TShieldQualifiedByteArray(14);
        public readonly TShieldQualifiedByteArray QShift = new TShieldQualifiedByteArray(2);
        public readonly TShieldQualifiedByteArray QLastEvent = new TShieldQualifiedByteArray(2);
        public readonly TShieldQualifiedByteArray QReadingsStatus = new TShieldQualifiedByteArray(24);
        public readonly TShieldQualifiedByteArray QMissionsStatus = new TShieldQualifiedByteArray(12);
        public readonly TShieldQualifiedByteArray QOFFStatus = new TShieldQualifiedByteArray(1);
        public readonly TShieldQualifiedByteArray QModemAndSDCardStatus = new TShieldQualifiedByteArray(11);
        public readonly TShieldQualifiedByteArray QDailyLogCurrentPage = new TShieldQualifiedByteArray(2);

        public DeviceStatusStructureNxt(EnigmaDeviceType devType) : base(EnigmaStructID.Status, devType) { }

        public override void ReadFrom(Stream src)
        {
            QDateTime.ReadFrom(src);
            QShift.ReadFrom(src);
            QLastEvent.ReadFrom(src);
            QReadingsStatus.ReadFrom(src);
            QMissionsStatus.ReadFrom(src);
            QOFFStatus.ReadFrom(src);
            QModemAndSDCardStatus.ReadFrom(src);
            QDailyLogCurrentPage.ReadFrom(src);
        }

        public override void WriteTo(Stream dst)
        {
            QDateTime.WriteTo(dst);
            QShift.WriteTo(dst);
            QLastEvent.WriteTo(dst);
            QReadingsStatus.WriteTo(dst);
            QMissionsStatus.WriteTo(dst);
            QOFFStatus.WriteTo(dst);
            QModemAndSDCardStatus.WriteTo(dst);
            QDailyLogCurrentPage.WriteTo(dst);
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
                    // Da aggiungere gli altri (ma serve?)
            }
        }

        public override bool ExtractData(IStrategyResult sr)
        {
            byte[] dateTimeByteArray = QDateTime.Value;
            uint dateTimeUint = UintHelper.ByteArrToUInt(dateTimeByteArray, 0, (uint)dateTimeByteArray.Length);

            //L'ora è quella del device e la lasciamo così (senza trasformarla in remote) perchè qui non abbiamo accesso alle informazioni di DST e TMZ
            sr.InternalInfo.clockValue = new ClockValue();
            //sr.InternalInfo.clockValue.When = EpochLibrary.Unix.ToDateTime((int)(dateTimeUint + EpochLibrary.Unix.FromDateTime(new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc))));
            sr.InternalInfo.clockValue.When = EpochLibrary.ZigBee.ToDateTime(dateTimeUint);
            sr.InternalInfo.clockValue.IsLegal = false;
            sr.InternalInfo.clockValue.Gmt = 0;

            //Leggo lo stato delle missioni
            byte[] statomissioni = QMissionsStatus.Value;
            (sr.CurrentDeviceConfiguration as EnigmaDeviceConfiguration).MissionsState.x = statomissioni;

            //Ultima lettura effettuata sui 12 canali
            //Non le importo in sr

            //Livello GSM
            byte[] modemStatus = QModemAndSDCardStatus.Value;
            sr.MeterInfo.RadioSignal1 = DataManagers.EnigmaDataManager.ExtractGsmLevelIndbm(modemStatus[1], deviceType);

            return true;
        }
    }
}