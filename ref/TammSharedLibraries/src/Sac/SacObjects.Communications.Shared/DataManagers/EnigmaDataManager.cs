using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;

namespace SACObjects.Communications.DataManagers
{
    //Perché non derivare da MeasureStorageDataManager?
    //Qui non derivo da BaseDataManager altrimenti dovrei includere tutto nella 
    //SharedLibrary. Eventualmente facciamo una gerarchia a parte
    public class EnigmaDataManager
    {
        public TimeZoneHelper BaseTime;

        public EnigmaDataManager(int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode)
        {
            if ((ofgc < 0) || (ofgc > 23))
            {
                throw new ArgumentOutOfRangeException($"OFG {ofgc} is out of range");
            }
            CreateBaseTimeZoneHelper(ofgc, remoteZoneCode, deviceZoneCode);
        }

        protected void CreateBaseTimeZoneHelper(int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode)
        {
            TimeSpan ofgSpan = new TimeSpan(ofgc, 0, 0);
            BaseTime = new TimeZoneHelper(ofgSpan, remoteZoneCode, deviceZoneCode);
        }

        public static int EstraiValore(byte[] buffer, int iOffset, out ushort usResult)
        {
            if (buffer == null || buffer.Length < iOffset + 2)
            {
                usResult = 0;
                return iOffset;
            }
            usResult = buffer[iOffset++];
            usResult = (ushort)((usResult << 8) + buffer[iOffset++]);
            return iOffset;
        }

        public static int EstraiValore(byte[] buffer, int iOffset, out uint uiResult)
        {
            if (buffer == null || buffer.Length < iOffset + 4)
            {
                uiResult = 0;
                return iOffset;
            }
            uiResult = buffer[iOffset++];
            uiResult = (uiResult << 8) + buffer[iOffset++];
            uiResult = (uiResult << 8) + buffer[iOffset++];
            uiResult = (uiResult << 8) + buffer[iOffset++];
            return iOffset;
        }

        #region Metodi di estrazione usati in più di una struttura

        public static bool GetDeviceTypeFromDeviceID(string deviceID, out EnigmaDeviceType deviceType)
        {
            if (deviceID.ToUpper().StartsWith("DK"))
            {
                deviceType = EnigmaDeviceType.DK;
                return true;
            }
            else if (deviceID.ToUpper().StartsWith("NXT"))
            {
                deviceType = EnigmaDeviceType.NXT;
                return true;
            }
            deviceType = EnigmaDeviceType.DK;
            return false;
        }

        #region Metodi di estrazione diagnostica

        static MeterDiag?[] DiagnosticaNext = {
                MeterDiag.Allarme_Canale_1_DC,   //CH1_DC
                MeterDiag.Allarme_Canale_2_DC,   //CH2_DC
                MeterDiag.Allarme_Canale_3_DC,   //CH3_DC
                MeterDiag.Allarme_Canale_4_DC,   //CH4_DC
                MeterDiag.Allarme_Canale_1_AC,   //CH1_AC
                MeterDiag.Allarme_Canale_2_AC,   //CH2_AC
                MeterDiag.Allarme_Canale_3_AC,   //CH3_AC
                MeterDiag.Allarme_Canale_4_AC,   //CH4_AC
                MeterDiag.Allarme_Canale_OFF,    //CH_OFF
                MeterDiag.Low_battery,           //Main_Battery_Low
                MeterDiag.Low_battery,           //GSM_Battery_Low
                MeterDiag.Guasto_alimentazione,  //Mancanza Alimentatore 220
                MeterDiag.Allarme_hardware_SD,   //Mancanza Scheda SD
                MeterDiag.Disallineamento_clock, //Disallineamento orologio - già fatto nella Allinea_clock()
                MeterDiag.Disallineamento_calib, //Disallineamento calibrazione
                MeterDiag.Allarme_hardware       //Hardware Failure
                                    };

        static MeterDiag?[] DiagnosticaDK = {
                MeterDiag.Allarme_Canale_1_DC,  //CH1_DC
                MeterDiag.Allarme_Canale_2_DC,  //CH2_DC
                MeterDiag.Allarme_Canale_3_DC,  //CH3_DC
                MeterDiag.Allarme_Canale_4_DC,  //CH4_DC
                MeterDiag.Allarme_Canale_1_AC,  //CH1_AC
                MeterDiag.Allarme_Canale_2_AC,  //CH2_AC
                MeterDiag.Allarme_Canale_3_AC,  //CH3_AC
                MeterDiag.Allarme_Canale_4_AC,  //CH4_AC
                MeterDiag.Allarme_Canale_OFF,   //CH_OFF
                MeterDiag.Allarme_Canale_FREQ,  //CH_FREQ
                MeterDiag.Allarme_Diagnostics,  //Alarm Diagnostics
                MeterDiag.Low_battery,          //Battery
                MeterDiag.Guasto_alimentazione, //Mancanza Alimentatore 220
                MeterDiag.Allarme_hardware_SD,  //Permanent DATA - Mancanza Scheda SD                   
                MeterDiag.Allarme_hardware,     //HW FAILURE
                MeterDiag.Allarme_non_gestito   //Allarm_16
                                    };

