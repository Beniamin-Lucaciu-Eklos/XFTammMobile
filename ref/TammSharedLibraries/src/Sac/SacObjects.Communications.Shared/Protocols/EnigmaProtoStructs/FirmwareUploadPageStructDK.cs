using SharedDataStore;
using System;
using System.IO;
using Tsm.Utils;

namespace SACObjects.Communications.Protocols
{
    public class FirmwareUploadPageStructDk : FirmwareUploadStatusStructDk
    {
        //Parametri per la scrittura
        public ushort pageNumber;
        public byte[] page;

        public FirmwareUploadPageStructDk(EnigmaDeviceType devType) : base(EnigmaStructID.FirmwareUploadPage, devType)
        {
            page = new byte[1024];
        }

        //Uso il metodo ExtractData della classe FirmwareUploadStatusStructDK
        //public override bool ExtractData(StrategyResult sr)
        //{
        //    //throw new NotImplementedException();
        //    return true;
        //}

        //Uso il metodo ReadFrom della classe FirmwareUploadStatusStructDK
        //public override void ReadFrom(Stream src)
        //{
        //}

        public override void SetValue(EnigmaObject dkObject, byte channel, object value)
        {
            throw new NotImplementedException();
        }

        public override void WriteTo(Stream dst)
        {
            dst.WriteUShort(pageNumber, Endianess.Big); //Era WriteBEUShort
            dst.WriteBytes(page, page.Length);
        }
    }
}
