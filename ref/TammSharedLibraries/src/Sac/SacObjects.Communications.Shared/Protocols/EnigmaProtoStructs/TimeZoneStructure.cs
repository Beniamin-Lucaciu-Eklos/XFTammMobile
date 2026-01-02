using SharedDataStore;
using System.IO;
using Tsm.TShield.DataType;

namespace SACObjects.Communications.Protocols
{
    public class TimeZoneStructure : EnigmaStructure
    {
        readonly TShieldQualifiedByteArray QUnused = new TShieldQualifiedByteArray(2);
        readonly TShieldQualifiedByte QTimeZone = new TShieldQualifiedByte();

        public TimeZoneStructure(EnigmaDeviceType devType) : base(EnigmaStructID.TimeZone, devType) { }

        public override void ReadFrom(Stream src)
        {
            QUnused.ReadFrom(src);
            QTimeZone.ReadFrom(src);
        }

        public override void WriteTo(Stream dst)
        {
            QUnused.WriteTo(dst);
            QTimeZone.WriteTo(dst);
        }

        public override void SetValue(EnigmaObject dkObject, byte channel, object value)
        {
            switch (dkObject)
            {
                case EnigmaObject.TimeZone:
                    //Attenzione! questo in realtà è con segno ed andrebbe castato ad sbyte
                    QTimeZone.Value = (byte)value;
                    break;
            }
        }

        public override bool ExtractData(IStrategyResult sr)
        {
            //Verificare se il cast funziona
            sr.InternalInfo.clockValue.Gmt = (sbyte)QTimeZone.Value;
            return true;
        }
    }
}