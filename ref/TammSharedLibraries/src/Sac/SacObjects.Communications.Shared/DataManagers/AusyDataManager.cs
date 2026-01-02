using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
//using static SACObjects.Communications.Strategies.AusyCommandsFromMdm;

namespace SACObjects.Communications.DataManagers
{
    public class AusyDataManager : BaseDataManager
    {
        public TimeZoneHelper BaseTime;
        //Mappatura canali ammessi:
        //1: Canale 1 di pressione 
        //2: Canale 2 di pressione 
        //3: Canale temperatura PT1000 

        //Nei pacchetti di log session in canale inizia da 1
        private readonly ushort[] LogSessionChannels = new ushort[] { 1, 2/*, 3 */}; //Comento il 3, per adesso scarto eventuali log del canale di temperatura

        private readonly DateTime TimestampLowerLimit = new DateTime(2000, 1, 1);

        //Indica se nella estrazione devo considerare la presenza di un solo canale o di due. 
        //Questo influisce sulla unità di misura del canale. Ed anche sul suo OutType.
        //Nella email di Alessandro Bettaglio di giovedì 19/05/2022 17:18 si legge:
        //In configurazione con un canale attivo (terminale di rete) è popolato solo il canale 1, con scala in millibar
        //In configurazione con due canali attivi = canale 1 scala in bar, canale 2 scala in millibar
        private bool firstChannelOnly = true;
        private uint channelToBeDeleted = 0;
        private readonly Costruttore DeviceCost;

        private readonly static Dictionary<ushort, EgId.EInfoBase> AusyAnalogEventCodes = new Dictionary<ushort, EgId.EInfoBase>()
        {
            [0x0000] = new EgId.EInfo("Pressione upstream ingresso nella fascia Bassa Bassa", EventStartEnd.NonDefinito, EgId.PressioneMonte_IngressoInFasciaBassaBassa),
            [0x0001] = new EgId.EInfo("Pressione upstream ingresso nella fascia Bassa", EventStartEnd.NonDefinito, EgId.PressioneMonte_IngressoInFasciaBassa),
            [0x0002] = new EgId.EInfo("Pressione upstream ingresso nella fascia Normale", EventStartEnd.NonDefinito, EgId.PressioneMonte_IngressoInFasciaNormale),
            [0x0003] = new EgId.EInfo("Pressione upstream ingresso nella fascia Alta", EventStartEnd.NonDefinito, EgId.PressioneMonte_IngressoInFasciaAlta),
            [0x0004] = new EgId.EInfo("Pressione upstream ingresso nella fascia Alta Alta", EventStartEnd.NonDefinito, EgId.PressioneMonte_IngressoInFasciaAltaAlta),

            [0x0100] = new EgId.EInfo("Pressione downstream ingresso nella fascia Bassa Bassa", EventStartEnd.NonDefinito, EgId.PressioneValle_IngressoInFasciaBassaBassa),
            [0x0101] = new EgId.EInfo("Pressione downstream ingresso nella fascia Bassa", EventStartEnd.NonDefinito, EgId.PressioneValle_IngressoInFasciaBassa),
            [0x0102] = new EgId.EInfo("Pressione downstream ingresso nella fascia Normale", EventStartEnd.NonDefinito, EgId.PressioneValle_IngressoInFasciaNormale),
            [0x0103] = new EgId.EInfo("Pressione downstream ingresso nella fascia Alta", EventStartEnd.NonDefinito, EgId.PressioneValle_IngressoInFasciaAlta),
            [0x0104] = new EgId.EInfo("Pressione downstream ingresso nella fascia Alta Alta", EventStartEnd.NonDefinito, EgId.PressioneValle_IngressoInFasciaAltaAlta),

            [0x0200] = new EgId.EInfo("Temperatura ingresso nella fascia Bassa Bassa", EventStartEnd.NonDefinito, EgId.Temperatura_IngressoInFasciaBassaBassa),
            [0x0201] = new EgId.EInfo("Temperatura ingresso nella fascia Bassa", EventStartEnd.NonDefinito, EgId.Temperatura_IngressoInFasciaBassa),
            [0x0202] = new EgId.EInfo("Temperatura ingresso nella fascia Normale", EventStartEnd.NonDefinito, EgId.Temperatura_IngressoInFasciaNormale),
            [0x0203] = new EgId.EInfo("Temperatura ingresso nella fascia Alta", EventStartEnd.NonDefinito, EgId.Temperatura_IngressoInFasciaAlta),
            [0x0204] = new EgId.EInfo("Temperatura ingresso nella fascia Alta Alta", EventStartEnd.NonDefinito, EgId.Temperatura_IngressoInFasciaAltaAlta),
        };

        private readonly static Dictionary<uint, EgId.EInfoBase> AusyAlarmCodes = new Dictionary<uint, EgId.EInfoBase>()
        {
            [0x00000000] = new EgId.EInfo("Riservato 0", EventStartEnd.NonDefinito, EgId.Riservato),
            [0x00000001] = new EgId.EInfo("Allarme di batteria microcontrollore in esaurimento", EventStartEnd.NonDefinito, EgId.BatteriaSottoLivelloCritico),
            [0x00000002] = new EgId.EInfo("Allarme di batteria modem in esaurimento", EventStartEnd.NonDefinito, EgId.BatteriaGSMSottoLivelloCritico),
            [0x00000003] = new EgId.EInfo("Allarme di errore hardware dell'ADC", EventStartEnd.NonDefinito, EgId.AllarmeHardware),
            [0x00000004] = new EgId.EInfo("Allarme di errore hardware dell'orologio interno", EventStartEnd.NonDefinito, EgId.AllarmeHardware),

            [0x00000005] = new EgId.EInfo("Allarme di errore hardware del modem", EventStartEnd.NonDefinito, EgId.AllarmeHardware),
            [0x00000006] = new EgId.EInfo("Allarme di errore hardware del modulo RF", EventStartEnd.NonDefinito, EgId.AllarmeHardware),
            [0x00000007] = new EgId.EInfo("Allarme di errore hardware della memoria flash", EventStartEnd.NonDefinito, EgId.AllarmeHardware),
            [0x00000008] = new EgId.EInfo("Allarme di errore hardware pulsante incastrato", EventStartEnd.NonDefinito, EgId.AllarmeHardware),
            [0x00000009] = new EgId.EInfo("Allarme di reset spontaneo della scheda", EventStartEnd.NonDefinito, EgId.ResetApparato),

            [0x0000000A] = new EgId.EInfo("Allarme di data/ora non conformi", EventStartEnd.NonDefinito, EgId.RTCError),
            [0x0000000B] = new EgId.EInfo("Allarme di errata alimentazione ADC", EventStartEnd.NonDefinito, EgId.MancanzaAlimentazionePrimaria),  //Rivedere
            [0x0000000C] = new EgId.EInfo("Allarme di segnale GSM basso o insufficiente", EventStartEnd.NonDefinito, EgId.GSMNetworkSignalLow),
            [0x0000000D] = new EgId.EInfo("Allarme di fallita comunicazione", EventStartEnd.NonDefinito, EgId.ErroreModuloComunicazioneRemota),  //Rivedere
            [0x0000000E] = new EgId.EInfo("Allarme di superamento soglia di temperatura", EventStartEnd.NonDefinito, EgId.SuperamentoSoglia),

            [0x0000000F] = new EgId.EInfo("Allarme Watchdog", EventStartEnd.NonDefinito, EgId.ErroreGenerico),  //Rivedere
            [0x00000010] = new EgId.EInfo("Riservato 16", EventStartEnd.NonDefinito, EgId.Riservato),
            [0x00000011] = new EgId.EInfo("Riservato 17", EventStartEnd.NonDefinito, EgId.Riservato),
        };

        public AusyDataManager(int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode, Costruttore deviceCost)
        {
            if ((ofgc < 0) || (ofgc > 23))
            {
                throw new ArgumentOutOfRangeException($"OFG {ofgc} is out of range");
            }
            TimeSpan ofgSpan = new TimeSpan(ofgc, 0, 0);
            BaseTime = new TimeZoneHelper(ofgSpan, remoteZoneCode, deviceZoneCode);
            DeviceCost = deviceCost;
            //this.ofg = ofgc;
        }

        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            throw new NotImplementedException();
        }

        #region Estrazione pacchetti

        #region Estrazione Pacchetti Stato macchina

        public bool ExtractMachineStatusPacket(byte[] message, DateTime utcMessageTime, IStrategyResult sr)
        {
            bool ext1 = ExtractVFFromMachineStatusPacket(message, sr);
            bool ext2 = ExtractClockFromMachineStatusPacket(message, utcMessageTime, sr);
            return ext1 && ext2;
        }

        private bool ExtractVFFromMachineStatusPacket(byte[] message, IStrategyResult sr)
        {
            int index = 25;

            if (!EstraiValore(message, ref index, 4, out string firmwareVersion))
                return false;
            firmwareVersion = firmwareVersion.TrimEnd('\x0');
            LoggerManager.Info($"ID {sr.IDTLT}: Received Firmware version: {firmwareVersion}");

            if (!EstraiValore(message, ref index, 2, out string builtInfirmwareVersion))
                return false;
            builtInfirmwareVersion = builtInfirmwareVersion.TrimEnd('\x0');

            LoggerManager.Info($"ID {sr.IDTLT}: Received Built in Firmware version: {builtInfirmwareVersion}");

            if (!EstraiValore(message, ref index, 4, out string hardwareVersion))
                return false;
            hardwareVersion = hardwareVersion.TrimEnd('\x0');

            LoggerManager.Info($"ID {sr.IDTLT}: Received Hardware version: {hardwareVersion}");

            LoggerManager.Info($"ID {sr.IDTLT}: Received Firmware version: {firmwareVersion}/{builtInfirmwareVersion}");

            sr.MeterInfo.VF = $"{firmwareVersion}/{builtInfirmwareVersion}";

            return true;
        }

        private bool ExtractClockFromMachineStatusPacket(byte[] message, DateTime utcMessageTime, IStrategyResult sr)
        {
            int index = 89;

            bool res = EstraiValore(message, ref index, out uint data);

            if (!res)
                return false;

            DateTime deviceTime = EpochLibrary.Unix.ToDateTime(data);
            DateTime deviceUtcTime = BaseTime.ConvertDeviceToUTC(deviceTime);

            //MessageTime è il dateTime.UtcNow salvato al momento dell'arrivo del messaggio.
            //Dal momento che faccio l'estrazione del pacchetto in differita mi sono salvato 
            //l'orario di arrivo del pacchetto per essere piu preciso nel calcolo dell'offset.
            sr.MeterInfo.ClockDisplacement = (utcMessageTime - deviceUtcTime).TotalSeconds;

            DateTime remoteTime = BaseTime.ConvertDeviceToRemoteTime(deviceTime);
            LoggerManager.Info($"ID {sr.IDTLT}: received machine status packet with timestamp {deviceTime} (DeviceTime) that is {remoteTime} (RemoteTime)");

            //Questo in realtà non serve. Si, serve per poter datare le temperature.
            //ClockValue espresso in UTC 
            sr.InternalInfo.clockValue = new ClockValue()
            {
                When = deviceUtcTime,
                Gmt = 0,               //ClockValue espresso in UTC 
                IsLegal = false        //ClockValue espresso in UTC 
            };

            return true;
        }

        #endregion Estrazione Pacchetti Stato macchina


        #region Estrazione Pacchetti Allarmi

