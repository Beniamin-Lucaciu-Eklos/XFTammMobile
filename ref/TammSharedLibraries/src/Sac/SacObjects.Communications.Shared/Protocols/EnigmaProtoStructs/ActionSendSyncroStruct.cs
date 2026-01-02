using SharedDataStore;
using System.IO;

namespace SACObjects.Communications.Protocols
{
    public class ActionSendSyncroStruct : EnigmaStructure
    {
        byte syncroReason;

        public ActionSendSyncroStruct(EnigmaDeviceType devType) : base(EnigmaStructID.ActionSendSyncro, devType)
        {
        }


        public override void ReadFrom(Stream src)
        {
            //Leggo il syncroReason
            int temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            syncroReason = (byte)temp;
        }

        public override void WriteTo(Stream dst)
        {
            //Scrivo il syncroReason
            dst.WriteByte(syncroReason);
        }

        public override void SetValue(EnigmaObject dkObject, byte channel, object value)
        {
            if (dkObject == EnigmaObject.SyncroReason)
            {
                syncroReason = (byte)value;
            }
        }

        public override bool ExtractData(IStrategyResult sr)
        {
            return true;
        }
    }
}
