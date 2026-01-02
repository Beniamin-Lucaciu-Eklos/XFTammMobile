using SharedDataStore;
using System.IO;
using Tsm.TShield;

namespace SACObjects.Communications.Protocols
{
    public class LogicalToPhisicalChannelAssociationStruct : EnigmaStructure
    {
        byte qualifier;
        byte chanAssociatedToPhisical0;
        byte chanAssociatedToPhisical1;
        byte chanAssociatedToPhisical2;
        byte chanAssociatedToPhisical3;

        public LogicalToPhisicalChannelAssociationStruct(EnigmaDeviceType devType) : base(EnigmaStructID.PhisicalLogicalChannels, devType)
        {
        }


        public override void ReadFrom(Stream src)
        {
            //Leggo il qualifier
            int temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            qualifier = (byte)temp;

            //Leggo il canale logico associato al canale fisico 0
            temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            chanAssociatedToPhisical0 = (byte)temp;

            //Leggo il canale logico associato al canale fisico 1
            temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            chanAssociatedToPhisical1 = (byte)temp;

            //Leggo il canale logico associato al canale fisico 2
            temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            chanAssociatedToPhisical2 = (byte)temp;

            //Leggo il canale logico associato al canale fisico 3
            temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            chanAssociatedToPhisical3 = (byte)temp;
        }

        public override void WriteTo(Stream dst)
        {
            //Scrivo il qualifier
            //dst.WriteByte((byte)FieldQualifier.Update);
            dst.WriteByte(qualifier);

            //Scrivo il canale logico associato al canale fisico 0
            dst.WriteByte(chanAssociatedToPhisical0);

            //Scrivo il canale logico associato al canale fisico 1
            dst.WriteByte(chanAssociatedToPhisical1);

            //Scrivo il canale logico associato al canale fisico 2
            dst.WriteByte(chanAssociatedToPhisical2);

            //Scrivo il canale logico associato al canale fisico 3
            dst.WriteByte(chanAssociatedToPhisical3);
        }

        public override void SetValue(EnigmaObject dkObject, byte channel, object value)
        {
            qualifier = (byte)TShieldFieldQualifier.Update;
            switch (dkObject)
            {
                case EnigmaObject.ChanAssociatedToPhisical0:
                    chanAssociatedToPhisical0 = (byte)value;
                    break;

                case EnigmaObject.ChanAssociatedToPhisical1:
                    chanAssociatedToPhisical1 = (byte)value;
                    break;

                case EnigmaObject.ChanAssociatedToPhisical2:
                    chanAssociatedToPhisical2 = (byte)value;
                    break;

                case EnigmaObject.ChanAssociatedToPhisical3:
                    chanAssociatedToPhisical3 = (byte)value;
                    break;

            }
        }

        public override bool ExtractData(IStrategyResult sr)
        {
            return true;
        }
    }
}
