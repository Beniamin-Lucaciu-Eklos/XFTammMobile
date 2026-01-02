using SharedDataStore;
using System.Collections.Generic;
using System.IO;
using Tsm.Utils;

namespace SACObjects.Communications.Protocols
{
    public class StatLogsSummaryStructNxt : EnigmaStructure
    {

        //Parametri per la scrittura
        byte LogChannel;
        public byte RequestMode;
        public uint requestStartDate;
        public uint requestEndDate;
        public byte ProgressiveNumber;


        //Parametri per la lettura
        string SerialNumber;

        private const int NXT_STAT_SECTORS_NUMBER = 256;
        byte[] recordsPerSector = new byte[NXT_STAT_SECTORS_NUMBER];

        public StatLogsSummaryStructNxt(EnigmaStructID dkStruct, EnigmaDeviceType devType) : base(dkStruct, devType)
        {
            // Channel da 1 a 12
            LogChannel = (byte)((byte)dkStruct - (byte)EnigmaStructID.LogStatChannel1Summary + 1);
            RequestMode = 0;  // Richiesta solo per data
            ProgressiveNumber = 0;
        }

        public override void ReadFrom(Stream src)
        {
            //Leggo il serial number 
            SerialNumber = src.ReadString(8);

            //Leggo il RequestMode
            int temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            RequestMode = (byte)temp;

            //Leggo il date time di attivazione della missione
            requestStartDate = src.ReadUInt(Endianess.Big); //Era ReadBEUInt

            //Leggo il date time di fine missione
            requestEndDate = src.ReadUInt(Endianess.Big); //Era ReadBEUInt

            //Leggo il ProgressiveNumber
            temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            ProgressiveNumber = (byte)temp;

            //Leggo il numero di record per ogni settore
            recordsPerSector = src.ReadBytes(NXT_STAT_SECTORS_NUMBER);
        }

        public override void WriteTo(Stream dst)
        {
            dst.WriteByte(RequestMode);
            dst.WriteUInt(requestStartDate, Endianess.Big); //Era WriteBEUInt
            dst.WriteUInt(requestEndDate, Endianess.Big); //Era WriteBEUInt
            dst.WriteByte(ProgressiveNumber);
        }

        public override void SetValue(EnigmaObject dkObject, byte channel, object value)
        {
        }


        public override bool ExtractData(IStrategyResult sr)
        {
            ((EnigmaDeviceConfiguration)(sr.CurrentDeviceConfiguration)).NxtStatLogSectors = new List<ushort>();
            for (int i = 0; i < NXT_STAT_SECTORS_NUMBER; i++)
            {
                if (recordsPerSector[i] > 0)
                    ((EnigmaDeviceConfiguration)(sr.CurrentDeviceConfiguration)).NxtStatLogSectors.Add((ushort)i);
            }

            //List<int> pluto = recordsPerSector.Select((v, i) => new { v, i }).Where(x => x.v > 0).Select(x => x.i).ToList();
            return true;
        }

    }
}
