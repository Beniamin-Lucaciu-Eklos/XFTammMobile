using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public abstract class Packet_DataManager : MeasureStorageDataManager
    {
        protected Packet_DataManager(TimeZoneHelper.Zone zone, bool? dstEnabled, TimeSpan ofg)
            : base(ofg, zone, dstEnabled)
        { }

        protected Packet_DataManager()
        {
            //Il baseTime deve essere inizializzato altrove altrimenti usare l'altro costruttore
        }

        /// <summary>
        /// Estrazione lettura 
        /// </summary>
        /// <param name="buffer">payload ricevuto</param>
        /// <returns></returns>
        public abstract List<MeterReading> ExtractReadings(byte[] buffer, DateTime UTCofRX);

        /// <summary>
        /// Estrazione delle letture dal pacchetto ed inserimento in IStrategyResult
        /// </summary>
        /// <param name="dataMessage">Pacchetto ricevuto</param>
        /// <param name="sr">IStrategyResult da riempire</param>
        /// <returns>TRUE se almeno una lettura è estata effettuata</returns>
        public virtual bool ExtractReadings(PushMessage dataMessage, IStrategyResult sr)
        {
            List<MeterReading> lstMR = ExtractReadings(dataMessage.Payload, dataMessage.UtcTimestamp);
            if (lstMR == null)
            {
                LoggerManager.Warn($"Id {sr.IDTLT} - No readings extracted");
            }
            else
            {
                foreach (MeterReading mr in lstMR)
                {
                    if (mr != null)
                    {
                        StoreMeasure(mr.Timestamp, mr.PhysicalQuantity, mr.Value.Value, mr.Check, mr.TariffId, sr.CommunicationStartTime);
                        sr.Readings.Add(mr);
                        LoggerManager.Debug($"Id {sr.IDTLT} - Added {mr.Check} measure of {mr.Value ?? -1} for {mr.Timestamp}");
                    }
                    else
                    {
                        LoggerManager.Warn($"Id {sr.IDTLT} - Found invalid measure to decode");
                    }
                }
            }
            return sr.Readings.Any();
        }

        /// <summary>
        /// Estrazione Trace 
        /// </summary>
        /// <param name="buffer">payload ricevuto</param>
        /// <returns></returns>
        public virtual bool ExtractTrace(PushMessage dataMessage, IStrategyResult sr)
        {
            return true;
        }

        /// <summary>
        /// Estrazione Eventi 
        /// </summary>
        /// <param name="buffer">payload ricevuto</param>
        /// <returns></returns>
        public virtual bool ExtractEvents(PushMessage dataMessage, IStrategyResult sr)
        {
            return true;
        }

        /// <summary>
        /// Estrazione Diagnostica 
        /// </summary>
        /// <param name="buffer">payload ricevuto</param>
        /// <returns></returns>
        public virtual bool ExtractDiag(PushMessage dataMessage, IStrategyResult sr)
        {
            return true;
        }

        /// <summary>
        /// Estrazione delle informazioni (segnale, liv batteria, ecc)
        /// </summary>
        /// <param name="dataMessage"></param>
        /// <param name="sr"></param>
        /// <returns></returns>
        public virtual bool ExtractMeterInfo(PushMessage dataMessage, IStrategyResult sr)
        {
            return true;
        }

        /// <summary>
        /// Estrazione delle informazioni (segnale, liv batteria, ecc)
        /// </summary>
        /// <param name="dataMessage"></param>
        /// <param name="sr"></param>
        /// <returns></returns>
        public virtual bool ExtractCompactMeterInfo(PushMessage dataMessage, IStrategyResult sr)
        {
            return true;
        }

        /// <summary>
        /// Estrazione letture, eventi e diagnostiche 
        /// </summary>
        /// <param name="buffer">payload ricevuto</param>
        /// <returns></returns>
        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            PushMessage dataMessage = (PushMessage)dataPack;

            //DEBUG
            //string trace = "2044E3100700000901187A010000000F045451E78B68560001430150511D610500";           // Pressione allarme taglio filo
            //string trace = "1F44E3100300000901027AE70000000F0454519B40F056000143015000000021";             // Elettrico allarme taglio filo
            //string trace = "2844E3101234567802037D09A000400000000000000000000000001D2C14281C2C2A100002003CB588"; // Sensore rumore
            //dataMessage.Payload = StringByteHelper.StringToByteArray(trace); 
            // END DEBUG
            ExtractMeterInfo(dataMessage, sr);
            extractAllInfo(dataMessage, sr);
            return true;
        }


        private void extractAllInfo(PushMessage dataMessage, IStrategyResult sr)
        {
            ExtractReadings(dataMessage, sr);
            ExtractTrace(dataMessage, sr);
            ExtractEvents(dataMessage, sr);
            ExtractDiag(dataMessage, sr);
        }

        public List<MeterDiag> GetDiagnostics(int mDiag, string idtlt)
        {
            List<MeterDiag> Diagnostic = new List<MeterDiag>();
            try
            {
                if ((mDiag & 0x04) != 0)
                    Diagnostic.Add(MeterDiag.Low_battery);
                if ((mDiag & 0x08) != 0)
                    Diagnostic.Add(MeterDiag.Allarme_hardware);
                byte Temp = (byte)(mDiag & 0xF0);
                switch (Temp)
                {
                    case 0x10:
                        //Diagnostic.Add(MeterDiag.Temporary_Error);
                        Diagnostic.Add(MeterDiag.EmptyPipeAlarm);
                        break;
                    case 0x30:
                        //Diagnostic.Add(MeterDiag.Temporary_Error);
                        Diagnostic.Add(MeterDiag.Perdita_rilevata);
                        break;
                    case 0x70:
                        //Diagnostic.Add(MeterDiag.Temporary_Error);
                        Diagnostic.Add(MeterDiag.Flusso_inverso);
                        break;
                    case 0x90:
                        //Diagnostic.Add(MeterDiag.Temporary_Error);
                        Diagnostic.Add(MeterDiag.Temperatua_Acqua_Bassa);
                        break;
                    case 0xB0:
                        //Diagnostic.Add(MeterDiag.Temporary_Error);
                        Diagnostic.Add(MeterDiag.Burst);
                        break;
                    case 0xD0:
                        //Diagnostic.Add(MeterDiag.Temporary_Error);
                        Diagnostic.Add(MeterDiag.Tampering);
                        break;
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {idtlt} - Error on extract Meter Diagnostic: {ex.Message}");
            }
            return Diagnostic;
        }

        #region Metodi richiesti dal BaseDataManager ma di cui, per ora, non c'è necessità

        public override void ProcessDati(IStrategyResult sr, DeviceParameters Dtm)
        {
        }
        #endregion
    }
}