        public static List<MeterDiag> ExtractDiag(ushort diag, EnigmaDeviceType currDeviceType)
        {
            if (currDeviceType == EnigmaDeviceType.NXT)
                return StringBitHelper.BitmappedFlagsToList(diag, DiagnosticaNext);

            if (currDeviceType == EnigmaDeviceType.DK)
                return StringBitHelper.BitmappedFlagsToList(diag, DiagnosticaDK);

            return null;
        }

        #region Metodi per la creazione di eventi dalla diagnostica

        public static void ExtractEventsFromDiag(ushort diag, ushort oldDiag, List<MeterEvent> eventList, EnigmaDeviceType currDeviceType)
        {
            ushort bitMask = 1;
            for (int i = 0; i < 16; bitMask <<= 1, i++)
            {
                ushort maskedDiag = (ushort)(diag & bitMask);
                ushort maskedOldDiag = (ushort)(oldDiag & bitMask);
                if (maskedOldDiag != maskedDiag)
                {
                    if (maskedDiag > 0)
                    {
                        //Creo evento di apertura dell'evento i esimo
                        AddEvent(eventList, true, maskedDiag, i, currDeviceType);
                    }
                    else
                    {
                        //Creo evento di chiusura dell'evento i esimo
                        AddEvent(eventList, false, maskedOldDiag, i, currDeviceType);
                    }
                }
            }
            return;
        }

        private static void AddEvent(List<MeterEvent> eventList, bool startEnd, ushort hexEvento, int bitOrder, EnigmaDeviceType currDeviceType)
        {
            MeterEvent me = CreateEvent(startEnd, hexEvento, bitOrder, currDeviceType);
            if (me.GlobalID.HasValue)
                eventList.Add(me);
        }

        private static MeterEvent CreateEvent(bool startEnd, ushort hexEvento, int bitOrder, EnigmaDeviceType currDeviceType)
        {
            //Convertire in orario di device presenta grossi problemi, vedo poi come posso risolverli
            //DateTime dtNowDevice = BaseTime.ConvertLocalToDeviceTime(DateTime.Now);
            DateTime dtNowDevice = DateTime.Now;
            MeterEvent me = new MeterEvent
            {
                //Nella data dell'evento metto "Now" traslato all'ora del dispositivo. (No, non è traslato, almeno per ora)
                DataEvento = dtNowDevice.AddSeconds(2 * bitOrder),
                InizioFine = startEnd ? EventStartEnd.Inizio : EventStartEnd.Fine,
                HexEvento = hexEvento.ToString("X4"),
                GlobalID = MapDiagToEgid(hexEvento, currDeviceType),
                Descrizione = GetDescFromDiag(hexEvento, currDeviceType),
                InfoAggiuntive2 = "Source: DIAG"
            };
            me.ProgressivoEvento = (uint)EnigmaProtocol.ConvertDateTimeToSeconds(me.DataEvento.ToUniversalTime(), currDeviceType);
            return me;
        }


