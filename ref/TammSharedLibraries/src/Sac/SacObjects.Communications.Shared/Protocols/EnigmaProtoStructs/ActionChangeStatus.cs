using SharedDataStore;
using System.IO;

namespace SACObjects.Communications.Protocols
{
    public class ActionChangeStatus : EnigmaStructure
    {
        public byte newDeviceStatus;

        public ActionChangeStatus(EnigmaDeviceType devType) : base(EnigmaStructID.ActionChangeStatus, devType)
        {
        }


        public override void ReadFrom(Stream src)
        {
            ////Leggo il deviceStatus
            //int temp = src.ReadByte();
            //if (temp == -1)
            //    throw new EndOfStreamException();
            //newDeviceStatus = (byte)temp;

            //Leggo il deviceStatus.
            //Attenzione: ho visto alcuni SMS di ACK: che vengono dal Drone, in risposta ad un 
            //comando di change status inviato dal SAC, che NON contengono il campo dati!!
            //Quindi la read come era in precedenza avrebbe fallito.
            int temp = src.ReadByte();
            if (temp == -1)
                newDeviceStatus = 0xFF;
            else
                newDeviceStatus = (byte)temp;
        }

        public override void WriteTo(Stream dst)
        {
            //Scrivo il deviceStatus
            dst.WriteByte(newDeviceStatus);
        }

        public override void SetValue(EnigmaObject dkObject, byte channel, object value)
        {
            if (dkObject == EnigmaObject.NewDeviceStatus)
            {
                newDeviceStatus = (byte)value;
            }
        }

        public override bool ExtractData(IStrategyResult sr)
        {
            //Se mi arriva un Change status vuol dire che è un SMS di ACK. 
            //Vedere se questo dà noia quando sono io ad inviare il change status e chiamo la ExtractData sulla risposta
            if (sr.BusinessCard == null)
                sr.BusinessCard = new BusinessCardInfo();
            sr.BusinessCard.DEV_ANSWER = BUSINESS_CARD_ANSWER.ACK;
            return true;
        }
    }
}
