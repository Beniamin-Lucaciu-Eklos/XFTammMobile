using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.Dlms_UNITS_DataManager.CompactFrames;

namespace SACObjects.Communications.DataManagers
{
    public class DlmsUniTsPP4SiconiaH2ODataManager : Dlms_UNITSpm1_DataManager // DlmsUnitsNbiotDataManager
    {
        public DlmsUniTsPP4SiconiaH2ODataManager(string Idtlt, TimeSpan OFG, TimeZoneHelper.Zone Zona)
            : base(OFG, Zona) 
        {
            SetStandardDataRetention(Idtlt, OutType.Tot_Vm_h);
        }

        protected override CompactFrames.DataPush ExtractCf(byte[] buffer)
        {
            CompactFrames.DataPush compactFrame = buffer[0] switch
            {
                48 => new DataPushH2Ocf48(BaseTime),
                100 or 101 => new DataPushH2OCf100And101(BaseTime),
                _ => throw new ArgumentException($"Compact frame {buffer[0]} not implemented yet")
            };

            return compactFrame.Extract(buffer) ? compactFrame : null;
        }

        protected override ValidityCheck CheckMeasureWithDiagnostic(byte[] status)
        {
            return ValidityCheck.Ok;
        }

        #region [Store_] Memorizzazione su IStrategyResult

        protected override bool Store_BatteryResidual(IStrategyResult sr, object oResult)
        {
            if (oResult == null)  //Clyde Uniformare se possibile
                return false;
            UInt32 BatteryResidualInSeconds = (UInt32)oResult;
            sr.MeterInfo.BatteryDataLogger = BatteryResidualInSeconds / 3600; //Tempo residuo in ore
            LoggerManager.Debug("ID {0} - Got main battery estimated residual time: {1} hours", sr.IDTLT, sr.MeterInfo.BatteryDataLogger);
            return true;
        }

        /// <summary>
        /// Siconia H2O Meters manage the CF15 as a normal Push. After the Tag Data they inserted a structure instead of directly inserting the octetString as per the norm.
        /// </summary>
        /// <param name="xDoc"></param>
        /// <returns></returns>
        protected override XmlNode ExtractNode(XmlDocument xDoc)
        {
            return GetNode(xDoc);
        }

        private static XmlNode GetNode(XmlDocument xDoc)
        {
            return xDoc.ChildNodes[0].SelectSingleNode("GetResponse/GetResponsenormal/Result/Data/Structure/OctetString");
        }

        public static List<MeterEvent> EventLogsImmediateExtract(DlmsObjectInfo.DlmsObjectId logProfileId, XmlDocument xDoc)
        {
            List<MeterEvent> result = null;
            XmlNode octetStringNode = GetNode(xDoc);
            if (octetStringNode != null)
            {
                byte[] cfBytes = StringByteHelper.StringToByteArray(octetStringNode.Attributes["Value"].Value);
                CompactFrames.MetrologicalLogbook_CF15 metrologicalLogbookCF15 = new CompactFrames.MetrologicalLogbook_CF15();
                if (metrologicalLogbookCF15.Extract(cfBytes) && metrologicalLogbookCF15.Events.Length > 0)
                {
                    List<MeterEvent> lme = new List<MeterEvent>();
                    LoggerManager.Info($"CF15 contains {metrologicalLogbookCF15.Events.Length} metrological events");
                    foreach (var item in metrologicalLogbookCF15.Events)
                    {
                        UNITS_GdMEventLog tmp = new UNITS_GdMEventLog
                        {
                            Counter = item.Counter,
                            DateTime = item.DateTime,
                            Diagnostic = item.Diagnostic,
                            IdEvent = item.IdEvent,
                            TotVb = item.TotVb,
                            User = item.User
                        };
                        FillResultWithEvent(tmp, lme, LogSource.metrological);
                    }
                    return lme;
                }
                else
                    LoggerManager.Info($"ID No events found extracting CF15");
                return null;
            }
            return result;
        }