        protected static Dictionary<ushort, EgId.EInfo> NextEventDescription = new Dictionary<ushort, EgId.EInfo>()
        {
            { 0x0001, new EgId.EInfo("Allarme canale 1 DC", EventStartEnd.NonDefinito, EgId.AllarmeCanale1DC) },
            { 0x0002, new EgId.EInfo("Allarme canale 2 DC", EventStartEnd.NonDefinito, EgId.AllarmeCanale2DC) },
            { 0x0004, new EgId.EInfo("Allarme canale 3 DC", EventStartEnd.NonDefinito, EgId.AllarmeCanale3DC) },
            { 0x0008, new EgId.EInfo("Allarme canale 4 DC", EventStartEnd.NonDefinito, EgId.AllarmeCanale4DC) },
            { 0x0010, new EgId.EInfo("Allarme canale 1 AC", EventStartEnd.NonDefinito, EgId.AllarmeCanale1AC) },
            { 0x0020, new EgId.EInfo("Allarme canale 2 AC", EventStartEnd.NonDefinito, EgId.AllarmeCanale2AC) },
            { 0x0040, new EgId.EInfo("Allarme canale 3 AC", EventStartEnd.NonDefinito, EgId.AllarmeCanale3AC) },
            { 0x0080, new EgId.EInfo("Allarme canale 4 AC", EventStartEnd.NonDefinito, EgId.AllarmeCanale4AC) },
            { 0x0100, new EgId.EInfo("Allarme canale OFF", EventStartEnd.NonDefinito, EgId.AllarmeCanaleOFF) },
            { 0x0200, new EgId.EInfo("Livello basso batteria principale", EventStartEnd.NonDefinito, EgId.BatteriaSottoLivelloCritico) },
            { 0x0400, new EgId.EInfo("Livello basso batteria modem GSM", EventStartEnd.NonDefinito, EgId.BatteriaGSMSottoLivelloCritico) },
            { 0x0800, new EgId.EInfo("Mancanza di alimentazione esterna", EventStartEnd.NonDefinito, EgId.MancanzaAlimentazioneEsterna) },
            { 0x1000, new EgId.EInfo("Allarme hardware salvataggio permanente dati", EventStartEnd.NonDefinito, EgId.AllarmeHardwareSalvataggioDati) },
            { 0x2000, new EgId.EInfo("Disallineamento orologio", EventStartEnd.NonDefinito, EgId.SyncroClockTroppoGrande) },
            { 0x4000, new EgId.EInfo("Disallineamento calibrazione", EventStartEnd.NonDefinito, EgId.DisallineamentoCalibrazione) },
            { 0x8000, new EgId.EInfo("Allarme hardware", EventStartEnd.NonDefinito, EgId.AllarmeHardware) },
        };

        protected static Dictionary<ushort, EgId.EInfo> DKEventDescription = new Dictionary<ushort, EgId.EInfo>()
        {
            { 0x0001, new EgId.EInfo("Allarme canale 1 DC", EventStartEnd.NonDefinito, EgId.AllarmeCanale1DC) },
            { 0x0002, new EgId.EInfo("Allarme canale 2 DC", EventStartEnd.NonDefinito, EgId.AllarmeCanale2DC) },
            { 0x0004, new EgId.EInfo("Allarme canale 3 DC", EventStartEnd.NonDefinito, EgId.AllarmeCanale3DC) },
            { 0x0008, new EgId.EInfo("Allarme canale 4 DC", EventStartEnd.NonDefinito, EgId.AllarmeCanale4DC) },
            { 0x0010, new EgId.EInfo("Allarme canale 1 AC", EventStartEnd.NonDefinito, EgId.AllarmeCanale1AC) },
            { 0x0020, new EgId.EInfo("Allarme canale 2 AC", EventStartEnd.NonDefinito, EgId.AllarmeCanale2AC) },
            { 0x0040, new EgId.EInfo("Allarme canale 3 AC", EventStartEnd.NonDefinito, EgId.AllarmeCanale3AC) },
            { 0x0080, new EgId.EInfo("Allarme canale 4 AC", EventStartEnd.NonDefinito, EgId.AllarmeCanale4AC) },
            { 0x0100, new EgId.EInfo("Allarme canale OFF", EventStartEnd.NonDefinito, EgId.AllarmeCanaleOFF) },
            { 0x0200, new EgId.EInfo("Allarme canale frequenza", EventStartEnd.NonDefinito, EgId.AllarmeCanaleFREQ) },
            { 0x0400, new EgId.EInfo("Allarme diagnostica", EventStartEnd.NonDefinito, EgId.AllarmeDiagnostica) },
            { 0x0800, new EgId.EInfo("Livello basso batteria principale", EventStartEnd.NonDefinito, EgId.BatteriaSottoLivelloCritico) },
            { 0x1000, new EgId.EInfo("Mancanza di alimentazione esterna", EventStartEnd.NonDefinito, EgId.MancanzaAlimentazioneEsterna) },
            { 0x2000, new EgId.EInfo("Allarme hardware salvataggio permanente dati", EventStartEnd.NonDefinito, EgId.AllarmeHardwareSalvataggioDati) },
            { 0x4000, new EgId.EInfo("Allarme hardware", EventStartEnd.NonDefinito, EgId.AllarmeHardware) },
        };

        private static int? MapDiagToEgid(ushort hexEvento, EnigmaDeviceType currDeviceType)
        {
            EgId.EInfo currEinfo = GetEinfo(hexEvento, currDeviceType);
            if (currEinfo == null)
                return null;

            return currEinfo.globalID;
        }

