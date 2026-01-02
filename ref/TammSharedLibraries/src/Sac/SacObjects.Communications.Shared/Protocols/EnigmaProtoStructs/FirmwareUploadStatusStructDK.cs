using SharedDataStore;
using System;
using System.IO;
using Tsm.Utils;

namespace SACObjects.Communications.Protocols
{
    public class FirmwareUploadStatusStructDk : EnigmaStructure
    {
        //Parametri per la lettura. Li metto pubblici così li posso usare nelle classi derivate
        public string SerialNumber;
        public string DeviceFamilyCode;
        public string CurrentFirmwareVersion;
        public uint CurrentFirmwareDateTime;
        public byte FirmwareUploadStatus;
        public string NewFirmwareVersion;
        public uint NewFirmwareDateTime;
        public ushort TotalPages;
        public ushort FirstMissingPage;

        private uint[] CurrentFirmwareVersionUi = new uint[3];
        private uint[] NewFirmwareVersionUi = new uint[3];
        public DateTime? ActivationDateTime;
        //private DateTime? ActivationDateTimeTmp;


        public FirmwareUploadStatusStructDk(EnigmaDeviceType devType) : base(EnigmaStructID.FirmwareUploadStatus, devType)
        {
        }

        //Questo costruttore mi serve per le classi derivate da questa.
        //Ci sono alcune classi dello scaricamento del firmware che derivano da questa per poter riutilizzare
        //i metodi di rlettura ed estrazione della risposta.
        public FirmwareUploadStatusStructDk(EnigmaStructID structID, EnigmaDeviceType devType) : base(structID, devType)
        {
        }

        public override bool ExtractData(IStrategyResult sr)
        {
            ((EnigmaExtraInfo)sr.InternalInfo).CurrentFirmwareVersion = CurrentFirmwareVersion;
            ((EnigmaExtraInfo)sr.InternalInfo).NewFirmwareVersion = NewFirmwareVersion;
            ((EnigmaExtraInfo)sr.InternalInfo).FirmwareUploadStatus = (FirmwareUploadStatus)FirmwareUploadStatus;
            ((EnigmaExtraInfo)sr.InternalInfo).FirstMissingPage = FirstMissingPage;
            ((EnigmaExtraInfo)sr.InternalInfo).ActivationDateTime = ActivationDateTime;
            return true;
        }

        public override void ReadFrom(Stream src)
        {
            //Lettura serial number
            SerialNumber = src.ReadString(8);

            //Lettura device family code
            DeviceFamilyCode = src.ReadString(3);

            //Lettura versione firmware corrente
            CurrentFirmwareVersion = string.Empty;

            //Scrittura dei 6 bytes che indicano la versione firmware
            //Attenzione!! i 6 bytes della versione firmware sono così suddivisi:
            //Versione:  1 byte 
            //Sottoversione:  1 byte 
            //Build:  4 byte
            //io li avevo erroneamente suddivisi in tre unsigned short da 2 bytes; 

            int temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            CurrentFirmwareVersionUi[0] = (byte)temp;

            temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            CurrentFirmwareVersionUi[1] = (byte)temp;


            CurrentFirmwareVersionUi[2] = src.ReadUInt(Endianess.Big); //Era ReadBEUInt

            for (int i = 0; i < 3; i++)
            {
                CurrentFirmwareVersion = CurrentFirmwareVersion + CurrentFirmwareVersionUi[i].ToString();
                if (i < 2)
                    CurrentFirmwareVersion = CurrentFirmwareVersion + ".";
            }

            //Lettura dell'istante di applicazione del firmware corrente
            CurrentFirmwareDateTime = src.ReadUInt(Endianess.Big); //Era ReadBEUInt

            //Lettura dello stato dell'aggiornamento firmware
            temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            FirmwareUploadStatus = (byte)temp;


            //Lettura versione nuovo firmware
            NewFirmwareVersion = string.Empty;

            temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            NewFirmwareVersionUi[0] = (byte)temp;

            temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            NewFirmwareVersionUi[1] = (byte)temp;


            NewFirmwareVersionUi[2] = src.ReadUInt(Endianess.Big); //Era ReadBEUInt

            for (int i = 0; i < 3; i++)
            {
                NewFirmwareVersion = NewFirmwareVersion + NewFirmwareVersionUi[i].ToString();
                if (i < 2)
                    NewFirmwareVersion = NewFirmwareVersion + ".";
            }

            //Lettura dell'istante di applicazione del nuovo firmware
            NewFirmwareDateTime = src.ReadUInt(Endianess.Big); //Era ReadBEUInt
                                                               //activationDateTimeTmp = EnigmaHelper.convertSecondsToDateTime(newFirmwareDateTime, deviceType);
                                                               //if (!activationDateTimeTmp.HasValue)
                                                               //{
                                                               //    throw new Exception("Invalid firmware application date time");
                                                               //}
                                                               //activationDateTime = activationDateTimeTmp.Value;

            ActivationDateTime = EnigmaProtocol.ConvertSecondsToDateTime(NewFirmwareDateTime, deviceType);

            //Lettura del numero totale di pagine che compongono il nuovo firmware
            TotalPages = src.ReadUShort(Endianess.Big); //Era ReadBEUShort

            //Lettura della prima pagina mancante
            FirstMissingPage = src.ReadUShort(Endianess.Big); //Era ReadBEUShort
        }

        public override void SetValue(EnigmaObject dkObject, byte channel, object value)
        {
            throw new NotImplementedException();
        }

        public override void WriteTo(Stream dst)
        {
        }
    }
}
