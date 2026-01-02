using SharedDataStore;
using System.IO;
using Tsm.TShield;
using Tsm.Utils;

namespace SACObjects.Communications.Protocols
{
    public class SupportDatesStruct : EnigmaStructure
    {
        byte qualifier;
        uint dateTime1;
        uint dateTime2;
        uint dateTime3;
        uint dateTime4;

        public SupportDatesStruct(EnigmaDeviceType devType) : base(EnigmaStructID.SupportDatesStruct, devType)
        {
        }


        public override void ReadFrom(Stream src)
        {
            //Leggo il qualifier
            int temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            qualifier = (byte)temp;

            //Leggo il primo date time di supporto
            dateTime1 = src.ReadUInt(Endianess.Big); //Era ReadBEUInt

            //Leggo il secondo date time di supporto
            dateTime2 = src.ReadUInt(Endianess.Big); //Era ReadBEUInt

            //Leggo il terzo date time di supporto
            dateTime3 = src.ReadUInt(Endianess.Big); //Era ReadBEUInt

            //Leggo il quarto date time di supporto
            dateTime4 = src.ReadUInt(Endianess.Big); //Era ReadBEUInt
        }

        public override void WriteTo(Stream dst)
        {
            //Scrivo il qualifier
            //dst.WriteByte((byte)FieldQualifier.Update);
            dst.WriteByte(qualifier);

            //Scrivo il primo date time di supporto
            dst.WriteUInt(dateTime1, Endianess.Big); //Era WriteBEUInt

            //Scrivo il secondo date time di supporto
            dst.WriteUInt(dateTime2, Endianess.Big); //Era WriteBEUInt

            //Scrivo il terzo date time di supporto
            dst.WriteUInt(dateTime3, Endianess.Big); //Era WriteBEUInt

            //Scrivo il quarto date time di supporto
            dst.WriteUInt(dateTime4, Endianess.Big); //Era WriteBEUInt
        }

        public override void SetValue(EnigmaObject dkObject, byte channel, object value)
        {
            qualifier = (byte)TShieldFieldQualifier.Update;
            switch (dkObject)
            {
                case EnigmaObject.SupportDateTime1:
                    dateTime1 = (uint)value;
                    break;

                case EnigmaObject.SupportDateTime2:
                    dateTime2 = (uint)value;
                    break;

                case EnigmaObject.SupportDateTime3:
                    dateTime3 = (uint)value;
                    break;

                case EnigmaObject.SupportDateTime4:
                    dateTime4 = (uint)value;
                    break;
            }
        }

        public override bool ExtractData(IStrategyResult sr)
        {
            return true;
        }
    }
}