        private static void FillResultWithEvent(EventLog eventLog, List<MeterEvent> lme, LogSource logSrc)
        {
            if (eventLog == null)
                return;

            MeterEvent meterEvent = new MeterEvent();
            UNITS_GdMEventLog specificEvent = (UNITS_GdMEventLog)eventLog;

            meterEvent.DataEvento = specificEvent.DateTime;
            meterEvent.ProgressivoEvento = specificEvent.Counter;
            meterEvent.HexEvento = specificEvent.IdEvent.ToString("X2", System.Globalization.CultureInfo.InvariantCulture);
            meterEvent.InfoAggiuntive1 = (specificEvent.TotVb != 0) ? $"{OutType.Tot_Vb} = {(specificEvent.TotVb / 1000.0):F3}" : string.Empty;
            meterEvent.InfoAggiuntive2 = $"User={specificEvent.User}";
            meterEvent.SourceQueue = (int)logSrc;

            EgId.EInfoBase EventInformation = (EventDescriptors.StandardUniTs_EventDescription.TryGetValue(specificEvent.IdEvent, out EgId.EInfoBase Result)) ? Result : new EgId.EInfo("[UNKNOWN EVENT]", EventStartEnd.NonDefinito, EgId.Unknown);

            meterEvent.Descrizione = EventInformation.description;
            meterEvent.InizioFine = EventInformation.fase;
            meterEvent.GlobalID = EventInformation.globalID;

            if (lme.Where(t => t.SourceQueue == (int)logSrc).Contains(meterEvent))    //Questo test controlla il contenuto di MeterEvent grazie all'interfaccia IEquatable di MeterEvent
                return;
            lme.Add(meterEvent);
        }


        protected override bool StoreSpareObject(object cds, IStrategyResult sr)
        {
            DataPush.SpareObjectH2O spO = (DataPush.SpareObjectH2O)cds;
            if (spO.SignalStrength.HasValue)
                sr.MeterInfo.RadioSignal1 = spO.SignalStrength.Value;
            sr.MeterInfo.VF = StringByteHelper.ByteArrayToString(spO.MidVersion) + "/" + StringByteHelper.ByteArrayToString(spO.AppVersion);
            if (spO.Ecl.HasValue)
                sr.MeterInfo.RadioSignal2 = spO.Ecl.Value;
            LoggerManager.Debug($"ID {sr.IDTLT} - Signal Quality: {spO.SignalQuality / 10} db, Signal Noise : {spO.SignalNoise} db, RSSI : {spO.RSSI} db, Num Byte Join Success : {spO.NbJoinSuccess}, Num Byte TX : {spO.NbTx}, Num Byte RX : {spO.NbRx} ");
            ExtractDiagnostic(spO.Diagnostic, spO.Lenght, sr);
            return true;
        }


        protected override bool StoreAndBuildHourlyConsumptionTraces(DateTime dtSlot, int cfId, double?[] hourlyProfile, IStrategyResult sr)
        {
            // Differenziare la CF100 dalla CF101 usando l'Id della CF
            DateTime adesso = DateTime.Now;
            DateTime slot = BaseTime.ConvertUTCToRemoteTime(dtSlot).Date.AddDays(-1);

            for (int i = 0; i < hourlyProfile.Length; i++)
            {
                DateTime timestamp = slot + TimeSpan.FromHours(i + 1);
                double value = hourlyProfile[i] ?? 0;
                ValidityCheck validity = hourlyProfile[i].HasValue ? ValidityCheck.Ok : ValidityCheck.Null;

                StoreMeasure(timestamp, OutType.Tot_Vm_h, Math.Round(value, 3), validity, 0, sr.CommunicationStartTime);
                //Simone§ La seguente aggiunta è necessaria?
                //DataStore.Insert(DataHelper.CreateMeasureDescriptor(timestamp, OutType.Tot_Vm_h, Math.Round(value, 3), validity, adesso));
            }

            //DataManagerTracesBuilder.BuildDataTraces(DataStore, BaseTime.OFG, sr, true, false);
            return true;
        }