        private static EgId.EInfo GetEinfo(ushort hexEvento, EnigmaDeviceType currDeviceType)
        {
            Dictionary<ushort, EgId.EInfo> currDict = null;
            switch (currDeviceType)
            {
                case EnigmaDeviceType.NXT:
                    currDict = NextEventDescription;
                    break;

                case EnigmaDeviceType.DK:
                    currDict = DKEventDescription;
                    break;
            }

            if (currDict == null)
                return null;

            EgId.EInfo currEinfo = null;
            if (!currDict.TryGetValue(hexEvento, out currEinfo))
                return null;

            return currEinfo;
        }

        private static string GetDescFromDiag(ushort hexEvento, EnigmaDeviceType currDeviceType)
        {
            EgId.EInfo currEinfo = GetEinfo(hexEvento, currDeviceType);
            if (currEinfo == null)
                return string.Empty;

            return currEinfo.description;
        }

        #endregion

        #endregion

        //Attenzione a non modificare il tipo ritornato o a togliere i cast perchè non funziona più!
        public static int ExtractGsmLevelIndbm(byte gsmLevel, EnigmaDeviceType deviceType)
        {
            //Sul next i cast erano i seguenti. Quello implementato qui è leggermente diverso ma funziona. 
            //Attenzione a non usare il cast a int perchè cambierebbe il valore!!!
            //sr.MeterInfo.GSMSignal = -(sbyte)(~modemStatus[1] + 1);

            if (deviceType == EnigmaDeviceType.NXT)
            {
                //Il numero negativo è rappresentato in complemento a 2.
                //Per ottenere il modulo del numero negativo rappresentato faccio il complemento a 1 e poi aggiungo 1.
                //Per ottenere il numero negativo rappresentato agglingo poi il segno meno.
                //Ma devo fare attenzione perchè l'operatore di complemento a 1 (~) è un operatore per interi.
                //return (sbyte)(-(~gsmLevel + 1));
                //Otterrei il giusto valore negativo anche sottraendo 256.
                //return (sbyte)(gsmLevel - 256); 

                //Mi sembra più semplice far fare al compilare
                return (sbyte)gsmLevel;
            }
            else
            {
                return RadioLevel.ConvertCSQ(gsmLevel);
            }
        }

        #endregion

        #region Metodi per la creazione degli eventi da SMS


        public void AddEvent(List<MeterEvent> eventList, DateTime alarmDT, string[] args, EnigmaDeviceType currDeviceType)
        {
            //CH6 MAX ON 10.00V

            ushort hexEvento = 0xFFFF;
            if (!DkSmsEventDescription.TryGetValue(args[0], out hexEvento))
            {
                //Mettere un log per indicare l'errore
                //return;
                throw new Exception($"Invalid value {args[0]} for hexEvento");
            }

            bool startEnd = true;
            switch (args[2])
            {
                case "ON":
                    startEnd = true;
                    break;

                case "OFF":
                    startEnd = false;
                    break;

                default:
                    //Anche qui ci vorrebbe un log
                    throw new Exception($"Invalid value {args[2]} for start-end");
                    //return;
                    //break;
            }


            MeterEvent me = new MeterEvent();

            //Nella data dell'evento metto "Now" traslato all'ora del dispositivo. (No, non è traslato, almeno per ora)
            me.DataEvento = alarmDT;
            me.InizioFine = startEnd ? EventStartEnd.Inizio : EventStartEnd.Fine;
            me.ProgressivoEvento = (uint)EnigmaProtocol.ConvertDateTimeToSeconds(me.DataEvento, currDeviceType);
            me.HexEvento = hexEvento.ToString("X4");
            me.GlobalID = MapDiagToEgid(hexEvento, currDeviceType);
            me.Descrizione = GetDescFromDiag(hexEvento, currDeviceType);
            me.InfoAggiuntive1 = args[1] + " " + args[3];
            me.InfoAggiuntive2 = "Source: SMS";
            if (me.GlobalID.HasValue)
                eventList.Add(me);

        }

        protected static Dictionary<string, ushort> DkSmsEventDescription = new Dictionary<string, ushort>()
        {
            { "CH1", 0x0001 },
            { "CH2", 0x0002 },
            { "CH3", 0x0004 },
            { "CH4", 0x0008 },
            { "CH5", 0x0010 },
            { "CH6", 0x0020 },
            { "CH7", 0x0040 },
            { "CH8", 0x0080 },
            { "CH9", 0x0100 },
            { "CH10", 0x0200 },
            //{ "DIAGNOSTICS", 0x0400 },
            //{ "BATTERY LOW", 0x0800 },
            //{ "EXTERN POWER LINE", 0x1000 },
            //{ "PERMANENT DATA", 0x2000 },
            //{ "ALARM15", 0x4000 },
        };

        #endregion
    }
}
