using SharedDataStore;
using System;
using System.IO;
using Tsm.Utils;

namespace SACObjects.Communications.Protocols
{
    public class FirmwareUploadStartStructDk : FirmwareUploadStatusStructDk
    {
        //Parametri per la scrittura
        //public string newFirmwareVersion; //6 bytes  ipotizzo che sia del formato 0.1.18  Commentato perchè presente nella classe base
        public DateTime activationDate; //4 bytes
        public ushort numbOfPages;
        public byte[] firmwareMAC;  //16 bytes;


        public FirmwareUploadStartStructDk(EnigmaDeviceType devType) : base(EnigmaStructID.FirmwareUploadStart, devType)
        {
            firmwareMAC = new byte[16];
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
            //Scrittura dei 6 bytes che indicano la versione firmware
            //Attenzione!! i 6 bytes della versione firmware sono così suddivisi:
            //Versione:  1 byte 
            //Sottoversione:  1 byte 
            //Build:  4 byte
            //io li avevo erroneamente suddivisi in tre unsigned short da 2 bytes; 

            //int index = 0;
            //uint[] uiVersion = VersionHelper.ExtractVersion(newFirmwareVersion);
            //for (index = 0; ((index < 3) && (index < uiVersion.Count())); index++)
            //{
            //    dst.WriteUShort((ushort)uiVersion[index], Endianess.Big); //Era WriteBEUShort
            //}

            //for (; index < 3; index++)
            //{
            //    dst.WriteUShort(0, Endianess.Big); //Era WriteBEUShort
            //}

            uint[] uiVersion = DeviceFirmwareVersion.ExtractVersion(NewFirmwareVersion);
            dst.WriteByte((byte)uiVersion[0]);
            dst.WriteByte((byte)uiVersion[1]);
            dst.WriteUInt(uiVersion[2], Endianess.Big); //Era WriteBEUInt


            //Calcolo il numero di secondi sulla base della data di attivazione
            uint dateTime = (uint)EnigmaProtocol.ConvertDateTimeToSeconds(activationDate, deviceType);
            dst.WriteUInt(dateTime, Endianess.Big); //Era WriteBEUInt

            //Scrivo il numero di pagine
            dst.WriteUShort(numbOfPages, Endianess.Big); //Era WriteBEUShort

            //Scrivo il MAC
            dst.WriteBytes(firmwareMAC, 16);
        }
    }
}
