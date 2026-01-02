using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.IO;
using Tsm.Utils;

namespace SACObjects.Communications.Protocols
{
    public class DailyLogStructureDk : EnigmaStructure
    {
        //Parametri per la scrittura
        public byte requestMode;
        public byte[] unused = new byte[2];
        public uint startDateTime;
        public uint endDateTime;

        //Parametri di lettura
        public byte[] dailyLogIdentifier = new byte[8];
        public byte oraFineGiorno;
        public uint startLogDateTime;
        public byte[] dailyDiag = new byte[2];
        public ushort regIndex;
        public byte lastGsmValue;
        public byte lastSmsReason;
        public uint batteryStatusSlot1;
        public uint batteryStatusSlot2;
        public byte slot1ChannelNumber;
        public byte[] slot1Record = new byte[25];
        public byte slot2ChannelNumber;
        public byte[] slot2Record = new byte[25];
        public byte slot3ChannelNumber;
        public byte[] slot3Record = new byte[25];
        public byte slot4ChannelNumber;
        public byte[] slot4Record = new byte[25];


        public DailyLogStructureDk(EnigmaStructID dkStruct, EnigmaDeviceType devType) : base(dkStruct, devType) { }

        public override void ReadFrom(Stream src)
        {

            dailyLogIdentifier = src.ReadBytes(8);

            int temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            oraFineGiorno = (byte)temp;

            startLogDateTime = src.ReadUInt(Endianess.Big); //Era ReadBEUInt

            dailyDiag = src.ReadBytes(2);

            regIndex = src.ReadUShort(Endianess.Big); //Era ReadBEUShort

            temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            lastGsmValue = (byte)temp;


            temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            lastSmsReason = (byte)temp;

            batteryStatusSlot1 = src.ReadUInt(Endianess.Big); //Era ReadBEUInt
            batteryStatusSlot2 = src.ReadUInt(Endianess.Big); //Era ReadBEUInt

            temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            slot1ChannelNumber = (byte)temp;

            slot1Record = src.ReadBytes(25);

            temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            slot2ChannelNumber = (byte)temp;

            slot2Record = src.ReadBytes(25);

            temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            slot3ChannelNumber = (byte)temp;

            slot3Record = src.ReadBytes(25);


            temp = src.ReadByte();
            if (temp == -1)
                throw new EndOfStreamException();
            slot4ChannelNumber = (byte)temp;

            slot4Record = src.ReadBytes(25);

        }

        public override void WriteTo(Stream dst)
        {
            dst.WriteByte(requestMode);
            dst.Write(unused, 0, unused.Length);
            dst.WriteUInt(startDateTime, Endianess.Big); //Era WriteBEUInt
            dst.WriteUInt(endDateTime, Endianess.Big); //Era WriteBEUInt
        }

        public override void SetValue(EnigmaObject dkObject, byte channel, object value)
        {
            switch (dkObject)
            {
                case EnigmaObject.DailyReportRequestMode:
                    requestMode = (byte)value;
                    break;

                case EnigmaObject.DailyReportStartTime:
                    startDateTime = (uint)value;
                    break;

                case EnigmaObject.DailyReportEndTime:
                    startDateTime = (uint)value;
                    break;
            }
        }

        public override bool ExtractData(IStrategyResult sr)
        {
            //I valori che sono a comune con tutti i log (esempio valori batteria) potremmo pensare di metterli in alcuni
            //campi del meterinfo (per ora no)
            //Nelle CathodicMeasure metto solo i campi relativi ai canali (quindi gli slot)

            // DTV = data campionamento (è il giorno a cui si riferisce la CathodicMeasure.
            // startLogDateTime è l'inizio di campionamento del log che normalmente è l'inizio giorno)
            // DTVL = Data registrazione

            // Non è detto che il campionamento sia partito a OFG quindi non posso controllare se l'ora di campionamento
            // è corretta.
            // Io comunque riporto la data di campionamento così rimane traccia che sono valori statistici presi su un
            // giorno non completo    
            // Datalog sarà in device timedate



            //09-05-2024 ho tovato dei vecchi Log del 2019 in cui, qui in startLogDateTime, c'era la data in UnixTime e non 
            //il numero di secondi dal 01-01-2000. Adesso non ricordo quale è la versione giusta. Ma ricordo che il Drone
            //Faceva spesso confusione tra i due formati delle date.
            DateTime DataLog = EpochLibrary.Unix.ToDateTime(startLogDateTime);
            if (DataLog.Year < 2000)
            {
                DataLog = EpochLibrary.ZigBee.ToDateTime(startLogDateTime);
            }

            CathodicRecord cm;
            //Gli slot con ChannelNumber pari a OxFF verrebbero scartati nella Tinfo.CreateCathodicMeasure.
            //è meglio scartarli subito.
            if (slot1ChannelNumber != 0 && slot1ChannelNumber != 0xFF)
            {
                SlotInformation Tinfo = new SlotInformation(slot1ChannelNumber, slot1Record);
                cm = Tinfo.CreateCathodicMeasure(sr.IDTLT, DataLog);
                if (cm != null)
                    sr.CathodicRecords.Add(cm);
            }

            if (slot2ChannelNumber != 0 && slot2ChannelNumber != 0xFF)
            {
                SlotInformation Tinfo = new SlotInformation(slot2ChannelNumber, slot2Record);
                cm = Tinfo.CreateCathodicMeasure(sr.IDTLT, DataLog);
                if (cm != null)
                    sr.CathodicRecords.Add(cm);
            }

            if (slot3ChannelNumber != 0 && slot3ChannelNumber != 0xFF)
            {
                SlotInformation Tinfo = new SlotInformation(slot3ChannelNumber, slot3Record);
                cm = Tinfo.CreateCathodicMeasure(sr.IDTLT, DataLog);
                if (cm != null)
                    sr.CathodicRecords.Add(cm);
            }

            if (slot4ChannelNumber != 0 && slot4ChannelNumber != 0xFF)
            {
                SlotInformation Tinfo = new SlotInformation(slot4ChannelNumber, slot4Record);
                cm = Tinfo.CreateCathodicMeasure(sr.IDTLT, DataLog);
                if (cm != null)
                    sr.CathodicRecords.Add(cm);
            }

            return true;
        }

    }
}