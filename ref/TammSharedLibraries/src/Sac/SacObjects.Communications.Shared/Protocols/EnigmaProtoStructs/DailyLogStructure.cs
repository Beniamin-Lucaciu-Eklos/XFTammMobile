using SharedDataStore;
using System.Collections.Generic;
using System.IO;
using Tsm.TShield;
using Tsm.Utils;

namespace SACObjects.Communications.Protocols
{
    public class DailyLogStructure : EnigmaStructure, ITShieldMultiReadable
    {
        //Parametri per la scrittura
        public byte requestMode;
        public byte[] unused = new byte[2];
        public uint startDateTime;
        public uint endDateTime;


        //Parametri di lettura
        public List<EnigmaStructure> dailyLogs = new List<EnigmaStructure>();

        public DailyLogStructure(EnigmaDeviceType devType) : base(EnigmaStructID.DailyReport, devType)
        {
        }

        public override void ReadFrom(Stream src)
        {
        }

        public bool ReadFrom(byte structureID, Stream src)
        {

            if (structureID == (byte)EnigmaStructID.DailyReportEND)
            {
                return true;
            }
            else
            {
                if ((structureID == (byte)EnigmaStructID.DailyReport01) || (structureID == (byte)EnigmaStructID.DailyReport02) || (structureID == (byte)EnigmaStructID.DailyReport03))
                {
                    EnigmaStructure Log_g = CreateEnigmaStructure((EnigmaStructID)structureID, deviceType);
                    Log_g.ReadFrom(src);
                    dailyLogs.Add(Log_g);
                    return false;
                }
                else
                {
                    // struttura non attesa, vado avanti? Dico al Wrapper di fermarsi
                    return true;
                }
            }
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
            foreach (EnigmaStructure st in dailyLogs)
            {
                // Controllo ridondante perchè in lista ce l'ho messe io e ho messo solo quelle che mi aspettavo
                if ((st.structureID == EnigmaStructID.DailyReport01) || (st.structureID == EnigmaStructID.DailyReport02) || (st.structureID == EnigmaStructID.DailyReport03))
                {
                    st.ExtractData(sr);
                }
                else
                {
                    // E' arrivata una struttura non attesa, che si fa? per ora interrompo e ritorno false. Potremmo ignorare ed andare avanti
                    return false;
                }
            }
            return true;
        }
    }
}