        public bool ExtractAlarmPacket(byte[] message, IStrategyResult sr)
        {
            int index = 7;
            AusyAlarm ausyAlarm = new AusyAlarm();
            bool res;

            res = EstraiValore(message, ref index, out ausyAlarm.AlarmTimeStamp);
            res &= EstraiValore(message, ref index, out ausyAlarm.AlarmCode);
            if (!res)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Error in extracting alarm message");
                return res;
            }

            DateTime eventTimestampRemote = BaseTime.ConvertDeviceToRemoteTime(EpochLibrary.Unix.ToDateTime(ausyAlarm.AlarmTimeStamp));
            LoggerManager.Debug($"ID {sr.IDTLT}: received alarm with Alarm Timestamp:{ausyAlarm.AlarmTimeStamp} (Device) ({eventTimestampRemote} (Remote)), Alarm Code:{ausyAlarm.AlarmCode}");


            //Verifico che non ci siano già allarmi da triggerare.
            //Il caso anomalo è se al momento dell'arrivo di un AlarmPacket ho allarmi che ancora  non hanno ricevuto il trigger.
            AusyAlarm[] incompleteAlarms = ((AusyExtraInfo)sr.InternalInfo).ausyAlarms.Where(aa => (aa.AlarmTrigger == null)).ToArray();
            if ((incompleteAlarms != null) && (incompleteAlarms.Length > 0))
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: {incompleteAlarms.Length} untriggered alarms already present. Adding a new one.");
            }

            //Aggiungo l'evento che verrà poi completato dai due pacchetti successivi, quello col value e quello col trigger.
            ((AusyExtraInfo)sr.InternalInfo).ausyAlarms.Add(ausyAlarm);

            return res;
        }

        public bool ExtractAlarmTrigger(byte[] message, IStrategyResult sr)
        {
            int index = 7;
            bool res = true;

            res &= EstraiValore(message, ref index, out uint AlarmTrigger);

            if (!res)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Error in extracting alarm trigger message");
                return res;
            }

            LoggerManager.Debug($"ID {sr.IDTLT}: received Alarm Trigger {AlarmTrigger}");

            //Cerco l'allarme che è stato ricevuto nel pacchetto precedente.
            //Deve essere l'unico allarme che abbia AlarmTrigger null.
            //Non ce ne può essere più di uno, ma se ce ne fosse più di uno non saprei quale allarme completare.
            AusyAlarm[] incompleteAlarms = ((AusyExtraInfo)sr.InternalInfo).ausyAlarms.Where(aa => (aa.AlarmTrigger == null)).ToArray();


            //Quando arriva un pacchetto di alarm trigger ci deve essere uno ed un solo allarme da completare.
            //Se non c'è nessun allarme da completare non so cosa fare col pacchetto ricevuto.
            //Segnalo l'errore ed esco con false
            if ((incompleteAlarms == null) || (incompleteAlarms.Length == 0))
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Alarm to complete with this event trigger not found");
                return false;
            }


            //Quando arriva un pacchetto di alarm trigger ci deve essere uno ed un solo evento da completare.
            //Se c'è più di un evento da completare non so quale deve essere completato.
            //Cosa faccio? Completo il primo? O butto tutto?  Completo il primo!! 
            if (incompleteAlarms.Length > 1)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: {incompleteAlarms.Length} alarms found to be triggered. The first will be triggered.");
            }

            incompleteAlarms[0].AlarmTrigger = AlarmTrigger;

            DateTime alarmTimestampRemote = BaseTime.ConvertDeviceToRemoteTime(EpochLibrary.Unix.ToDateTime(incompleteAlarms[0].AlarmTimeStamp));
            LoggerManager.Debug($"ID {sr.IDTLT}: Triggered alarm with Alarm Timestamp: {incompleteAlarms[0].AlarmTimeStamp} (Device) ({alarmTimestampRemote} (Remote)), Alarm Code:{incompleteAlarms[0].AlarmCode}");

            return true;
        }

        #endregion Estrazione Pacchetti Allarmi


        #region Estrazione Pacchetti Parameters

        public bool ExtractParametersPacket(byte[] message, IStrategyResult sr)
        {
            return ExtractParametersPacket_InSingleSamples(message, sr);
        }

        //public bool ExtractParametersPacket_InMeterReadings(byte[] message, StrategyResult sr)
        //{
        //    int index = 25; //(7header + 18 [(40074 - 40065) *2])
        //    bool res = true;

        //    res &= EstraiValore(message, ref index, out ushort gsmSignal);

        //    res &= EstraiValore(message, ref index, out ushort t_h00);
        //    res &= EstraiValore(message, ref index, out ushort t_h06);
        //    res &= EstraiValore(message, ref index, out ushort t_h12);
        //    res &= EstraiValore(message, ref index, out ushort t_h18);

        //    if (!res) return false;
        //    DateTime today = DateTime.Now;

        //    sr.MeterInfo.RadioSignal1 = RadioLevel.ConvertCSQ((byte)gsmSignal);

        //    sr.Readings.Add(new MeterReading()
        //    {
        //        Check = ValidityCheck.Ok,
        //        PhysicalQuantity = OutType.Tenv,
        //        Timestamp = new DateTime(today.Year, today.Month, today.Day, 0, 0, 0),
        //        Value = t_h00
        //    });
        //    sr.Readings.Add(new MeterReading()
        //    {
        //        Check = ValidityCheck.Ok,
        //        PhysicalQuantity = OutType.Tenv,
        //        Timestamp = new DateTime(today.Year, today.Month, today.Day, 6, 0, 0),
        //        Value = t_h06
        //    });

        //    sr.Readings.Add(new MeterReading()
        //    {
        //        Check = ValidityCheck.Ok,
        //        PhysicalQuantity = OutType.Tenv,
        //        Timestamp = new DateTime(today.Year, today.Month, today.Day, 12, 0, 0),
        //        Value = t_h12
        //    });

        //    sr.Readings.Add(new MeterReading()
        //    {
        //        Check = ValidityCheck.Ok,
        //        PhysicalQuantity = OutType.Tenv,
        //        Timestamp = new DateTime(today.Year, today.Month, today.Day, 18, 0, 0),
        //        Value = t_h18
        //    });

        //    return true;
        //}

        private bool ExtractParametersPacket_InSingleSamples(byte[] message, IStrategyResult sr)
        {
            int index = 25; //(7header + 18 [(40074 - 40065) *2])
            bool res = true;

            res &= EstraiValore(message, ref index, out ushort gsmSignal);

            res &= EstraiValore(message, ref index, out ushort t_h00);
            res &= EstraiValore(message, ref index, out ushort t_h06);
            res &= EstraiValore(message, ref index, out ushort t_h12);
            res &= EstraiValore(message, ref index, out ushort t_h18);

            if (!res) return false;
            DateTime today = DateTime.Now;

            sr.MeterInfo.RadioSignal1 = RadioLevel.ConvertCSQ((byte)gsmSignal);

            sr.SamplesList.Add(new SingleSample()
            {
                TimeStamp = new DateTime(today.Year, today.Month, today.Day, 0, 0, 0),
                PhysicalQuantity = OutType.Tenv,
                Value = t_h00 / 10.0 + 273.15
            });
            sr.SamplesList.Add(new SingleSample()
            {
                TimeStamp = new DateTime(today.Year, today.Month, today.Day, 6, 0, 0),
                PhysicalQuantity = OutType.Tenv,
                Value = t_h06 / 10.0 + 273.15
            });

            sr.SamplesList.Add(new SingleSample()
            {
                TimeStamp = new DateTime(today.Year, today.Month, today.Day, 12, 0, 0),
                PhysicalQuantity = OutType.Tenv,
                Value = t_h12 / 10.0 + 273.15
            });

            sr.SamplesList.Add(new SingleSample()
            {
                TimeStamp = new DateTime(today.Year, today.Month, today.Day, 18, 0, 0),
                PhysicalQuantity = OutType.Tenv,
                Value = t_h18 / 10.0 + 273.15
            });

            return true;
        }

        #endregion Estrazione Pacchetti Parameters


        #region Estrazione Pacchetti di log

        public bool ExtractLogHeader(byte[] message, string kpdr, IStrategyResult sr)
        {
            int index = 7;
            string barcode = Encoding.ASCII.GetString(message, index, 8);
            index += 8;
            if (string.IsNullOrEmpty(barcode))
                return false;

            AusyLogHeader ausyLogHeader = new AusyLogHeader();
            ausyLogHeader.barcode = barcode;

            uint uiVal;
            bool res = EstraiValore(message, ref index, out uiVal);
            if (!res)
                return false;

            ausyLogHeader.sessionId = uiVal;
            LoggerManager.Debug($"ID {sr.IDTLT}: Log session id: {ausyLogHeader.sessionId}");

            ushort channel;
            res = EstraiValore(message, ref index, out channel);
            if (!res)
                return false;

            ausyLogHeader.channel = channel;
            LoggerManager.Debug($"ID {sr.IDTLT}: Log channel: {ausyLogHeader.channel}");


            res = EstraiValore(message, ref index, out uiVal);
            if (!res)
                return false;


            ausyLogHeader.blockTimeStamp = BaseTime.ConvertDeviceToRemoteTime(EpochLibrary.Unix.ToDateTime(uiVal));


            //Nella AusyExtraInfo lastAddedLogSession è inizializzato a 0.
            //Quando aggiungo una logSession, prima incremento e poi creo la LogSession, in questo modo
            //lastAddedLogSession indicherà sempre l'ultima sessione aggiunta.
            AusyLogSession logSession = new AusyLogSession(++((AusyExtraInfo)sr.InternalInfo).lastAddedLogSession)
            {
                kpdr = kpdr,
                logHeader = ausyLogHeader
            };
            //logSession.logHeader = new byte[message.Length];
            //Array.Copy(message, logSession.logHeader, message.Length);
            ((AusyExtraInfo)sr.InternalInfo).ausyLogSessions.Add(logSession);
            return true;
        }

        public bool ExtractLogMeasures(byte[] message, IStrategyResult sr)
        {
            //Nella AusyExtraInfo lastAddedLogSession è inizializzato a 0.
            //Quando aggiungo una logSession, prima incremento e poi creo la LogSession, in questo modo
            //lastAddedLogSession indicherà sempre l'ultima sessione aggiunta.
            AusyLogSession logSession = ((AusyExtraInfo)sr.InternalInfo).ausyLogSessions.FirstOrDefault(ls => ls.sessionOrderNumber == ((AusyExtraInfo)sr.InternalInfo).lastAddedLogSession);
            if (logSession == null)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: log session {((AusyExtraInfo)sr.InternalInfo).lastAddedLogSession} not found");
                return false;
            }

            //Adesso che ho trovato la logSession cerco il LogBlock a cui agganciare le misure.
            //Cerco il log di orderNumber più basso a cui manchino le misure.
            AusyLogBlock LogBlock = logSession.logBlocks.OrderBy(block => block.orderNumber).FirstOrDefault(block => block.logMeasures == null);

            //Se tutti i blocchi hanno le misure creo un nuovo blocco e lo aggiungo immediatamente alla logSession
            if (LogBlock == null)
            {
                LogBlock = new AusyLogBlock(++logSession.lastAddedLogBlock);
                logSession.logBlocks.Add(LogBlock);
            }

            //Adesso che ho trovato il logBlock a cui agganciare le misure le estraggo
            int index = 7;
            int numbOfMeasures = (message.Length - 7) / 4;
            if ((message.Length - 7) % 4 != 0)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: buffer is {message.Length - 7} bytes long and doesn't contain an integer number of measures");
            }

            float[] measures = new float[numbOfMeasures];

            bool res;
            for (int i = 0; i < measures.Length; i++)
            {
                res = EstraiValore(message, ref index, out float fVal);
                if (!res)
                    return false;
                measures[i] = fVal;
            }
            LoggerManager.Debug($"ID {sr.IDTLT}: Extracted {numbOfMeasures} measures: {string.Join("; ", measures)}");
            //Ma la copia serve davvero?
            //Non saprei, però non serve duplicare i valori
            //LogBlock.logMeasures = new float[measures.Length];
            //Array.Copy(measures, LogBlock.logMeasures, LogBlock.logMeasures.Length);
            LogBlock.logMeasures = measures;
            return true;
        }

        public bool ExtractLogTimestamps(byte[] message, IStrategyResult sr)
        {
            //Nella AusyExtraInfo lastAddedLogSession è inizializzato a 0.
            //Quando aggiungo una logSession, prima incremento e poi creo la LogSession, in questo modo
            //lastAddedLogSession indicherà sempre l'ultima sessione aggiunta.
            AusyLogSession logSession = ((AusyExtraInfo)sr.InternalInfo).ausyLogSessions.FirstOrDefault(ls => ls.sessionOrderNumber == ((AusyExtraInfo)sr.InternalInfo).lastAddedLogSession);
            if (logSession == null)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: log session {((AusyExtraInfo)sr.InternalInfo).lastAddedLogSession} not found");
                return false;
            }


            //Adesso che ho trovato la logSession cerco il LogBlock a cui agganciare i timestamps.
            //Cerco il log di orderNumber più basso a cui manchino i timestamps.
            AusyLogBlock logBlock = logSession.logBlocks.OrderBy(block => block.orderNumber).FirstOrDefault(block => block.logTimestamps == null);

            //Se tutti i blocchi hanno i timestamps creo un nuovo blocco e lo aggiungo immediatamente alla logSession
            if (logBlock == null)
            {
                logBlock = new AusyLogBlock(++logSession.lastAddedLogBlock);
                logSession.logBlocks.Add(logBlock);
            }

            //Adesso che ho trovato la logSession a cui agganciare i timestamps e li estraggo
            int index = 7;
            int numbOfTimestamps = (message.Length - 7) / 4;
            if ((message.Length - 7) % 4 != 0)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: buffer is {message.Length - 7} bytes long and doesn't contain an integer number of measures");
            }

            DateTime[] timeStamps = new DateTime[numbOfTimestamps];

            bool res;
            for (int i = 0; i < timeStamps.Length; i++)
            {
                res = EstraiValore(message, ref index, out uint uiVal);
                if (!res)
                    return false;
                timeStamps[i] = BaseTime.ConvertDeviceToRemoteTime(EpochLibrary.Unix.ToDateTime(uiVal));
            }
            LoggerManager.Debug($"ID {sr.IDTLT}: Extracted {numbOfTimestamps} LogTimestamp : {string.Join("; ", timeStamps)}");
            float percent = 0.85f;
            //Se più dell'85% dei campioni ha il numero di secondi diverso da 00 do il comando di reboot
            if (timeStamps.Count(dt => dt.Second != 0) > timeStamps.Length * percent)
                ((AusyExtraInfo)sr.InternalInfo).mustReboot = true;

            //Ma la copia serve davvero?
            //Di sicuro non serve duplicare i valori
            //logBlock.logTimestamps = new DateTime[timeStamps.Length];
            //Array.Copy(timeStamps, logBlock.logTimestamps, logBlock.logTimestamps.Length);
            logBlock.logTimestamps = timeStamps;
            return true;
        }

        public bool ExtractLogBlockNumber(byte[] message, IStrategyResult sr)
        {
            //Nella AusyExtraInfo lastAddedLogSession è inizializzato a 0.
            //Quando aggiungo una logSession, prima incremento e poi creo la LogSession, in questo modo
            //lastAddedLogSession indicherà sempre l'ultima sessione aggiunta.
            AusyLogSession logSession = ((AusyExtraInfo)sr.InternalInfo).ausyLogSessions.FirstOrDefault(ls => ls.sessionOrderNumber == ((AusyExtraInfo)sr.InternalInfo).lastAddedLogSession);
            if (logSession == null)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: log session {((AusyExtraInfo)sr.InternalInfo).lastAddedLogSession} not found");
                return false;
            }

            //Adesso che ho trovato la logSession cerco il LogBlock a cui assegnare il block number.
            //Cerco il log di orderNumber più basso a cui manchi il block number.
            AusyLogBlock logBlock = logSession.logBlocks.OrderBy(block => block.orderNumber).FirstOrDefault(block => block.numbered == false);

            //Se tutti i blocchi hanno già ricevuto il numero è molto strano, significa che ci sarà un blocco per cui il primo
            //pacchetto che ricevo è proprio il numero. Strano. Comunque creo il nuovo blocco anche se emetto un log.
            if (logBlock == null)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Block number packet arrived before measures packet and timestamps packet");
                logBlock = new AusyLogBlock(++logSession.lastAddedLogBlock);
                logSession.logBlocks.Add(logBlock);
            }

            //Adesso che ho trovato la logSession a cui agganciare il block number estraggo
            int index = 7;
            bool res = EstraiValore(message, ref index, out ushort blockNumber);
            if (!res)
                return false;

            logBlock.logBlockNumber = blockNumber;
            logBlock.numbered = true;
            return true;
        }

        public bool ExtractLogBlockTrigger(byte[] message, IStrategyResult sr)
        {
            //Nella AusyExtraInfo lastAddedLogSession è inizializzato a 0.
            //Quando aggiungo una logSession, prima incremento e poi creo la LogSession, in questo modo
            //lastAddedLogSession indicherà sempre l'ultima sessione aggiunta.
            AusyLogSession logSession = ((AusyExtraInfo)sr.InternalInfo).ausyLogSessions.FirstOrDefault(ls => ls.sessionOrderNumber == ((AusyExtraInfo)sr.InternalInfo).lastAddedLogSession);
            if (logSession == null)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: log session {((AusyExtraInfo)sr.InternalInfo).lastAddedLogSession} not found");
                return false;
            }

            //Adesso che ho trovato la logSession cerco il LogBlock a cui assegnare il block trigger.
            //Cerco il log di orderNumber più basso a cui manchi il trigger.
            AusyLogBlock logBlock = logSession.logBlocks.OrderBy(block => block.orderNumber).FirstOrDefault(block => block.triggered == false);

            //Se tutti i blocchi hanno già ricevuto il trigger è molto strano, significa che ci sarà un blocco per cui il primo
            //pacchetto che ricevo è proprio il trigger. Strano. Comunque creo il nuovo blocco anche se emetto un log.
            if (logBlock == null)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Block trigger packet arrived before measures packet, timestamps packet, and block number packet");
                logBlock = new AusyLogBlock(++logSession.lastAddedLogBlock);
                logSession.logBlocks.Add(logBlock);
            }

            //Adesso che ho trovato la logSession a cui agganciare le misure le estraggo
            int index = 7;
            bool res = EstraiValore(message, ref index, out ushort blockTrigger);
            if (!res)
                return false;

            logBlock.logBlockTrigger = blockTrigger;
            logBlock.triggered = true;
            return true;
        }

        #endregion Estrazione Pacchetti di log


        #region Estrazione Pacchetti di Pressure Statistic


        public bool ExtractPressureStatisticPacket(byte[] message, byte channel, IStrategyResult sr)
        {
            ChannelStatistics channelStatistics = ExtractPressureStatisticMessage(message, channel, sr.IDTLT);
            if (channelStatistics == null)
                return false;

            //Cerco la prima pressure statistics che non abbia timestamp, non abbia trigger e e non abbia nessuna channelStatistic
            //per il canale che ho ricevuto
            PressureStatistic pressureStatistic = ((AusyExtraInfo)sr.InternalInfo).pressureStatistics.FirstOrDefault(
                ps => (ps.timeStamp == null) && (ps.trigger == null) && (ps.channelStatistics.All(cs => cs.ChannelNumber != channel))
                );

            //Se non trovo una pressure statistics a cui aggiungere il channelStatistics per il canale la creo.
            if (pressureStatistic == null)
            {
                LoggerManager.Info($"ID {sr.IDTLT}: Pressure Statistic to be updated with statistics for channel {channel} not found. Adding a new one");
                pressureStatistic = new PressureStatistic();
                ((AusyExtraInfo)sr.InternalInfo).pressureStatistics.Add(pressureStatistic);
            }
            else
                LoggerManager.Info($"ID {sr.IDTLT}: Updating Pressure Statistic already present. Adding statistics for channel {channel}");

            pressureStatistic.channelStatistics.Add(channelStatistics);

            return true;
        }

        private ChannelStatistics ExtractPressureStatisticMessage(byte[] message, byte channel, string idtlt)
        {
            int index = 7;

            ChannelStatistics cs = new ChannelStatistics();
            cs.ChannelNumber = channel;

            //Float Media
            if (EstraiValore(message, ref index, out float floatValue))
                cs.MeanValue = floatValue;
            else
                LoggerManager.Warn($"ID {idtlt}: Error in extracting MeanValue for channel {channel}");

            //Float Massimo
            if (EstraiValore(message, ref index, out floatValue))
                cs.MaxValue = floatValue;
            else
                LoggerManager.Warn($"ID {idtlt}: Error in extracting MaxValue for channel {channel}");

            //Float Minimo
            if (EstraiValore(message, ref index, out floatValue))
                cs.MinValue = floatValue;
            else
                LoggerManager.Warn($"ID {idtlt}: Error in extracting MinValue for channel {channel}");

            //Float Minimo
            if (EstraiValore(message, ref index, out floatValue))
                cs.StandardDeviation = floatValue;
            else
                LoggerManager.Warn($"ID {idtlt}: Error in extracting Standard Deviation for channel {channel}");


            //Uint32 Tempo in range LL
            if (EstraiValore(message, ref index, out uint uintValue))
                cs.TimeInRangeLL = uintValue;
            else
                LoggerManager.Warn($"ID {idtlt}: Error in extracting Time in range LL for channel {channel}");

            //Uint32 Tempo in range L
            if (EstraiValore(message, ref index, out uintValue))
                cs.TimeInRangeL = uintValue;
            else
                LoggerManager.Warn($"ID {idtlt}: Error in extracting Time in range L for channel {channel}");

            //Uint32 Tempo in range Normale
            if (EstraiValore(message, ref index, out uintValue))
                cs.TimeInRangeN = uintValue;
            else
                LoggerManager.Warn($"ID {idtlt}: Error in extracting Time in range Normale for channel {channel}");

            //Uint32 Tempo in range H
            if (EstraiValore(message, ref index, out uintValue))
                cs.TimeInRangeH = uintValue;
            else
                LoggerManager.Warn($"ID {idtlt}: Error in extracting Time in range H for channel {channel}");

            //Uint32 Tempo in range HH
            if (EstraiValore(message, ref index, out uintValue))
                cs.TimeInRangeHH = uintValue;
            else
                LoggerManager.Warn($"ID {idtlt}: Error in extracting Time in range HH for channel {channel}");

            //Uint32 Current range
            if (EstraiValore(message, ref index, out ushort ushortValue))
                cs.CurrentRange = ushortValue;
            else
                LoggerManager.Warn($"ID {idtlt}: Error in extracting Current range for channel {channel}");

            //Uint32 Ultimo valore letto
            if (EstraiValore(message, ref index, out uintValue))
                cs.LastReadValue = uintValue;
            else
                LoggerManager.Warn($"ID {idtlt}: Error in extracting Last read value for channel {channel}");

            try
            {
                //Uint32 Timestamp valore minimo
                if (EstraiValore(message, ref index, out uintValue))
                {
                    //E' la trasformazione in DateTime dello Unixtime che viene dall'apparato.
                    //Pertanto è espresso in DeviceTime. Faccio la conversione da TimeZone del device a TimeZone remota.
                    cs.TimeStampMinValue = BaseTime.ConvertDeviceToRemoteTime(EpochLibrary.Unix.ToDateTime(uintValue));
                }
                else
                {
                    LoggerManager.Warn($"ID {idtlt}: Error in extracting timestamp of minValue for channel {channel}");
                    return null;
                }
            }
            catch (Exception)
            {
                LoggerManager.Warn($"ID {idtlt}: Error in extracting timestamp of minValue not present for channel {channel}");
                return null;
            }


            try
            {
                //Uint32 Timestamp valore massimo
                if (EstraiValore(message, ref index, out uintValue))
                {
                    //E' la trasformazione in DateTime dello Unixtime che viene dall'apparato.
                    //Pertanto è espresso in DeviceTime. Faccio la conversione da TimeZone del device a TimeZone remota.
                    cs.TimeStampMaxValue = BaseTime.ConvertDeviceToRemoteTime(EpochLibrary.Unix.ToDateTime(uintValue));
                }
                else
                {
                    LoggerManager.Warn($"ID {idtlt}: Error in extracting timestamp of maxValue for channel {channel}");
                    return null;
                }
            }
            catch (Exception)
            {
                LoggerManager.Warn($"ID {idtlt}: Error in extracting timestamp of maxValue not present for channel {channel}");
                return null;
            }

            return cs;
        }

        public bool ExtractPressureStatisticTimestamp(byte[] message, IStrategyResult sr)
        {
            //Cerco il Pressure Statistic che è stato inviato nel pacchetto precedente.
            //Deve essere l'unico evento che abbia il timestamp a null.
            //Non ce ne può essere più di uno, ma se ce ne fosse più di uno non saprei quale Pressure Statistic completare.
            PressureStatistic[] incompletePressureStats = ((AusyExtraInfo)sr.InternalInfo).pressureStatistics.Where(pd => ((pd.timeStamp == null) && (pd.trigger == null))).ToArray();

            //Quando arriva un pacchetto di pressure statistic timestamp ci deve essere uno ed un solo pressure statistic da completare.
            //Se non c'è nessun pressure statistic da completare non so cosa fare col pacchetto ricevuto.
            //Segnalo l'errore ed esco con false
            if ((incompletePressureStats == null) || (incompletePressureStats.Length == 0))
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Pressure Statistic to be completed with this timestamp not found.");
                return false;
            }

            //Quando arriva un pacchetto di pressure statistic timestamp ci deve essere uno ed un solo Pressure Statistic da completare.
            //Se c'è più di un pressure statistic da completare non so quale deve essere completato.
            //Cosa faccio? Completo il primo? O butto tutto?  Completo il primo!! 
            if (incompletePressureStats.Length > 1)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: {incompletePressureStats.Length} Pressure Statistic found to be completed. The first will be completed.");
            }


            int index = 9;  //SKIP CONNECTION TYPE

            EstraiValore(message, ref index, out uint time);

            //E' la trasformazione in DateTime dello Unixtime che viene dall'apparato.
            //Pertanto è espresso in DeviceTime. Faccio la conversione da TimeZone del device a TimeZone remota.
            incompletePressureStats[0].timeStamp = BaseTime.ConvertDeviceToRemoteTime(EpochLibrary.Unix.ToDateTime(time));
            return true;
        }

        public bool ExtractPressureStatisticTrigger(byte[] message, IStrategyResult sr)
        {
            //Cerco il pressure statistic che è stato completato con il valore ricevuto nel pacchetto precedente.
            //Deve essere l'unico pressure statistic che abbia trigger null.
            //Non ci devono essere pressure statistic senza timestamp. 
            //Nella ricerca metto la condizione che il timestamp sia diverso da null
            PressureStatistic[] incompletePressureStats = ((AusyExtraInfo)sr.InternalInfo).pressureStatistics.Where(pd => ((pd.timeStamp != null) && (pd.trigger == null))).ToArray();

            //Quando arriva un pacchetto di pressure statistic ci deve essere uno ed un solo pressure statistic da completare.
            //Se non c'è nessun pressure statistic da completare non so cosa fare col pacchetto ricevuto.
            //Segnalo l'errore ed esco con false
            if ((incompletePressureStats == null) || (incompletePressureStats.Length == 0))
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Pressure Statistic to be triggered not found");
                return false;
            }

            //Quando arriva un pacchetto di pressure statistic ci deve essere uno ed un solo pressure statistic da completare.
            //Se c'è più di un pressure statistic da completare non so quale deve essere completato.
            //Cosa faccio? Completo il primo? O butto tutto?  Completo il primo!! 
            if (incompletePressureStats.Length > 1)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: {incompletePressureStats.Length} Pressure Statistic found to be triggered. The first will be triggered.");
            }

            incompletePressureStats[0].trigger = new byte[message.Length];
            Array.Copy(message, incompletePressureStats[0].trigger, message.Length);
            return true;
        }

        #endregion Estrazione Pacchetti di Pressure Statistic


        #region Estrazione Pacchetti Eventi

        public bool ExtractEventPacket(byte[] message, IStrategyResult sr)
        {
            int index = 7;
            AusyEvent ausyEvent = new AusyEvent();
            bool res = true;

            res &= EstraiValore(message, ref index, out ausyEvent.EventTimeStamp);
            res &= EstraiValore(message, ref index, out ausyEvent.EventChannel);
            res &= EstraiValore(message, ref index, out ausyEvent.EventCode);

            if (!res)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Error in extracting event message");
                return res;
            }

            DateTime eventTimestampRemote = BaseTime.ConvertDeviceToRemoteTime(EpochLibrary.Unix.ToDateTime(ausyEvent.EventTimeStamp));
            LoggerManager.Debug($"ID {sr.IDTLT}: received event with Event Timestamp:{ausyEvent.EventTimeStamp} (Device) ({eventTimestampRemote} (Remote)), Event Channel:{ausyEvent.EventChannel}, Event Code:{ausyEvent.EventCode}");

            //Verifico che non ci siano già eventi da triggerare.
            //Ammetto la possibilità di triggerare eventi che abbiano EventValue nullo perchè alcuni meter potrebbero
            //non avere l'EventValue, quindi il caso anomalo è se al momento dell'arrivo di un EventPacket ho eventi 
            //che ancora non hanno ricevuto il trigger.
            AusyEvent[] incompleteEvents = ((AusyExtraInfo)sr.InternalInfo).ausyEvents.Where(ae => (ae.EventTrigger == null)).ToArray();
            if ((incompleteEvents != null) && (incompleteEvents.Length > 0))
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: {incompleteEvents.Length} untriggered events already present. Adding a new one.");
            }

            //Aggiungo l'evento che verrà poi completato dai due pacchetti successivi, quello col value e quello col trigger.
            ((AusyExtraInfo)sr.InternalInfo).ausyEvents.Add(ausyEvent);

            return res;
        }

        public bool ExtractEventValuePacket(byte[] message, IStrategyResult sr)
        {
            int index = 7;
            bool res = true;

            res &= EstraiValore(message, ref index, out float EventValueP1);
            res &= EstraiValore(message, ref index, out float EventValueP2);
            res &= EstraiValore(message, ref index, out float EventValuePT1000);

            if (!res)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Error in extracting event value message");
                return res;
            }

            LoggerManager.Debug($"ID {sr.IDTLT}: received Event Value {EventValueP1}/{EventValueP2}/{EventValuePT1000}");


            //Cerco l'evento che è arrivato nel pacchetto precedente.
            //Deve essere l'unico evento che abbia EventValue ed EventTrigger uguali a null.
            //Non ce ne può essere più di uno, ma se ce ne fosse più di uno non saprei quale evento completare.
            AusyEvent[] incompleteEvents = ((AusyExtraInfo)sr.InternalInfo).ausyEvents.Where(ae => (ae.EventValueP1 == null) && (ae.EventTrigger == null)).ToArray();

            //Quando arriva un pacchetto di event value ci deve essere uno ed un solo evento da completare.
            //Se non c'è nessun evento da completare non so cosa fare col pacchetto ricevuto.
            //Segnalo l'errore ed esco con false
            if ((incompleteEvents == null) || (incompleteEvents.Length == 0))
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Event to complete with this event value not found");
                return false;
            }

            //Quando arriva un pacchetto di event value ci deve essere uno ed un solo evento da completare.
            //Se c'è più di un evento da completare non so quale deve essere completato.
            //Cosa faccio? Completo il primo? O butto tutto?  Completo il primo!! 
            if (incompleteEvents.Length > 1)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: {incompleteEvents.Length} events found to be completed. The first will be completed.");
            }

            incompleteEvents[0].EventValueP1 = EventValueP1;
            incompleteEvents[0].EventValueP2 = EventValueP2;
            incompleteEvents[0].EventValuePT1000 = EventValuePT1000;

            DateTime eventTimestampRemote = BaseTime.ConvertDeviceToRemoteTime(EpochLibrary.Unix.ToDateTime(incompleteEvents[0].EventTimeStamp));
            LoggerManager.Debug($"ID {sr.IDTLT}: Added Event Value {EventValueP1}/{EventValueP2}/{EventValuePT1000} to event with Event Timestamp:{incompleteEvents[0].EventTimeStamp} (Device) ({eventTimestampRemote} (Remote)), Event Channel:{incompleteEvents[0].EventChannel}, Event Code:{incompleteEvents[0].EventCode}");

            return true;
        }


        public bool ExtractEventTriggerPacket(byte[] message, IStrategyResult sr)
        {
            int index = 7;
            bool res = true;

            res &= EstraiValore(message, ref index, out uint EventTrigger);

            if (!res)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Error in extracting event trigger message");
                return res;
            }

            LoggerManager.Debug($"ID {sr.IDTLT}: received Event Trigger {EventTrigger}");


            //Cerco l'evento che è stato completato con il valore ricevuto nel pacchetto precedente.
            //Deve essere l'unico evento che abbia EventTrigger null.
            //Prevedo il caso in cui ci siano degli eventi senza EventValue, perchè, mi pare di aver capito che è
            //stato aggiunto successivamente e quindi alcuni apparati potrebbero non mandarlo.
            //Non ce ne può essere più di uno, ma se ce ne fosse più di uno non saprei quale evento completare.
            AusyEvent[] incompleteEvents = ((AusyExtraInfo)sr.InternalInfo).ausyEvents.Where(ae => (ae.EventTrigger == null)).ToArray();

            //Quando arriva un pacchetto di event trigger ci deve essere uno ed un solo evento da completare.
            //Se non c'è nessun evento da completare non so cosa fare col pacchetto ricevuto.
            //Segnalo l'errore ed esco con false
            if ((incompleteEvents == null) || (incompleteEvents.Length == 0))
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: Event to complete with this event trigger not found");
                return false;
            }

            //Quando arriva un pacchetto di event trigger ci deve essere uno ed un solo evento da completare.
            //Se c'è più di un evento da completare non so quale deve essere completato.
            //Cosa faccio? Completo il primo? O butto tutto?  Completo il primo!! 
            if (incompleteEvents.Length > 1)
            {
                LoggerManager.Warn($"ID {sr.IDTLT}: {incompleteEvents.Length} events found to be triggered. The first will be triggered.");
            }

            incompleteEvents[0].EventTrigger = EventTrigger;

            DateTime eventTimestampRemote = BaseTime.ConvertDeviceToRemoteTime(EpochLibrary.Unix.ToDateTime(incompleteEvents[0].EventTimeStamp));
            LoggerManager.Debug($"ID {sr.IDTLT}: Triggered event with Event Timestamp:{incompleteEvents[0].EventTimeStamp} (Device) ({eventTimestampRemote} (Remote)), Event Channel:{incompleteEvents[0].EventChannel}, Event Code:{incompleteEvents[0].EventCode}, Event Value:{incompleteEvents[0].EventValueP1}/{incompleteEvents[0].EventValueP2}/{incompleteEvents[0].EventValuePT1000}");

            return true;
        }

        #endregion Estrazione Pacchetti Eventi


        #endregion Estrazione pacchetti

        #region PostProcess

        public override void ProcessDati(IStrategyResult sr, DeviceParameters dm)
        {
            CheckForSecondChannel(sr);

            LoggerManager.Info($"ID {sr.IDTLT}: Second channel present: {!firstChannelOnly} Channel to be deleted: {channelToBeDeleted}");

            if (channelToBeDeleted != 0)
            {
                //Rimuovo tutti i log del canale da cancellare
                ((AusyExtraInfo)sr.InternalInfo).ausyLogSessions.RemoveAll(ls => ls.logHeader.channel == channelToBeDeleted);

                //Rimuovo tutte le statistiche di pressione del canale da cancellare
                foreach (PressureStatistic ps in ((AusyExtraInfo)sr.InternalInfo).pressureStatistics)
                {
                    ps.channelStatistics.RemoveAll(cs => cs.ChannelNumber == channelToBeDeleted);
                }

                //Rimuovo tutti gli eventi del canale da cancellare
                ((AusyExtraInfo)sr.InternalInfo).ausyEvents.RemoveAll(ae => ae.EventChannel == channelToBeDeleted - 1);
            }

            ExtractLogData(sr);
            //Nella estrazione del dato ho tenuto conto della presenza o meno del secondo canale.
            //Nella email di Alessandro Bettaglio di giovedì 19/05/2022 17:18 si legge:
            //In configurazione con un canale attivo (terminale di rete) è popolato solo il canale 1, con scala in millibar
            //In configurazione con due canali attivi = canale 1 scala in bar, canale 2 scala in millibar.

            //Tuttavia, su Erogasmet, l'apparato 00000537 è un apparato a due canali, ma non rispetta le indicazioni di Ausy.
            //Il Primo canale che dovrebbe essere in Bar emette dei valori che si aggirano intorno ai 25.
            //Il secondo canale è sempre 0. Sembra che abbiano usato un apparato a due canali come se fosse un apparato
            //a singolo canale, ossia mettendo una sonda di pressione Downstream sul primo canale e non mettendo niente
            //sul secondo canale.
            //Per porre rimedio a questo errore di configurazione verifico che i valori del secondo canale siano tutti 0.
            //Se sono tutti a zero considero il meter come un singolo canale, cancello i dati relativi al secondo canale
            //E correggo la etichetta ed i valori del primo canale riportando Pd ed il valore in millibar.
            //Da una chiamata con Arici pare che lo 00000537 sia un XSTEAM

            //Nelle SingleVariableSamples gli Outtype con le statistiche di pressione non passerebbero.
            //Pertanto non sto nemmeno ad estrarle
            //ExtractPressureStatistic(KPDR, sr);

            PostProcessEventi(sr);
            PostProcessAllarmi(sr);
        }

        private void CheckForSecondChannel(IStrategyResult sr)
        {
            //Devo scoprire se il meter ha inviato un solo canale o due.
            //Questo influisce sulla unità di misura del canale. Ed anche sul suo OutType.
            //Nella email di Alessandro Bettaglio di giovedì 19/05/2022 17:18 si legge:
            //In configurazione con un canale attivo (terminale di rete) è popolato solo il canale 1, con scala in millibar
            //In configurazione con due canali attivi = canale 1 scala in bar, canale 2 scala in millibar


            //Per verificare la presenza del secondo canale esamino i dati statistici, i log e gli eventi.
            //Se in una chiamata non ricevo nessun dato che mi consenta di decidere se h uno o due canali
            //allora prendo la decisione sulla base del costruttore.
            //In realtà per tutte le estrazioni potrei basarmi solo sul costruttore, ma il secondo costruttore fu introdotto
            //dopo l'inserimento del riconoscimento automatico del numero di canali, quindi dove posso uso il flag
            //firstChannelOnly, non solo, ma nel caso in cui il numero di costruttori AUSY aumenti la scelta potrebbe essere 
            //complicata. 

            //Durante una chiamata posso ricevere dati statistici, log ed eventi, ma non è detto che riceva tutti e tre questi
            //tipi di dato. potrei riceverli tutti e tre, duesoli, uno solo o nessuno.
            //Esamino i dati ricevuti e sulla base di questi decido sulla presenza di uno o due canali.
            //Se non ho ricevuto nè dati statistici nè log nè eventi allora decido sulla base del costruttore, ma a quel punto
            //poco importa perchè non ho dati da estrarre.

            SecondChannelCheck[] secondChannelChecks = new SecondChannelCheck[3];

            secondChannelChecks[0] = CheckForSecondChannelInStatistics(sr);
            secondChannelChecks[1] = CheckForSecondChannelInLogs(sr);
            secondChannelChecks[2] = CheckForSecondChannelInEvents(sr);

            //Se  non ho ricevuto nè statistiche nè logs nè eventi calcolo il flag firstChannelOnly
            //basandomi sul costruttore.
            //Sperando che vengano introdotti altri costruttori per gli AUSY
            //Altrimenti calcolo firstChannelOnly sulla base dei dati ricevuti

            CheckForSecondChannel(sr.IDTLT, secondChannelChecks);
        }

        private SecondChannelCheck CheckForSecondChannelInStatistics(IStrategyResult sr)
        {
            //foreach (PressureStatistic ps in ((AusyExtraInfo)sr.InternalInfo).pressureStatistics)
            //{
            //    foreach (ChannelStatistics cs in ps.channelStatistics.Where(cs => !cs.IsEmpty()))
            //        cs.dump();
            //}

            //Se durante la chiamata non ho ricevuto nessuna pressure statistic non posso decidere e restituisco null
            //In realtà questo controllo è fatto fuori. Ma lo lascio anche dentro nel caso in cui il codice cambi
            if (((AusyExtraInfo)sr.InternalInfo).pressureStatistics.Count == 0)
            {
                return null;
            }

            //Se ho solo il canale 1 indico che ho un solo canale e che è l'1
            if (((AusyExtraInfo)sr.InternalInfo).pressureStatistics.All(ps => ps.channelStatistics.All(cs => cs.ChannelNumber == 1)))
            {
                return new SecondChannelCheck(SecondChannelCheck.Source.PressureStatistics, true, 1);
            }

            //Se ho solo il canale 2 indico che ho un solo canale e che è il 2
            if (((AusyExtraInfo)sr.InternalInfo).pressureStatistics.All(ps => ps.channelStatistics.All(cs => cs.ChannelNumber == 2)))
            {
                return new SecondChannelCheck(SecondChannelCheck.Source.PressureStatistics, true, 2);
            }

            //Se ho due canali ma sono tutti a zero non posso decidere
            if (((AusyExtraInfo)sr.InternalInfo).pressureStatistics.All(ps => ps.channelStatistics.All(cs => cs.IsEmpty())))
            {
                return null;
            }


            //Se arrivo qui ho ambedue i canali, ma uno dei due potrebbe avere tutti i valori a zero.
            //Verifico che tutte le pressure statistics di canale 1 abbiano tutti i valori a zero
            if (((AusyExtraInfo)sr.InternalInfo).pressureStatistics.All(ps => ps.channelStatistics.Where(cs => cs.ChannelNumber == 1).All(cs => cs.IsEmpty())))
            {
                //Ci sono ambedue i canali ma il canale 1 è a 0
                //Devo cancellare tutti i log del canale 1 perchè sono vuoti
                return new SecondChannelCheck(SecondChannelCheck.Source.PressureStatistics, true, 2, 1);
            }

            //Se arrivo qui ho ambedue i canali, ed il canale 1 non è a zero. Verifico che non sia a zero il canale 2.
            //Verifico che tutte le prossurestatistics di canale 1 abbiano tutti i valori a zero
            if (((AusyExtraInfo)sr.InternalInfo).pressureStatistics.All(ps => ps.channelStatistics.Where(cs => cs.ChannelNumber == 2).All(cs => cs.IsEmpty())))
            {
                //Ci sono ambedue i canali ma il canale 1 è a 0
                //Devo cancellare tutti i log del canale 1 perchè sono vuoti
                return new SecondChannelCheck(SecondChannelCheck.Source.PressureStatistics, true, 1, 2);
            }

            //Resta solo il caso in cui i due canali sono popolati.
            return new SecondChannelCheck(SecondChannelCheck.Source.PressureStatistics, false, 0);
        }

        private SecondChannelCheck CheckForSecondChannelInLogs(IStrategyResult sr)
        {
            //Se durante la chiamata non ho raccolto log non posso decidere
            //In realtà questo controllo è fatto fuori. Ma lo lascio anche dentro nel caso in cui il codice cambi
            if (((AusyExtraInfo)sr.InternalInfo).ausyLogSessions.Count == 0)
            {
                return null;
            }

            //Limito la ricerca ai log di pressione.
            List<AusyLogSession> pressureLogSessions = ((AusyExtraInfo)sr.InternalInfo).ausyLogSessions.Where(ls => (ls.logHeader.channel == 1) || (ls.logHeader.channel == 2)).ToList();

            //Se ho solo il canale 1 indico che ho un solo canale e che è l'1
            if (pressureLogSessions.All(ls => ls.logHeader.channel == 1))
            {
                return new SecondChannelCheck(SecondChannelCheck.Source.Logs, true, 1);
            }

            //Potrei avere un solo canale: il canale 2. Anche in questo caso lo considero come unico canale del device.
            //Le pressioni verranno marcate come pressioni a valle P.
            if (pressureLogSessions.All(ls => ls.logHeader.channel == 2))
            {
                return new SecondChannelCheck(SecondChannelCheck.Source.Logs, true, 2);
            }

            //Se ho ambedue i canali ma ambedue hanno tutti i valori a zero non posso decidere.
            if (pressureLogSessions.All(ls => ls.logBlocks.All(lb => lb.logMeasures.All(f => f == 0))))
            {
                return null;
            }

            //Se arrivo qui ho ambedue i canali, ma uno dei due potrebbe avere tutti i valori a zero.
            //Verifico che tutte le sessioni di log di canale 1 abbiano tutti i log block in cui tutte le misure sono a zero
            if (pressureLogSessions.Where(ls => ls.logHeader.channel == 1).All(ls2 => ls2.logBlocks.All(lb => lb.logMeasures.All(f => f == 0))))
            {
                //Ci sono ambedue i canali ma il canale 1 è a 0
                //Devo cancellare tutti i log del canale 1 perchè sono vuoti
                return new SecondChannelCheck(SecondChannelCheck.Source.Logs, true, 2, 1);
            }

            //Se arrivo qui ho ambedue i canali, ed il canale 1 non è a zero. Verifico che non sia a zero il canale 2.
            //Verifico che tutte le sessioni di log di canale 1 abbiano tutti i log block in cui tutte le misure sono a zero
            if (pressureLogSessions.Where(ls => ls.logHeader.channel == 2).All(ls2 => ls2.logBlocks.All(lb => lb.logMeasures.All(f => f == 0))))
            {
                //Ci sono ambedue i canali ma il canale 2 è a 0
                //Devo cancellare tutti i log del canale 1 perchè sono vuoti
                return new SecondChannelCheck(SecondChannelCheck.Source.Logs, true, 1, 2);
            }

            //Rimane solo il caso in cu si abbiano due canali completamente popolati
            return new SecondChannelCheck(SecondChannelCheck.Source.Logs, false, 0);
        }

        private SecondChannelCheck CheckForSecondChannelInEvents(IStrategyResult sr)
        {
            //Se non ho eventi non posso dire niente
            //In realtà questo controllo è fatto fuori. Ma lo lascio anche dentro nel caso in cui il codice cambi
            if (((AusyExtraInfo)sr.InternalInfo).ausyEvents.Count == 0)
                return null;

            //Tra tutti gli eventi raccolgo solo quelli dei canali di pressione 0 e 1
            List<AusyEvent> ausyPressureEvents = ((AusyExtraInfo)sr.InternalInfo).ausyEvents.Where(ae => (ae.EventChannel == 0) || (ae.EventChannel == 1)).ToList();
            if (ausyPressureEvents.Count == 0)
                return null;

            //Se ho solo gli eventi di canale 1 (Eventchannel = 0) indico che ho un solo canale e che è l'uno
            if (ausyPressureEvents.All(ae => ae.EventChannel == 0))
                return new SecondChannelCheck(SecondChannelCheck.Source.Events, true, 1);

            //Se ho solo gli eventi di canale 2 (Eventchannel = 1) indico che ho un solo canale e che è l'uno
            if (ausyPressureEvents.All(ae => ae.EventChannel == 1))
                return new SecondChannelCheck(SecondChannelCheck.Source.Events, true, 2);

            //Rimane il caso in cui abbia eventi relativi ai due canali
            return new SecondChannelCheck(SecondChannelCheck.Source.Events, false, 0);
        }


        private void CheckForSecondChannel(string idtlt, SecondChannelCheck[] checks)
        {
            string summary = string.Join(", ", checks.Select(t => $"checks[{t}]: {t?.source.ToString() ?? "NULL"}"));
            LoggerManager.Info($"ID {idtlt}: {summary}");

            SecondChannelCheck[] nonNullChecks = checks.Where(c => c != null).ToArray();

            if (nonNullChecks.Length == 0)
            {
                ////Se non c'è niente allora non posso decidere, ma poco importa, perchè
                ////non ho dati da correggere. Restituisco false.
                //LoggerManager.Info($"ID {idtlt}: OneChannelOnly: false");
                //channelToBeDeleted = 0;
                //firstChannelOnly = false;
                //return;

                ////Se non c'è niente decido sulla base del costruttore
                channelToBeDeleted = 0;
                firstChannelOnly = DeviceCost == Costruttore.AUSY_XLEAF_1CH;
                return;
            }

            //Per i check non nulli deve combaciare tutto: OneChannelOnly deve essere a true per tutti
            //e tutti devono aver trovato lo stesso canale.
            //Per il canale da eliminare non posso fare lo stesso controllo perchè nel check degli eventi è
            //sempre 0 quindi devo escluderlo dal controllo.
            if (nonNullChecks.All(c => ((c.oneChannelOnly) && (c.foundChannel == nonNullChecks[0].foundChannel))))
            {
                firstChannelOnly = true;
                LoggerManager.Info($"ID {idtlt}: OneChannelOnly: true");

                //Se mi baso solo sugli eventi non posso capire se c'è un canale da cancellare
                if ((nonNullChecks.Length == 1) && (nonNullChecks[0].source == SecondChannelCheck.Source.Events))
                {
                    channelToBeDeleted = 0;
                    return;
                }

                //Se oltre agli eventi ho anche altro devo verificare che anche il canale da cancellare combaci.
                //Se non combacia dichiaro di avere due canali
                SecondChannelCheck[] checksForChanneltoBeDeleted = nonNullChecks.Where(c => c.source != SecondChannelCheck.Source.Events).ToArray();
                if (checksForChanneltoBeDeleted.Select(c => c.channelToBeDeleted).Distinct().Count() == 1)
                {
                    channelToBeDeleted = checksForChanneltoBeDeleted[0].channelToBeDeleted;
                    return;
                }
            }

            //Rimane solo il caso in cui ci sono due canali
            LoggerManager.Info($"ID {idtlt}: OneChannelOnly: false");
            channelToBeDeleted = 0;
            firstChannelOnly = false;
        }


        #region PostProcess Log

        private bool ExtractLogData(IStrategyResult sr)
        {
            foreach (AusyLogSession ls in ((AusyExtraInfo)sr.InternalInfo).ausyLogSessions)
            {
                ExtractLogSession(ls, sr);
            }
            return true;
        }

        private bool ExtractLogSession(AusyLogSession ls, IStrategyResult sr)
        {
            if (LogSessionChannels.All(c => c != ls.logHeader.channel))
            {
                LoggerManager.Warn($"ID {sr.IDTLT} Found log session {ls.logHeader.sessionId} for unknown channel {ls.logHeader.channel}. Skip Extraction.");
                return false;
            }

            //E' brutto fare un metodo dedicato alla estrazione di un canale,
            //ma in questo modo il test sul canale viene fatto una volta sola fuori
            if (ls.logHeader.channel == 1)
                ExtractLogSessionForChannel1(ls, sr);

            if (ls.logHeader.channel == 2)
                ExtractLogSessionForChannel2(ls, sr);

            return true;
        }

        private bool ExtractLogSessionForChannel1(AusyLogSession ls, IStrategyResult sr)
        {
            foreach (AusyLogBlock lb in ls.logBlocks)
            {
                if (lb.logMeasures == null)
                {
                    LoggerManager.Warn($"ID {sr.IDTLT} Missing measures for log session {ls.logHeader.sessionId} log block {lb.logBlockNumber} for channel 1. Skip insertion.");
                    continue;
                }

                if (lb.logTimestamps == null)
                {
                    LoggerManager.Warn($"ID {sr.IDTLT} Missing timestamps for log session {ls.logHeader.sessionId} log block {lb.logBlockNumber} for channel 1. Skip insertion.");
                    continue;
                }

                if (lb.logMeasures.Length != lb.logTimestamps.Length)
                {
                    LoggerManager.Warn($"ID {sr.IDTLT} Number of Samples {lb.logMeasures.Length} different from number of timestamps {lb.logTimestamps.Length} for log session {ls.logHeader.sessionId} log block {lb.logBlockNumber} for channel 1. Skip insertion.");
                    continue;
                }

                for (int i = 0; i < lb.logTimestamps.Length; i++)
                {

                    //Alcune volte è capitato che la parte di trama che codifica il timestamp sia composta da soli zeri.
                    //Questo genera delle SingleSample che hanno timestamp 01/01/1970.
                    //Per evitare di inserire queste SingleSample derivanti da log malformati o vuoti inserisco solo le
                    //SingleSample per quei campioni che hanno timestamp superiore all'01/01/2000.
                    if (lb.logTimestamps[i] < TimestampLowerLimit)
                    {
                        LoggerManager.Warn($"ID {sr.IDTLT} log session {ls.logHeader.sessionId} for channel 1. Skip insertion of sample with old timestamp {lb.logTimestamps[i]}.");
                        continue;
                    }

                    //E' brutto fare un metodo dedicato alla estrazione di un canale,
                    //ma in questo modo il test sul canale viene fatto una volta sola fuori
                    InsertSingleSamplesForChannel1(sr, lb, i);
                }
            }
            return true;
        }

        private bool ExtractLogSessionForChannel2(AusyLogSession ls, IStrategyResult sr)
        {
            foreach (AusyLogBlock lb in ls.logBlocks)
            {
                if (lb.logMeasures == null)
                {
                    LoggerManager.Warn($"ID {sr.IDTLT} Missing measures for log session {ls.logHeader.sessionId} log block {lb.logBlockNumber} for channel 2. Skip insertion.");
                    continue;
                }

                if (lb.logTimestamps == null)
                {
                    LoggerManager.Warn($"ID {sr.IDTLT} Missing timestamps for log session {ls.logHeader.sessionId} log block {lb.logBlockNumber} for channel 2. Skip insertion.");
                    continue;
                }

                if (lb.logMeasures.Length != lb.logTimestamps.Length)
                {
                    LoggerManager.Warn($"ID {sr.IDTLT} Number of Samples {lb.logMeasures.Length} different from number of timestamps {lb.logTimestamps.Length} for log session {ls.logHeader.sessionId} log block {lb.logBlockNumber} for channel 2. Skip insertion.");
                    continue;
                }

                for (int i = 0; i < lb.logTimestamps.Length; i++)
                {
                    //Alcune volte è capitato che la parte di trama che codifica il timestamp sia composta da soli zeri.
                    //Questo genera dei SingleSample che hanno timestamp 01/01/1970.
                    //Per evitare di inserire i SingleSample derivanti da log malformati o vuoti inserisco solo i SingleSample
                    //per quei campioni che hanno timestamp superiore all'01/01/2000.
                    if (lb.logTimestamps[i] < TimestampLowerLimit)
                    {
                        LoggerManager.Warn($"ID {sr.IDTLT} log session {ls.logHeader.sessionId} for channel 2. Skip insertion of sample with old timestamp {lb.logTimestamps[i]}.");
                        continue;
                    }

                    //E' brutto fare un metodo dedicato alla estrazione di un canale,
                    //ma in questo modo il test sul canale viene fatto una volta sola fuori
                    InsertSingleSamplesForChannel2(sr, lb, i);
                }
            }
            return true;
        }

        private void InsertSingleSamplesForChannel1(IStrategyResult sr, AusyLogBlock lb, int index)
        {
            //Nella email di Alessandro Bettaglio di giovedì 19/05/2022 17:18 si legge:
            //In configurazione con un canale attivo (terminale di rete) è popolato solo il canale 1, con scala in millibar
            //In configurazione con due canali attivi = canale 1 scala in bar, canale 2 scala in millibar.
            //Questo influisce sulla unità di misura del canale. Ed anche sul suo OutType.
            //Quando è configurato un solo canale l'OutType del canale 1 è "P". Le misure sono in millibar e devono essere
            //convertite in bar.
            //Quando sono configurati due canali l'OutType del canale 1 è "Pu". Le misure sono in bar e non devono essere convertite.


            //Quando è configurato un solo canale
            // * l'OutType del canale 1 è "P".
            // * Le misure sono in millibar e devono essere convertite in bar.
            //Quando sono configurati due canali
            // * l'OutType del canale 1 è "Pu".
            // * Le misure sono in bar e non devono essere convertite.

            OutType outType;
            double? value;
            if (firstChannelOnly)
            {
                outType = OutType.P;
                value = ((double)lb.logMeasures[index]) / 1000;
            }
            else
            {
                outType = OutType.Pu;
                value = ((double)lb.logMeasures[index]);
            }

            sr.SamplesList.Add(new SingleSample()
            {
                TimeStamp = lb.logTimestamps[index],
                PhysicalQuantity = outType,
                Value = value
            });
        }

        private void InsertSingleSamplesForChannel2(IStrategyResult sr, AusyLogBlock lb, int index)
        {
            //Nella email di Alessandro Bettaglio di giovedì 19/05/2022 17:18 si legge:
            //In configurazione con un canale attivo (terminale di rete) è popolato solo il canale 1, con scala in millibar
            //In configurazione con due canali attivi = canale 1 scala in bar, canale 2 scala in millibar.
            //Pertanto il secondo canale, se è presente, è sempre in millibar.
            //Per riportarla in bar divido per 1000.

            sr.SamplesList.Add(new SingleSample()
            {
                TimeStamp = lb.logTimestamps[index],
                PhysicalQuantity = OutType.P,
                Value = ((double)lb.logMeasures[index]) / 1000
            });

        }


        #endregion PostProcess Log

        #region PostProcess Eventi

        //Nella codifica degli eventi invece i canali partono da 0
        //0 P1 Canale pressione 1
        //1 P2 Canale pressione 2
        //2 Pt1000 Canale temperatura
        //3 HF 1 Ingresso DIN-D1(HF 1)
        //4 HF 2 Ingresso DIN-D2(HF 2)
        //5 LF 1 Ingresso DIN-N1(HW<C00)
        //6 LF 2 Ingresso DIN-N2(HW<C00)
        //7 LF 3 Ingresso DIN-D1
        //8 LF 4 Ingresso DIN-D2

        private bool PostProcessEventi(IStrategyResult sr)
        {
            foreach (AusyEvent ae in ((AusyExtraInfo)sr.InternalInfo).ausyEvents)
            {
                if (ae.EventChannel > 8)
                {
                    LoggerManager.Warn($"ID {sr.IDTLT} received unexpected event on Channel: {ae.EventChannel} Code: {ae.EventCode}");
                    continue;
                }

                bool extracted;
                //Evento generato da un ingresso digitale 3, 4, 5, 6, 7, 8
                if (ae.EventChannel >= 3)
                    extracted = CreateDinStatusChangeFromAusyEvent(ae, sr);
                else  //Restano gli eventi 0, 1, 2 che sono eventi di ingresso analogico
                    extracted = CreateMeterEventFromAusyEvent(ae, sr);

                if (!extracted)
                    LoggerManager.Error($"ID {sr.IDTLT}: Error reading ausy event. Channel: {ae.EventChannel} Code: {ae.EventCode}");
            }
            return true;
        }

        #region Estrazione di MeterEvent dagli AusyEvents

        private bool CreateMeterEventFromAusyEvent(AusyEvent ae, IStrategyResult sr)
        {
            ushort? dictionaryKey = GetDictionaryKey(sr.IDTLT, ae.EventChannel, ae.EventCode);
            EgId.EInfoBase ausyEvent = GetAnalogInputEgid(dictionaryKey);
            if (ausyEvent == null)
            {
                LoggerManager.Error($"ID {sr.IDTLT}: received unknown event Channel: {ae.EventChannel} Code: {ae.EventCode}");
                return false;
            }

            //Considero la dictionaryKey come codice evento. Il codice evento proprietario può valere
            //0,1,2,3,4 e non sarebbe distinguibile per le pressioni upstream e downstream
            string hexEvento = dictionaryKey.Value.ToString("X4");
            string[] infoAggiuntive = GetInfoAggiuntive(ae);

            MeterEvent me = new MeterEvent
            {
                DataEvento = BaseTime.ConvertDeviceToRemoteTime(EpochLibrary.Unix.ToDateTime(ae.EventTimeStamp)),
                ProgressivoEvento = ae.EventTimeStamp,
                HexEvento = hexEvento,
                Descrizione = ausyEvent.description,
                InfoAggiuntive1 = infoAggiuntive[0],
                InfoAggiuntive2 = infoAggiuntive[1],
                GlobalID = ausyEvent.globalID,
                InizioFine = ausyEvent.fase,
                SourceQueue = (int)LogSource.standard
            };

            sr.Events.Add(me);
            return true;
        }

        public ushort? GetDictionaryKey(string idtlt, ushort eventChannel, uint eventCode)
        {
            //Gli eventi di ordine siperiore sono digitali e gestiti altrove, non devono arrivare qui!
            //Non sarebbe melio lanciare eccezione?
            if (eventChannel > 2)
                return null;
            //throw new ArgumentOutOfRangeException("eventChannel");

            //Nella trama i canali partono da 0.
            //Evento generato da un canale analogico 0, 1, 2

            //Per come ho definito il dizionario la chiave è costituita da un ushort così formato:
            //Nella parte alta c'è il canale e nella parte bassa il codice di evento.
            //Gli eventi di pressione Downstream sono mappati con chiavi di secondo canale (canale = 1), ossia
            //0x0100, 0x0101, 0x0102, 0x0103, 0x0104.

            //Qui possono arrivare solo eventi da canali analogici: ossia canale 0, 1, 2.
            //*) Se arriva un evento di canale 2 non devo modificare la dictionaryKey perchè è un evento del canale di temperatura.
            //*) Se il flag firstChannelOnly è true ed arriva un evento di canale 1 questo mi spiazza perchè non dovrebbe esserci.
            //   emetto un log ma non butto via l'evento.
            //*) Se il flag firstChannelOnly è true ed arriva un evento di canale 0 è un evento relativo al canale di pressione
            //   Downstream, ma nel dizionario gli eventi di pressione downstream sono mappati con il byte alto della dictionaryKey
            //   messo ad uno, quindi devo ricalcolare la dictionaryKey mettendo 1 nella parte alta.

            ushort result = (ushort)((eventChannel << 8) + (ushort)eventCode);

            if (firstChannelOnly)
            {
                //Se il flag firstChannelOnly è true ed arriva un evento di canale 1 questo mi spiazza perchè non dovrebbe esserci.
                //emetto un log ma non butto via l'evento.
                if (eventChannel == 1)
                    LoggerManager.Error($"ID {idtlt} - Only one channel is supposed to be present. Received unexpected event on Channel:{eventChannel} Code:{eventCode}");

                //Se firstChannelOnly è true e l'eventChannel è 0 devo ricalcolare la dictionaryKey per farla puntare alle entry
                //del dizionario relative alla pressione a valle.  
                if (eventChannel == 0)
                    result = (ushort)((1 << 8) + (ushort)eventCode);
            }
            return result;
        }
        public EgId.EInfoBase GetAnalogInputEgid(ushort? dictionaryKey)
        {
            return (dictionaryKey.HasValue && AusyAnalogEventCodes.TryGetValue(dictionaryKey.Value, out EgId.EInfoBase ausyEvent)) ? ausyEvent : null;
        }


        //public EgId.EInfoBase GetEventID(string idtlt, ushort eventChannel, uint eventCode, out ushort dictionaryKey)
        //{
        //    //Evento generato da un canale analogico 0, 1, 2
        //    //La dictionaryKey deve essere passata in ref perchè potrebbe essere modificata all'interno del metodo 
        //    if (eventChannel <= 2)
        //        return GetEventIDForAnalogInput(idtlt, eventChannel, eventCode, out dictionaryKey);

        //    //Se il canale va da 3 a 8 è un evento derivante da in ingresso digitale,
        //    //ma gli ingressi digitali sono gestiti altrove

        //    dictionaryKey = 0;
        //    return null;
        //}

        //public EgId.EInfoBase GetEventIDForAnalogInput(string idtlt, ushort eventChannel, uint eventCode, out ushort dictionaryKey)
        //{
        //    //Nella trama i canali partono da 0.
        //    //if (!IsAValidChannelForEvent(eventChannel))
        //    //{
        //    //    LoggerManager.Warn($"ID {idtlt} received unexpected event on Channel: {eventChannel} Code: {eventCode}");
        //    //    return null;
        //    //}


        //    //Per come ho definito il dizionario la chiave è costituita da un ushort così formato:
        //    //Nella parte alta c'è il canale e nella parte bassa il codice di evento.
        //    //Gli eventi di pressione Downstream sono mappati con chiavi di secondo canale (canale = 1), ossia
        //    //0x0100, 0x0101, 0x0102, 0x0103, 0x0104.

        //    //Qui possono arrivare solo eventi da canali analogici: ossia canale 0, 1, 2.
        //    //*) Se arriva un evento di canale 2 non devo modificare la dictionaryKey perchè è un evento del canale di temperatura.
        //    //*) Se il flag firstChannelOnly è true ed arriva un evento di canale 1 questo mi spiazza perchè non dovrebbe esserci.
        //    //   emetto un log ma non butto via l'evento.
        //    //*) Se il flag firstChannelOnly è true ed arriva un evento di canale 0 è un evento relativo al canale di pressione
        //    //   Downstream, ma nel dizionario gli eventi di pressione downstream sono mappati con il byte alto della dictionaryKey
        //    //   messo ad uno, quindi devo ricalcolare la dictionaryKey mettendo 1 nella parte alta.

        //    dictionaryKey = (ushort)((eventChannel << 8) + (ushort)eventCode);

        //    if (firstChannelOnly)
        //    {
        //        //Se il flag firstChannelOnly è true ed arriva un evento di canale 1 questo mi spiazza perchè non dovrebbe esserci.
        //        //emetto un log ma non butto via l'evento.
        //        if (eventChannel == 1)
        //            LoggerManager.Error($"ID {idtlt} - Only one channel is supposed to be present. Received unexpected event on Channel:{eventChannel} Code:{eventCode}");

        //        //Se firstChannelOnly è true e l'eventChannel è 0 devo ricalcolare la dictionaryKey per farla puntare alle entry
        //        //del dizionario relative alla pressione a valle.  
        //        if (eventChannel == 0)
        //            dictionaryKey = (ushort)((1 << 8) + (ushort)eventCode);
        //    }

        //    if (!AusyAnalogEventCodes.TryGetValue(dictionaryKey, out EgId.EInfoBase ausyEvent))
        //        return null;
        //    return ausyEvent;
        //}

        private string[] GetInfoAggiuntive(AusyEvent ae)
        {
            string[] infoAggiuntive = new string[] { string.Empty, string.Empty };
            if (ae.EventChannel <= 2)
            {
                infoAggiuntive[0] = $"P1:{ae.EventValueP1} P2:{ae.EventValueP2} PT1000:{ae.EventValuePT1000}";
            }
            //Se il canale va da 3 a 8 è un evento derivante da in ingresso digitale,
            //ma gli ingressi digitali sono gestiti altrove
            return infoAggiuntive;
        }

        #endregion Estrazione di MeterEvent dagli AusyEvents


        private bool CreateDinStatusChangeFromAusyEvent(AusyEvent ae, IStrategyResult sr)
        {

            //I canali degli ingressi digitali di Ausy vanno dal 3 all'8 ma per omogeneità 
            //Con gli altri ingressi digitali devo rinumerarli dall'1 al 6
            int diNumber = ae.EventChannel - 2;

            //Nella specifica di Ausy si dice che:
            //Evento 5 Attivazione contatto (fronte di discesa)
            //Evento 6 Attivazione contatto (fronte di salita)
            //Dove con "fronte in salita" si intende il passaggio dell'ingresso digitale dallo stato normale allo stato segnalato
            //e con "fronte in discesa" si intende il passaggio dell'ingresso digitale dalla stato segnalato allo stato normale.
            //La dicitura "fronte in salita" e "fronte in discesa" può essere fuorviante perchè viene spontaneo associarla alle
            //forme d'onda della tensione dell'ingresso digitale. In questo caso non è così. Le forme d'onda effettive dell'ingresso
            //digitale variano a seconda del fatto che l'ingresso sia NO o NC, qui si fa riferimento alla variazione di stato logico.
            //Da una telefonata con Mirko di Ausy è venuta fuori la seguente tabella

            //Tipo di ingresso          | SALITA (Attivazione) | DISCESA (Disattivazione) 
            //-----------------------------------------------------------------------------
            // Normalmente aperto (NO)  |  da APERTO a MASSA   |  da MASSA ad APERTO
            //-----------------------------------------------------------------------------
            // Normalmente chiuso (NC)  |  da MASSA ad APERTO  |  da APERTO a MASSA  
            //-----------------------------------------------------------------------------

            //Codice 5 => Discesa: Ritorno allo stato normale => false
            //Codice 6 => Salita: Attivazione delingresso digitale => true;  
            DinLogicalStatus dinLogicalStatus = DinLogicalStatus.None;
            switch (ae.EventCode)
            {
                case 5:
                    dinLogicalStatus = DinLogicalStatus.Normal;
                    break;

                case 6:
                    dinLogicalStatus = DinLogicalStatus.Active;
                    break;

                default:
                    LoggerManager.Warn($"ID {sr.IDTLT}: Invalid event code {ae.EventCode} for digital input event on channel {ae.EventChannel}");
                    return false;
            }

            DateTime timeStamp = BaseTime.ConvertDeviceToRemoteTime(EpochLibrary.Unix.ToDateTime(ae.EventTimeStamp));

            sr.DinStatusInfos.Add(new DinStatusInfo()
            {
                Timestamp = timeStamp,
                ProgressivoDin = ae.EventTimeStamp,
                DinNumber = diNumber,
                LogicalStatus = dinLogicalStatus
            });
            return true;
        }


        #endregion PostProcess Eventi


        #region PostProcess Allarmi
        private bool PostProcessAllarmi(IStrategyResult sr)
        {
            foreach (AusyAlarm aa in ((AusyExtraInfo)sr.InternalInfo).ausyAlarms)
            {
                EgId.EInfoBase ausyAlarmEvent = GetEventIDForAlarms(sr.IDTLT, aa.AlarmCode);
                if (ausyAlarmEvent == null)
                {
                    LoggerManager.Error($"ID {sr.IDTLT}: received unknown alarm Code: {aa.AlarmCode}");
                    continue;
                }

                MeterEvent me = new MeterEvent
                {
                    DataEvento = BaseTime.ConvertDeviceToRemoteTime(EpochLibrary.Unix.ToDateTime(aa.AlarmTimeStamp)),
                    ProgressivoEvento = aa.AlarmTimeStamp,
                    HexEvento = aa.AlarmCode.ToString("X8"),
                    Descrizione = ausyAlarmEvent.description,
                    GlobalID = ausyAlarmEvent.globalID,
                    InizioFine = ausyAlarmEvent.fase,
                    SourceQueue = (int)LogSource.standard
                };

                sr.Events.Add(me);
            }

            return true;
        }

        private EgId.EInfoBase GetEventIDForAlarms(string idtlt, uint alarmCode)
        {
            if (!AusyAlarmCodes.TryGetValue(alarmCode, out EgId.EInfoBase ausyAlarmEvent))
                return null;
            return ausyAlarmEvent;
        }

        #endregion PostProcess Allarmi


        #endregion PostProcess

        #region estrazione valori

        /// <summary>
        /// Estrazione valore da buffer a partire dall'offset specificato
        /// </summary>
        /// <param name="buffer">Buffer  di dati da estrarre</param>
        /// <param name="iOffset">Offset da cui cominciare l'estrazione</param>
        /// <param name="usResult">Variabile di ritorno che specifica anche il tipo di estrazione</param>
        /// <returns>Nuovo offset dopo l'estrazione</returns>
        private static int EstraiValore(byte[] buffer, int iOffset, out short sResult)
        {
            if (buffer == null || buffer.Length < iOffset + 2)
            {
                sResult = 0;
                return iOffset;
            }
            sResult = buffer[iOffset++];
            sResult = (short)((sResult << 8) + buffer[iOffset++]);
            return iOffset;
        }

        //public static bool EstraiValore(byte[] buffer, ref int iOffset, out Int16 sResult)
        //{
        //    int offset = EstraiValore(buffer, iOffset, out sResult);
        //    if (offset == iOffset)
        //        return false;
        //    iOffset = offset;
        //    return true;
        //}

        public static bool EstraiValore(byte[] buffer, ref int iOffset, int length, out string sResult)
        {
            //In modbus un registro e' sempre formato da due byte quindi stringhe dispari 
            //occupano un byte in piu della loro lunghezza
            //anche l'ultimo registro va swappato.

            length = length + (length % 2);
            if (buffer == null || buffer.Length < iOffset + length)
            {
                sResult = null;
                return false;
            }

            int start_string = iOffset;

            byte[] string_bytes = new byte[length];

            for (int i = 0; i < length; i += 2)
            {
                string_bytes[i] = buffer[start_string + i + 1];
                string_bytes[i + 1] = buffer[start_string + i];

                iOffset += 2;
            }

            sResult = StringByteHelper.ConvertHexToAscii(StringByteHelper.ByteArrayToString(string_bytes));

            return true;

        }

        //Questi metodi sono duplicati da FIO-ECUDataManager.

        /// <summary>
        /// Estrazione valore da buffer a partire dall'offset specificato
        /// </summary>
        /// <param name="buffer">Buffer  di dati da estrarre</param>
        /// <param name="iOffset">Offset da cui cominciare l'estrazione</param>
        /// <param name="usResult">Variabile di ritorno che specifica anche il tipo di estrazione</param>
        /// <returns>Nuovo offset dopo l'estrazione</returns>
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

        //Attenzione!! Quest metodo fa lo swap delle word che compongono il registro
        public static int EstraiValore(byte[] buffer, int iOffset, out uint uiResult)
        {
            if (buffer == null || buffer.Length < iOffset + 4)
            {
                uiResult = 0;
                return iOffset;
            }
            uiResult = ((uint)buffer[iOffset++]) << 8;
            uiResult = uiResult + ((uint)buffer[iOffset++]);
            uiResult = uiResult + (((uint)buffer[iOffset++]) << 24);
            uiResult = uiResult + (((uint)buffer[iOffset++]) << 16);
            return iOffset;
        }

        //public static int EstraiValore(byte[] buffer, int iOffset, out float fResult)
        //{
        //    if (buffer == null || buffer.Length < iOffset + 4)
        //    {
        //        fResult = 0;
        //        return iOffset;
        //    }
        //    fResult = ((uint)buffer[iOffset++]) << 8;
        //    fResult = fResult + ((uint)buffer[iOffset++]);
        //    fResult = fResult + (((uint)buffer[iOffset++]) << 24);
        //    fResult = fResult + (((uint)buffer[iOffset++]) << 16);
        //    return iOffset;
        //}

        public static int EstraiValore(byte[] buffer, int iOffset, out float fResult)
        {
            if (buffer == null || buffer.Length < iOffset + 4)
            {
                fResult = 0;
                return iOffset;
            }
            byte[] swapped = new byte[4];
            swapped[1] = buffer[iOffset++];
            swapped[0] = buffer[iOffset++];
            swapped[3] = buffer[iOffset++];
            swapped[2] = buffer[iOffset++];
            fResult = BitConverter.ToSingle(swapped, 0);
            return iOffset;
        }


        public static bool EstraiValore(byte[] buffer, ref int iOffset, out UInt16 usResult)
        {
            int offset = EstraiValore(buffer, iOffset, out usResult);
            if (offset == iOffset)
                return false;
            iOffset = offset;
            return true;
        }

        public static bool EstraiValore(byte[] buffer, ref int iOffset, out UInt32 uResult)
        {
            int offset = EstraiValore(buffer, iOffset, out uResult);
            if (offset == iOffset)
                return false;
            iOffset = offset;
            return true;
        }

        public static bool EstraiValore(byte[] buffer, ref int iOffset, out float fResult)
        {
            int offset = EstraiValore(buffer, iOffset, out fResult);
            if (offset == iOffset)
                return false;
            iOffset = offset;
            return true;
        }

        #endregion estrazione valori

        #region scrittura valori

        #region scrittura uint

        /// <summary>
        /// Funzione d'aiuto per lo swap dei byte di ogni modbus word
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static byte[] UintToModbusWords(uint num)
        {
            byte[] input = BitConverter.GetBytes(num);

            for (int i = 0; i < input.Length; i += 2)
            {
                byte tmp = input[i];
                input[i] = input[i + 1];
                input[i + 1] = tmp;
            }
            return input;
        }

        public static bool WriteValue(byte[] buffer, ref int iOffset, uint uiValue)
        {
            int offset = WriteValue(buffer, iOffset, uiValue);
            if (offset == iOffset)
                return false;
            iOffset = offset;
            return true;
        }

        private static int WriteValue(byte[] buffer, int iOffset, uint uiValue)
        {
            if (!(buffer == null || buffer.Length < iOffset + 4))
            {
                buffer[iOffset++] = (byte)(uiValue >> 8);
                buffer[iOffset++] = (byte)uiValue;
                buffer[iOffset++] = (byte)(uiValue >> 24);
                buffer[iOffset++] = (byte)(uiValue >> 16);
            }

            return iOffset;
        }

        #endregion scrittura uint

        #region scrittura ushort

        public static bool WriteValue(byte[] buffer, ref int iOffset, ushort usValue)
        {
            int offset = WriteValue(buffer, iOffset, usValue);
            if (offset == iOffset)
                return false;
            iOffset = offset;
            return true;
        }

        public static int WriteValue(byte[] buffer, int iOffset, ushort usValue)
        {
            if (!(buffer == null || buffer.Length < iOffset + 2))
            {
                buffer[iOffset++] = (byte)(usValue >> 8);
                buffer[iOffset++] = (byte)(usValue);
            }

            return iOffset;
        }

        #endregion scrittura ushort

        #region scrittura float

        public static bool WriteValue(byte[] buffer, ref int iOffset, float fValue)
        {
            int offset = WriteValue(buffer, iOffset, fValue);
            if (offset == iOffset)
                return false;
            iOffset = offset;
            return true;
        }

        public static int WriteValue(byte[] buffer, int iOffset, float fValue)
        {
            if (!(buffer == null || buffer.Length < iOffset + 4))
            {
                byte[] array = BitConverter.GetBytes(fValue);
                buffer[iOffset++] = array[1];
                buffer[iOffset++] = array[0];
                buffer[iOffset++] = array[3];
                buffer[iOffset++] = array[2];

            }

            return iOffset;
        }


        #endregion scrittura float

        #region scrittura stringa

        public static bool WriteValue(byte[] buffer, ref int iOffset, string sValue)
        {
            int offset = WriteValue(buffer, iOffset, sValue);
            if (offset == iOffset)
                return false;
            iOffset = offset;
            return true;
        }

        public static int WriteValue(byte[] buffer, int iOffset, string sValue)
        {
            byte[] bytearray = Encoding.ASCII.GetBytes(sValue);

            if (bytearray.Length % 2 == 1) bytearray = bytearray.Append((byte)0).ToArray();

            if (!(buffer == null || buffer.Length < iOffset + bytearray.Length))
            {
                for (int i = 0; i < bytearray.Length; i += 2)
                {
                    byte tmp = bytearray[i];
                    bytearray[i] = bytearray[i + 1];
                    bytearray[i + 1] = tmp;
                }

                for (int i = 0; i < bytearray.Length; i++)
                {
                    buffer[iOffset++] = bytearray[i];
                }
            }

            return iOffset;
        }

        #endregion scrittura stringa


        #endregion scrittura valori

    }

    public class SecondChannelCheck
    {
        public readonly Source source;
        public readonly bool oneChannelOnly;
        public readonly uint foundChannel;
        public readonly uint channelToBeDeleted;


        public SecondChannelCheck(Source source, bool oneChannelOnly, uint foundChannel, uint channeltoBeDeleted = 0)
        {
            this.source = source;
            this.oneChannelOnly = oneChannelOnly;
            this.foundChannel = foundChannel;
            this.channelToBeDeleted = channeltoBeDeleted;
        }

        public enum Source
        {
            PressureStatistics,
            Logs,
            Events
        }
    }
}