        private void ExtractDiagnostic(UInt32? meterDiag, byte? Length, IStrategyResult sr)
        {
            try
            {
                UInt32 sWord = Convert.ToUInt32(meterDiag);
                List<MeterDiag> mInsDiag = StringBitHelper.BitmappedFlagsToList(sWord, (Length == 10) ? MeterDiagFromSiconiaH2O : MeterDiagFromSiconiaH2ONew);
                sr.DiagnosticInformation = sr.DiagnosticInformation.Union(mInsDiag).ToList();
                LoggerManager.Debug($"ID {sr.IDTLT} - Add meter diagnostic: {Convert.ToString(sWord, 2).PadLeft(8, '0')}");
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Error on extract Meter Diagnostic: {ex.Message}");
            }
        }

        // Da completare con le voci ancora non gestite. Clyde.
        private static readonly MeterDiag?[] MeterDiagFromSiconiaH2O = new MeterDiag?[]
        {
            MeterDiag.Temperatura_aria_bassa,               //0
            MeterDiag.Temperatura_aria_alta,                //1
            MeterDiag.Temporary_Error,                      //2
            MeterDiag.Temperatura_fuori_range,              //3
            MeterDiag.Autenticazione_Fallita,               //4
            MeterDiag.Perdita_rilevata,                     //5
            MeterDiag.Guasto_alimentazione,                 //6 Rupture                                       
            MeterDiag.Aria_Rilevata,                        //7
            MeterDiag.No_Water,                             //8
            MeterDiag.Allarme_hardware,                     //9
            MeterDiag.LowConsumption,                       //10
            MeterDiag.Flusso_inverso,                       //11
            MeterDiag.Low_battery,                          //12
            MeterDiag.Livello_batteria_Critico,             //13
            MeterDiag.MID_crc_error,                        //14
            MeterDiag.Tampering,                            //15
            MeterDiag.Portata_contatore_fuori_limite,       //16
            MeterDiag.Sotto_Flusso,                         //17
            MeterDiag.Riavvio_Indesiderato,                 //18
            MeterDiag.Disallineamento_clock,                //19
            MeterDiag.Stack_Overflow,                       //20
            //Watchdog Error                                //21
            MeterDiag.Tampering,                            //22
            MeterDiag.Tampering,                            //23
        };

        // Da completare con le voci ancora non gestite. Clyde.
        private static readonly MeterDiag?[] MeterDiagFromSiconiaH2ONew = new MeterDiag?[]
        {
            MeterDiag.Aria_Rilevata,                        //0 Bubble Error
            MeterDiag.Guasto_alimentazione,                 //1 Rupture
            MeterDiag.Perdita_rilevata,                     //2 Leak
            MeterDiag.Autenticazione_Fallita,               //3 Security Suspicion
            MeterDiag.Temperatua_Acqua_Alta,                //4 Temp Water High
            MeterDiag.Temperatua_Acqua_Bassa,               //5 Temp Water Low
            MeterDiag.Temperatura_aria_alta,                //6 Temp Air High                                       
            MeterDiag.Temperatura_aria_bassa,               //7 Temp Air Low
            MeterDiag.Tampering,                            //8 Tempering
            MeterDiag.MID_crc_error,                        //9 MID crc Error
            MeterDiag.Livello_batteria_Critico,             //10 Crit Battery Error
            MeterDiag.Flusso_inverso,                       //11 Backflow
            MeterDiag.No_Consumption,                       //12 No Consumption
            MeterDiag.Allarme_hardware,                     //13 Hardware Error
            MeterDiag.No_Water,                             //14 No Water
            null,                                           //15 Fraud Flag
            null,                                           //16 Fraud NFC
            null,                                           //17 Watchdog Error
            MeterDiag.Stack_Overflow,                       //18 Stack Overflow
            MeterDiag.Disallineamento_clock,                //19 Clock Sinchro Error
            MeterDiag.Riavvio_Indesiderato,                 //20 Undesired Reboot
            MeterDiag.Sotto_Flusso,                         //21 Underflow
            MeterDiag.Portata_contatore_fuori_limite,       //22 Overflow
            null,                                           //23  Reserved
            null,                                           //24  Reserved
            null,                                           //25  Reserved
            null,                                           //26  Reserved
            null,                                           //27  Reserved
            null,                                           //28  Reserved
            null,                                           //29  Reserved
            null,                                           //30  Reserved
        };

        #endregion
    }
}