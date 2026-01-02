using SharedDataStore;
using System.IO;
using Tsm.Utils;

namespace SACObjects.Communications.Protocols
{
    public class ActionSincroClockStruct : EnigmaStructure
    {
        ushort CorrectYear;
        byte CorrectMonth;
        byte CorrectDay;
        byte CorrectHour;
        byte CorrectMinute;
        byte CorrectSecond;

        public ActionSincroClockStruct(EnigmaDeviceType devType) : base(EnigmaStructID.ActionSincroClock, devType)
        {
        }


        public override void ReadFrom(Stream src)
        {
            //Leggo l'anno
            CorrectYear = (ushort)src.ReadUShort(Endianess.Little); //Verificare la endianess

            //Leggo il mese
            CorrectMonth = (byte)src.ReadByte();

            //Leggo il giorno
            CorrectDay = (byte)src.ReadByte();

            //Leggo l'ora
            CorrectHour = (byte)src.ReadByte();

            //Leggo i minuti
            CorrectMinute = (byte)src.ReadByte();

            //Leggo i secondi
            CorrectSecond = (byte)src.ReadByte();
        }

        public override void WriteTo(Stream dst)
        {
            //Scrivo l'anno
            dst.WriteUShort(CorrectYear, Endianess.Big); //Era WriteBEUShort

            //Mese
            dst.WriteByte(CorrectMonth);

            //Giorno
            dst.WriteByte(CorrectDay);

            //Ora
            dst.WriteByte(CorrectHour);

            //Minuti
            dst.WriteByte(CorrectMinute);

            //Secondi
            dst.WriteByte(CorrectSecond);
        }

        public override void SetValue(EnigmaObject dkObject, byte channel, object value)
        {

            switch (dkObject)
            {
                case EnigmaObject.CorrectYear:
                    CorrectYear = (ushort)value;
                    break;

                case EnigmaObject.CorrectMonth:
                    CorrectMonth = (byte)value;
                    break;

                case EnigmaObject.CorrectDay:
                    CorrectDay = (byte)value;
                    break;

                case EnigmaObject.CorrectHour:
                    CorrectHour = (byte)value;
                    break;

                case EnigmaObject.CorrectMinute:
                    CorrectMinute = (byte)value;
                    break;

                case EnigmaObject.CorrectSecond:
                    CorrectSecond = (byte)value;
                    break;
            }
        }

        public override bool ExtractData(IStrategyResult sr)
        {
            return true;
        }
    }
}
