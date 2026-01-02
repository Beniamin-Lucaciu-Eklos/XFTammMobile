using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using Terranova.Tamm.Abstractions.V1.DeviceEvents;
using static SACObjects.Communications.DataManagers.DlmsDataManagerHelper;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.DataManagers
{
    public class DlmsElsterDataManagerTnv : DlmsDataManagerTnv
    {
        private readonly ElsterDlmsDeviceType ElsterDeviceType;
        private readonly string CurrentVF;

        //Dbases per il themis
        static DlmsProfileElement ElsterThemisDay_ProfileElement;
        static DlmsProfileElement ElsterThemisHour_ProfileElement;

        //DBasess per l'EK280
        static DlmsProfileElement ElsterEK280Day_ProfileElement;
        static DlmsProfileElement ElsterEK280Hour_ProfileElement;


        public DlmsElsterDataManagerTnv(ElsterDlmsDeviceType edt, string VF, int ofgc, TimeZoneHelper.Zone remoteZoneCode, TimeZoneHelper.Zone deviceZoneCode)
            : base(ofgc, remoteZoneCode, deviceZoneCode)
        {
            ElsterDeviceType = edt;
            CurrentVF = VF;

            if (string.IsNullOrEmpty(CurrentVF))
            {
                LoggerManager.Warn("Versione firmware sconosciuta");
            }

            if (ElsterDeviceType == ElsterDlmsDeviceType.ThemisPlus)
            {
                SetupThemisProfiles();
            }
            else if (ElsterDeviceType == ElsterDlmsDeviceType.EK280)
            {
                SetupEK280Profiles();
            }
        }


        #region Setup dei profili

        private void SetupThemisProfiles()
        {
            LoggerManager.Debug("Aggiungo le code di eventi ed i Dbases del Themis Plus");
            ////7.0.99.98.1.255 Questo Obis va bene per tutte le versioni
            //ActualLogSources.Insert(DlmsObjectId.EventLog2, LogSource.standard); 
            //if ((string.IsNullOrEmpty(currentVF)) || (string.Compare(currentVF, "1.21.87") < 0))
            //{
            //    ActualLogSources.Insert(DlmsObjectId.EventLog3, LogSource.metrological); //7.0.99.98.2.255
            //}
            //else
            //{
            //    ActualLogSources.Insert(DlmsObjectId.Event_Log_Std, LogSource.metrological); //7.0.99.98.0.255
            //}
            ////Questo Obis, 7.0.99.98.3.255 non va bene per la versione 1.21.65.
            ////Nella 1.21.65 infatti  a questo Obis non trovo gli eventi, che sono all'obis 7.0.99.98.0.255, ma l'archivio degli aggiornamenti software.
            ////Oltretutto non sono nemmeno veritieri. Trovo degli aggiornamentinche non ho mai fatto e gli orari dei timestamp sono le 2 o le 3 di notte.
            ////Questo comunque non dovrebbe dare problemi perchè la versione 1.21.65 non è metrologica e non dovrebbe essere in campo.
            //ActualLogSources.Insert(DlmsObjectId.EventLog4, LogSource.metrological_alarm); //7.0.99.98.3.255 

            //Attenzione. In una telefonata con Elster mi hanno detto che gli Obis degli eventi delle versioni firmware dalla 1.21.59 alla 1.21.87 
            //sono rempre gli stessi e fa fede il documento d119-Themisplus_IA_Manual_REV5_006-05-20140912.pdf, 
            //In realtà ho visto che nella versione 1.21.65 all'Obis EventLog4, 7.0.99.98.3.255 si trova l'archivio dei software upgrade e gli eventi
            //in esso contenuti non sono nemmeno veritieri. Comunque la versione 1.21.65 non è nemmeno in campo quindi non me ne preoccupo.
            ActualLogSources.Insert(DlmsObjectId.EventLog2, LogSource.standard); //7.0.99.98.1.255
            ActualLogSources.Insert(DlmsObjectId.Event_Log_Std, LogSource.metrological); //7.0.99.98.0.255
            ActualLogSources.Insert(DlmsObjectId.EventLog4, LogSource.metrological_alarm); //7.0.99.98.3.255 

            if (ElsterThemisDay_ProfileElement == null)
            {
                ElsterThemisDay_ProfileElement = new DlmsProfileElement(DataHelper.Period.Day, DlmsObjectId.Dbase_Day, new CapturedEntityDescriptor[]
                    {
                        //N.B. Il timestamp a cui è preso questo campione è il primo campo della lista. E riporta il giorno di campionamento alle ore 00:00:00
                        //L'ultimo della lista invece è l'orario a cui si è presentato il massimo della Qbc_max_g. Considerando che questa è l'unica grandezza del 
                        //profilo giornaliero ho scelto di usare quest'ultimo come timestamp. Devo fare in modo pero che le letture Qbc_max_g con istante di campionamento
                        //diverso dalle 06:00:00 vengano ammesse lo stesso.

                        //new CapturedEntityDescriptor(OutType.Clock,             OutType.None,       DlmsDataType.OctetString),
                        new CapturedEntityDescriptor(OutType.None,              OutType.None,       DlmsDataType.OctetString),
                        new CapturedEntityDescriptor(OutType.StatoDispositivo,  OutType.None,       DlmsDataType.Long64Unsigned),
                        new CapturedEntityDescriptor(OutType.Qbc_max_g,         OutType.Qbc_max_g,  DlmsDataType.LongUnsigned),
                        //new CapturedEntityDescriptor(OutType.None,              OutType.None,       DlmsDataType.OctetString),
                        new CapturedEntityDescriptor(OutType.Clock,             OutType.None,       DlmsDataType.OctetString),
                    });
            }

            if (ElsterThemisHour_ProfileElement == null)
            {
                ElsterThemisHour_ProfileElement = new DlmsProfileElement(DataHelper.Period.Hour, DlmsObjectId.Dbase_Hour, new CapturedEntityDescriptor[]
                    {
                        new CapturedEntityDescriptor(OutType.Clock,             OutType.None,       DlmsDataType.OctetString),
                        new CapturedEntityDescriptor(OutType.Tot_Vb_g,          OutType.Tot_Vb_g,   DlmsDataType.DoubleLongUnsigned,   -2),
                        new CapturedEntityDescriptor(OutType.Tot_Vme_g,         OutType.Tot_Vme_g,  DlmsDataType.DoubleLongUnsigned,   -2),
                        new CapturedEntityDescriptor(OutType.StatoDispositivo,  OutType.None,       DlmsDataType.Unsigned),
                    });
            }
            ActualDBases.Add(ElsterThemisDay_ProfileElement);
            ActualDBases.Add(ElsterThemisHour_ProfileElement);
        }

        private void SetupEK280Profiles()
        {
            LoggerManager.Debug("Aggiungo le code di eventi ed i Dbases dell'EK280");
            ActualLogSources.Insert(DlmsObjectId.Event_Log_Std, LogSource.standard);
            ActualLogSources.Insert(DlmsObjectId.Event_Log_Met, LogSource.metrological);

            if (ElsterEK280Day_ProfileElement == null)
            {
                ElsterEK280Day_ProfileElement = new DlmsProfileElement(DataHelper.Period.Day, DlmsObjectId.Dbase_Day, new CapturedEntityDescriptor[]
                    {
                        //N.B: I tipi di dato non sono scelti a caso, ma derivano dall'esame di un log di comunicazione dell'EK280 che ho qui.                   
                        new CapturedEntityDescriptor(OutType.None,              OutType.None,              DlmsDataType.LongUnsigned), //Archive block number
                        new CapturedEntityDescriptor(OutType.Clock,             OutType.None,              DlmsDataType.OctetString),
                        new CapturedEntityDescriptor(OutType.None,              OutType.None,              DlmsDataType.Long64Unsigned),
                        new CapturedEntityDescriptor(OutType.None,              OutType.None,              DlmsDataType.Long64Unsigned),
                        new CapturedEntityDescriptor(OutType.Tot_Vb_g,          OutType.Tot_Vb_g,          DlmsDataType.Long64Unsigned,   -2),
                        new CapturedEntityDescriptor(OutType.Tot_Vme_g,         OutType.Tot_Vme_g,         DlmsDataType.Long64Unsigned,   -2),
                        new CapturedEntityDescriptor(OutType.Tot_Vme_g,         OutType.Tot_Vme_g, 1,      DlmsDataType.Long64Unsigned,   -2),
                        new CapturedEntityDescriptor(OutType.Tot_Vme_g,         OutType.Tot_Vme_g, 2,      DlmsDataType.Long64Unsigned,   -2),
                        new CapturedEntityDescriptor(OutType.Tot_Vme_g,         OutType.Tot_Vme_g, 3,      DlmsDataType.Long64Unsigned,   -2),
                        new CapturedEntityDescriptor(OutType.Qbc_max_g,         OutType.Qbc_max_g,         DlmsDataType.Long64Unsigned),
                        new CapturedEntityDescriptor(OutType.None,              OutType.None,              DlmsDataType.OctetString),
                        new CapturedEntityDescriptor(OutType.StatoDispositivo,  OutType.None,              DlmsDataType.BitString),
                        new CapturedEntityDescriptor(OutType.None,              OutType.None,              DlmsDataType.LongUnsigned),

                    });
            }

            if (ElsterEK280Hour_ProfileElement == null)
            {
                ElsterEK280Hour_ProfileElement = new DlmsProfileElement(DataHelper.Period.Hour, DlmsObjectId.Dbase_Hour, new CapturedEntityDescriptor[]
                    {
                        //N.B: I tipi di dato non sono scelti a caso, ma derivano dall'esame di un log di comunicazione fornito da Elster
                        new CapturedEntityDescriptor(OutType.None,              OutType.None,       DlmsDataType.LongUnsigned), //Archive block number
                        new CapturedEntityDescriptor(OutType.Clock,             OutType.None,       DlmsDataType.OctetString),
                        new CapturedEntityDescriptor(OutType.Tot_Vb_h,          OutType.Tot_Vb_h,   DlmsDataType.Long64Unsigned,   -2),
                        new CapturedEntityDescriptor(OutType.Tot_Vm_h,          OutType.Tot_Vm_h,   DlmsDataType.Long64Unsigned,   -2),
                        new CapturedEntityDescriptor(OutType.None,              OutType.None,       DlmsDataType.Long64Unsigned,   -2), //Volume at base conditions, undisturbed quantity, hourly consumption (index difference)
                        new CapturedEntityDescriptor(OutType.None,              OutType.None,       DlmsDataType.BitString ), //Status of Vb within the measuring period
                        new CapturedEntityDescriptor(OutType.None,              OutType.None,       DlmsDataType.Long64Unsigned,   -2), //Volume at measurement conditions, undisturbed quantity, hourly consumption (index difference)
                        new CapturedEntityDescriptor(OutType.P_h,               OutType.P_h,        DlmsDataType.Float32 ), //Pressure mean value
                        new CapturedEntityDescriptor(OutType.T_h,               OutType.T_h,        DlmsDataType.Float32 ), //Temperature mean value
                        new CapturedEntityDescriptor(OutType.StatoDispositivo,  OutType.None,       DlmsDataType.BitString),
                        new CapturedEntityDescriptor(OutType.None,              OutType.None,       DlmsDataType.LongUnsigned),
                    });
            }
            ActualDBases.Add(ElsterEK280Day_ProfileElement);
            ActualDBases.Add(ElsterEK280Hour_ProfileElement);
        }

        #endregion Setup dei profili



        #region Store Objects

        protected override bool Store_BatteryResidual(IStrategyResult sr, object oResult)
        {
            if (oResult == null)
                return false;

            //<DoubleLongUnsigned Value="1AE5F03A" /> [12345678901111]
            //Qui è scaler 0 unit 7: sono secondi.
            uint uintVal = (uint)oResult;
            //Da specifica a questo obis corrisponde la batteria del metrologico quindi la metto in BatteryCharge2
            sr.MeterInfo.BatteryDataLogger = uintVal / 3600.0; //trasformo da secondi ad ore
            LoggerManager.Debug($"ID {sr.IDTLT} - Got converter battery estimated residual time: {sr.MeterInfo.BatteryDataLogger.Value} hours");
            return true;
        }

        protected override bool Store_CO2(IStrategyResult sr, object oResult)
        {
            VolumeConversionGroup VolumeConversion = GetSrVolumeConversion(sr);
            if (VolumeConversion == null)
                return false;

            uint valore = (uint)oResult;
            VolumeConversion.CO2C = valore / 1000.0;
            LoggerManager.Debug($"ID {sr.IDTLT} - Got CO2 concentration: {VolumeConversion.CO2C}");
            return true;
        }

        protected override bool Store_Densityofgas_baseconditions(IStrategyResult sr, object oResult)
        {
            VolumeConversionGroup VolumeConversion = GetSrVolumeConversion(sr);
            if (VolumeConversion == null)
                return false;

            uint valore = (uint)oResult;
            VolumeConversion.GASDENSITY = valore / 10000.0;
            LoggerManager.Debug($"ID {sr.IDTLT} - Got density of gas at base conditions: {VolumeConversion.GASDENSITY}");
            return true;
        }

        protected override bool Store_H2(IStrategyResult sr, object oResult)
        {
            VolumeConversionGroup VolumeConversion = GetSrVolumeConversion(sr);
            if (VolumeConversion == null)
                return false;

            uint valore = (uint)oResult;
            VolumeConversion.H2C = valore / 1000.0;
            LoggerManager.Debug($"ID {sr.IDTLT} - Got H2 concentration: {VolumeConversion.H2C}");
            return true;
        }

        protected override bool Store_CH4(IStrategyResult sr, object oResult)
        {
            VolumeConversionGroup VolumeConversion = GetSrVolumeConversion(sr);
            if (VolumeConversion == null)
                return false;

            uint valore = (uint)oResult;
            VolumeConversion.CH4C = valore / 1000.0;
            LoggerManager.Debug($"ID {sr.IDTLT} - Got CH4 concentration: {VolumeConversion.CH4C}");
            return true;
        }

        protected override bool Store_CO(IStrategyResult sr, object oResult)
        {
            VolumeConversionGroup VolumeConversion = GetSrVolumeConversion(sr);
            if (VolumeConversion == null)
                return false;

            uint valore = (uint)oResult;
            VolumeConversion.COC = valore / 1000.0;
            LoggerManager.Debug($"ID {sr.IDTLT} - Got CO concentration: {VolumeConversion.COC}");
            return true;
        }

        protected override bool Store_PCS(IStrategyResult sr, object oResult)
        {
            VolumeConversionGroup VolumeConversion = GetSrVolumeConversion(sr);
            if (VolumeConversion == null)
                return false;

            uint valore = (uint)oResult;
            VolumeConversion.PCS = valore / 100.0;
            LoggerManager.Debug($"ID {sr.IDTLT} - Got PCS: {VolumeConversion.PCS}");
            return true;
        }

        protected override bool Store_Relativedensity(IStrategyResult sr, object oResult)
        {
            VolumeConversionGroup VolumeConversion = GetSrVolumeConversion(sr);
            if (VolumeConversion == null)
                return false;

            uint valore = (uint)oResult;
            VolumeConversion.RELDENSITY = valore / 10000.0;
            LoggerManager.Debug($"ID {sr.IDTLT} - Got PCS: {VolumeConversion.RELDENSITY}");
            return true;
        }

        protected override bool Store_Pb_reference(IStrategyResult sr, object oResult)
        {
            ConfigParametersGroup ConfigParameters = GetSrConfigParameters(sr);
            if (ConfigParameters == null)
                return false;

            uint uiValore = (uint)oResult;
            ConfigParameters.Pb = uiValore / 100000.0;
            LoggerManager.Warn($"ID {sr.IDTLT} - Pb_reference: {ConfigParameters.Pb}");
            return true;
        }

        protected override bool Store_Tb_reference(IStrategyResult sr, object oResult)
        {
            ConfigParametersGroup ConfigParameters = GetSrConfigParameters(sr);
            if (ConfigParameters == null)
                return false;

            ushort uiValore = (ushort)oResult;
            ConfigParameters.Tb = (double?)uiValore / 100.0;
            LoggerManager.Warn($"ID {sr.IDTLT} - Tb_reference: {ConfigParameters.Tb}");
            return true;
        }

        #region Specifici Themis Plus

        protected override bool Store_ConventionalGasDayStart(IStrategyResult sr, object oResult)
        {
            if (ElsterDeviceType == ElsterDlmsDeviceType.ThemisPlus)
            {
                sr.CurrentDeviceConfiguration.StartOfMetrologicDayHour = (byte)oResult;
                LoggerManager.Debug($"ID {sr.IDTLT} - Got start of conventional gas day: {sr.CurrentDeviceConfiguration.StartOfMetrologicDayHour}");
                return true;
            }
            return base.Store_ConventionalGasDayStart(sr, oResult);
        }

        protected override bool Store_Firmware_version(IStrategyResult sr, object oResult, FirmwareCategory objId)
        {
            if (ElsterDeviceType == ElsterDlmsDeviceType.ThemisPlus)
                return Store_VF(sr, oResult as string, objId);

            return base.Store_Firmware_version(sr, oResult, objId);
        }

        protected override bool Store_BatteryVoltage(IStrategyResult sr, object oResult)
        {
            if (ElsterDeviceType == ElsterDlmsDeviceType.ThemisPlus)
            {
                //<LongUnsigned Value="0E42" />  [12345678901111]
                //Sovrascrivo quello del Dlms_DataManagerTnv perchè lì metto il valore in BatteryVoltage4, qui invece  
                //lo metto in BatteryVoltage2 perchè so per certo che si tratta della batteria del metrologico. 
                ushort ushortVal = (ushort)oResult;
                sr.MeterInfo.BatteryVoltage2 = ushortVal / 1000.0;
                LoggerManager.Debug($"ID {sr.IDTLT} - Got metrological battery voltage: {sr.MeterInfo.BatteryVoltage2}V");
                return true;
            }
            return base.Store_BatteryVoltage(sr, oResult);
        }

        protected override bool Store_ModemBatteryRemainThemis(IStrategyResult sr, object oResult)
        {
            if (ElsterDeviceType == ElsterDlmsDeviceType.ThemisPlus)
            {
                //Questa purtroppo non la chiedo mai perchè segna sempre 0. Non si riesce a fare una stima del
                //Tempo di vita della batteria del modem perchè è al litio.
                //Qui è scaler 0 unit 7: sono secondi.
                uint uiVal = (uint)oResult;
                sr.MeterInfo.BatteryModem = uiVal / 3600.0;
                LoggerManager.Debug($"ID {sr.IDTLT} - Got modem battery remain (Themis+): {sr.MeterInfo.BatteryModem} hours");
                return true;
            }
            return base.Store_ModemBatteryRemainThemis(sr, oResult);
        }

        protected override bool Store_ModemBatteryVoltageThemis(IStrategyResult sr, object oResult)
        {
            if (ElsterDeviceType == ElsterDlmsDeviceType.ThemisPlus)
            {
                //<LongUnsigned Value="0E8C" />  [12345678901111]
                //Qui è scaler -3 unit 35: sono volts.
                ushort ushortVal = (ushort)oResult;
                sr.MeterInfo.BatteryVoltage4 = ushortVal / 1000.0;
                LoggerManager.Debug($"ID {sr.IDTLT} - Got modem battery voltage (Themis+): {sr.MeterInfo.BatteryVoltage4}V");
                return true;
            }
            return base.Store_ModemBatteryVoltageThemis(sr, oResult);
        }

        protected override bool Store_RSSIThemis(IStrategyResult sr, object oResult)
        {
            if (ElsterDeviceType == ElsterDlmsDeviceType.ThemisPlus)
            {
                //<Long Value="FFA1" />  [12345678901111]
                short intVal = (short)oResult;
                sr.MeterInfo.RadioSignal1 = intVal;
                LoggerManager.Debug($"ID {sr.IDTLT} - Got RSSI (Themis+): {intVal}");
                return true;
            }
            return base.Store_RSSIThemis(sr, oResult);
        }

        protected override bool Store_Diagnostic_shortformat(IStrategyResult sr, object oResult)
        {
            //EK280 non fornisce (o almeno non viene richiesto) questo valore, nel dubbio lo rimando al base
            if (ElsterDeviceType == ElsterDlmsDeviceType.ThemisPlus)
            {
                byte retVal = (byte)oResult;
                sr.InternalInfo.DiagnosticaRidotta = retVal;
                LoggerManager.Debug($"ID {sr.IDTLT} - Current diagnostic byte states: {sr.InternalInfo.DiagnosticaRidotta:X2}");
                return true;
            }
            return base.Store_Diagnostic_shortformat(sr, oResult);
        }

        #endregion Specifici Themis Plus

        #endregion Store Objects


        #region Specializzazione di metodi per il post process dei dati

        //Workaround per fare in modo che se manca il campione di stamattina alle 6 si possa fare nuovamente la richiesta domani.
        protected override List<MeasureDescriptor> AutoEstrazioneValori(CapturedEntityDescriptor[] elemento, DlmsValueAndType[] fields, DateTime dtTimeStamp_R, ValidityCheck vStato)
        {
            List<MeasureDescriptor> lResult = base.AutoEstrazioneValori(elemento, fields, dtTimeStamp_R, vStato);

            if (lResult == null || lResult.Count == 0)
            {
                LoggerManager.Debug($" No measures found for {string.Join(",", elemento.Select(e => e.Grandezza))} at {dtTimeStamp_R}");
                return lResult;
            }

            //Utile per debug, ma troppo verboso
            //foreach (var item in lResult)
            //{
            //    LoggerManager.Debug($"Extracted {item.Grandezza} - Found measure: {item.Grandezza} at {item.Timestamp_R} with validity {item.Check} and value {item.Valore}");
            //}

            if (ElsterDeviceType == ElsterDlmsDeviceType.ThemisPlus)
            {
                IEnumerable<MeasureDescriptor> ToRemove = lResult.Where(md => ((md.Grandezza == OutType.Tot_Vb_g) || (md.Grandezza == OutType.Tot_Vme_g)) && (md.Timestamp_R.Date == DateTime.Today) && (md.Valore == 0) && (md.Check == ValidityCheck.Null));

                foreach (MeasureDescriptor Md in ToRemove)
                {
                    LoggerManager.Debug($"Removed measure: {Md.Grandezza} at {Md.Timestamp_R} with validity {Md.Check} and value {Md.Valore}");
                }

                lResult.RemoveAll(t => ToRemove.Contains(t));
            }

            return lResult;
        }

        protected override void LogDelayedMeasure(string idtlt, OutType grandezza, double valore, DateTime timestamp)
        {
            //evito di loggare le misure del Themis+ che so essere presenti
            if (ElsterDeviceType != ElsterDlmsDeviceType.ThemisPlus || (grandezza != OutType.Tot_Vb_g && grandezza != OutType.Tot_Vme_g))
            {
                LoggerManager.Warn($"ID {idtlt} - Measure out of sync: '{grandezza}' of {valore} at {timestamp}");
            }
        }

        //Nei themis plus non devo inserire la entry con valore 0 e check null se si tratta di una Qbc_max_g fuori sinc
        protected override bool MeasureIsMissing(DateTime timestampToCheck, DlmsProfileElement element, List<MeasureDescriptor> readings)
        {
            if (readings == null)
            {
                LoggerManager.Debug($"Measure is missing: readings collection is NULL for date {timestampToCheck}");
                return true;
            }

            if (ElsterDeviceType == ElsterDlmsDeviceType.ThemisPlus)
            {
                // Search for any reading that meets both conditions:
                // 1. Either has an acceptable timestamp delay OR is a daily maximum flow rate for the same date
                // 2. The measurement type (Grandezza) exists in the expected captured entities
                MeasureDescriptor MatchingReading = readings.FirstOrDefault(reading =>
                    // Condition 1: Check if the timestamp is close enough OR it's a special case for Qbc_max_g
                    // Note: For Qbc_max_g we only care about the date, not the exact time
                    (
                        DelayIsAcceptable(reading.Timestamp_R - timestampToCheck) || (reading.Grandezza == OutType.Qbc_max_g && reading.Timestamp_R.Date == timestampToCheck.Date)
                    )
                    &&
                    // Condition 2: Check if the reading's measurement type exists in the expected captured entities
                    Array.Exists(element.CapturedEntity, capturedEntity => capturedEntity.Grandezza == reading.Grandezza)
                );

                // If no matching reading is found, the measure is missing
                bool isMissing = (MatchingReading == null);

                if (isMissing)
                {
                    LoggerManager.Warn($"Measure is missing for date {timestampToCheck} for {string.Join(",", element.CapturedEntity.Select(e => e.Grandezza))}");
                }

                return isMissing;
            }
            else
            {
                return base.MeasureIsMissing(timestampToCheck, element, readings);
            }
        }

        protected override void CreateMissingDaysFromRequest(DlmsProfileElement element, List<DlmsDataParameter> lp, out DateTime dtBeginRequest_R, out DateTime dtEndRequest_R)
        {
            LoggerManager.Debug($"CreateMissingDaysFromRequest: {lp[0].value} - {lp[1].value}");
            if (ElsterDeviceType == ElsterDlmsDeviceType.ThemisPlus)
            {
                //Dobbiamo convertire gli istanti di inizio e fine intervallo da UTC a ora locale, perchè prima della richiesta avevamo fatto il contrario.
                //Questo perchè il Themis+ accetta richieste in UTC, ma risponde in locale
                dtBeginRequest_R = BaseTime.ConvertUTCToDeviceTime(DateTime.Parse(lp[0].value));
                dtEndRequest_R = BaseTime.ConvertUTCToDeviceTime(DateTime.Parse(lp[1].value));
            }
            else
            {
                base.CreateMissingDaysFromRequest(element, lp, out dtBeginRequest_R, out dtEndRequest_R);
            }
            LoggerManager.Debug($"CreateMissingDaysFromRequest fixed intervals: {dtBeginRequest_R} - {dtEndRequest_R}");
        }

        /// <summary>
        /// Recupera l'ora di inizio e fine relative all'intervallo di giorni ed al periodo di campionamento indicato tenendo conto dell'OFG
        /// </summary>
        /// <param name="dbPeriod">Periodo richiesto</param>
        /// <param name="daysInterval">Intervallo di giorni richiesto</param>
        /// <param name="tsStart">Orario di inizio</param>
        /// <param name="tsEnd">Orario di fine</param>
        /// <returns>Sempre true salvo che per periodi di fatturazione quando start e end sono nello stesso mese</returns>
        public override void GetDeviceTimeInterval(DataHelper.Period dbPeriod, DaysInterval daysInterval, out DateTime tsStart, out DateTime tsEnd)
        {
            base.GetDeviceTimeInterval(dbPeriod, daysInterval, out tsStart, out tsEnd);
            if (ElsterDeviceType == ElsterDlmsDeviceType.ThemisPlus)
            {
                tsStart = BaseTime.ConvertDeviceToUTC(tsStart);
                tsEnd = BaseTime.ConvertDeviceToUTC(tsEnd);
            }
        }

        #endregion Specializzazione di metodi per il post process dei dati



        #region Trace validation ================================================================================================

        [Flags]
        protected enum Status : byte
        {
            General_alarm_metrological_or_fatal = 0x1,
            Conversion_failure = 0x2,
            Clock_Synchronization_Failure = 0x4,
            UNI_TS_Device_Mode = 0x8,
            RiservatoBit4 = 0x10,
            Fraud_Detect = 0x20,
            Current_Tariff_Band = 0x40,
            RiservatoBit7 = 0x80
        }

        protected override ValidityCheck CheckRecordValidity(DlmsObjectId obisId, byte[] status)
        {
            if (obisId == DlmsObjectId.Dbase_Day)
            {
                return ValidityCheck.Ok;
            }
            if (obisId == DlmsObjectId.Dbase_Hour)
            {
                byte byFailure = (byte)(Status.General_alarm_metrological_or_fatal | Status.Conversion_failure | Status.Clock_Synchronization_Failure | Status.Fraud_Detect);
                if ((status[0] & byFailure) != 0)
                {
                    return ValidityCheck.Invalid;
                }
                return ValidityCheck.Ok;
            }
            return ValidityCheck.SkipSavingForBug;   //Tanto per mettere qlcsa
        }

        #endregion Trace validation ================================================================================================


        #region Ridefinizione classi per Log Eventi specifico Elster ==================================================================

        protected class EventLogElsterThemis : EventLog
        {
            public ushort EventCounter { get; set; }
            public byte User { get; set; }
            public byte Port { get; set; }
            public uint Tot_Vb { get; set; }
        }

        protected class EventLogElsterThemisMetrological : EventLog
        {
            public uint value { get; set; }
            public string status { get; set; }
        }

        protected class EventLogElsterEK280 : EventLog
        {
            public EventType eventType { get; set; }
            public ushort archiveBlockNumber { get; set; }   //Indica la sorgente degli eventi? 
            public ulong Tot_Vb { get; set; }
            public DateTime eventCaptureTime { get; set; }
            public uint eventCounter { get; set; }            //Progressivo dell'evento
            public ChangedParameter changedParameter { get; set; }
            public byte statusRegLoadProf { get; set; }

            //Presenti solo nei metrologici
            //Nel pacchetto arrivano come Unsigned quindi sono su 8 bits uso il tipo byte
            public byte userAtOpticalPort { get; set; }
            public byte userAtInternalModem { get; set; }
            public byte userAtExternalModem { get; set; }

            public EventLogElsterEK280()
            {
                changedParameter = new ChangedParameter();
            }
        }

        protected class ChangedParameter
        {
            public ushort classID;
            public string logicalName;
            public DlmsAttributeId attrID;
            public string value;
        }

        #endregion Ridefinizione classi per Log Eventi specifico Elster


        #region Event Log =======================================================================================================

        //Differenziare tra themis ed EK280
        protected override void ExtractEventLogsFromStruct(DlmsValueAndType dlmsValueAndType, List<EventLog> eventLogs)
        {
            EventLog currEventLog;
            try
            {
                DlmsValueAndType[] Nodes = (DlmsValueAndType[])dlmsValueAndType.value;

                if (ElsterDeviceType == ElsterDlmsDeviceType.ThemisPlus)
                {
                    currEventLog = ExtractThemisEventLogFromStruct(Nodes);
                }
                else
                //Eventi standard EK280
                //if (elsterDeviceType == ElsterDlmsDeviceType.EK280)
                {
                    currEventLog = ExtractEK280EventLogFromStruct(Nodes);
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Debug($"Error while extracting event logs for {ElsterDeviceType}: {ex.Message}");
                return;
            }
            eventLogs.Add(currEventLog);
        }

        private EventLog ExtractThemisEventLogFromStruct(DlmsValueAndType[] evStruct)
        {
            EventLog currEventLog = null;
            EventLogElsterThemis eventLogThemis = new EventLogElsterThemis();
            EventLogElsterThemisMetrological eventLogThemisMetro = new EventLogElsterThemisMetrological();

            //Attenzione Gli eventi contenuti nel log 7.0.99.98.1.255 ossia quelli del log EventLog2 sono identici nelle versioni 1.21.65 e 1.21.87
            //Ossia sono formati dagli stessi campi e dagli stessi tipi. Devo verificare però che il significato sia lo stesso nelle due versioni
            if (evStruct.Count() == 5)
            {
                eventLogThemis.DateTime = CosemOctetStringToDateTime((byte[])evStruct[0].value); //c'è bisogno di convertire in orario Remoto?
                eventLogThemis.IdEvent = (byte)evStruct[1].value;
                eventLogThemis.EventCounter = (ushort)evStruct[2].value;
                eventLogThemis.User = (byte)((byte)evStruct[3].value & 0x000F);
                eventLogThemis.Port = (byte)((byte)((byte)evStruct[3].value & 0x00F0) >> 4);
                eventLogThemis.Tot_Vb = (uint)evStruct[4].value;
                currEventLog = eventLogThemis;
            }

            //Attenzione Gli eventi contenuti nel log 7.0.99.98.3.255 ossia quelli del log EventLog4 sono identici nelle versioni 1.21.65 e 1.21.87
            //Ossia sono formati dagli stessi campi e dagli stessi tipi.
            //Inoltre gli eventi della versione 1.21.87 che derivano da 7.0.99.98.0.255 (Event_Log_Std) e 7.0.99.98.3.255 (EventLog4) sono formati allo stesso modo, 
            //ma gli ID fanno parte di due dizionari diversi: quello degli eventi metrologici e quello degli eventi metrologici in allarme
            //Inoltre anche gli eventi metrologici delle due versioni, ossia quello del log 7.0.99.98.2.255 per la versione 1.21.65 e quello del log 7.0.99.98.0.255 (Event_Log_Std)
            //per la versione 1.21.87 sono uguali.
            if (evStruct.Count() == 3)
            {
                eventLogThemisMetro.DateTime = CosemOctetStringToDateTime((byte[])evStruct[0].value);
                //Attenzione. Sulla documentazione delle versione 1.21.65 e 1.21.87 si dice che questo è un Double Long unsigned. Invece dal campo ho visto che è un Unsigned.
                eventLogThemisMetro.value = (byte)evStruct[1].value;
                eventLogThemisMetro.IdEvent = (ushort)eventLogThemisMetro.value;
                eventLogThemisMetro.status = Encoding.ASCII.GetString((byte[])evStruct[2].value);
                currEventLog = eventLogThemisMetro;
            }
            return currEventLog;
        }

        private EventLogElsterEK280 ExtractEK280EventLogFromStruct(DlmsValueAndType[] evStruct)
        {
            EventLogElsterEK280 eventLogEK = new EventLogElsterEK280();
            int index = 0;

            eventLogEK.eventType = EventType.StandardEvent;
            eventLogEK.archiveBlockNumber = (ushort)evStruct[index++].value;  //LongUnsigned         //0
            eventLogEK.DateTime = CosemOctetStringToDateTime((byte[])evStruct[index++].value);                                                                //1
            eventLogEK.Tot_Vb = (ulong)(long)evStruct[index++].value;  //Long64Unsigned        //2
            eventLogEK.eventCaptureTime = CosemOctetStringToDateTime((byte[])evStruct[index++].value);  //3
            eventLogEK.eventCounter = (uint)evStruct[index++].value;               //DoubleLongUnsigned    //4

            //Estrazione dell'ultimo oggetto cambiato.
            DlmsValueAndType[] changedAttNodeList = (DlmsValueAndType[])evStruct[index++].value;                                                         //5
            eventLogEK.changedParameter.classID = (ushort)changedAttNodeList[0].value;  //LongUnsigned
            eventLogEK.changedParameter.logicalName = Encoding.ASCII.GetString((byte[])changedAttNodeList[1].value);

            ////Sarebbe bello leggere anche il valore della grandezza che ha causato la registrazione dell'evento.
            ////Nelle mie prove non ho visto nessun esempio di un evento che riportasse anche la grandezza. Nell'EK280 a mia disposizione
            ////tutti gli eventi registrati avevano solo l'attrID messo a 0 (tutti gli attributi) ma mancava l'obis. In nessun evento era
            ////specificato l'obis, l'attributo ed il valore della grandezza il cui cambiamento ha causato la registrazioone dell'evento.
            ////Se mai comparisse anche qualche evento che riporta tale informazione e ci fosse l'esigenza di gestirla, lascio qui commentato
            ////un pezzo di codice che estrae almeno l'attribute id. Per l'esrazione del valore ci sarebbe un ulteriore problema: io a priori
            ////non so con quale tipo è implementato il valore e quindi non saprei come estrarlo. Affronteremo il problema nel caso in cui 
            ////si presenterà.

            if (evStruct.Count() == 11)
            {
                //E' l'evento di tipo "Certification data log"
                eventLogEK.eventType = EventType.MetrologicalEvent;
                eventLogEK.userAtOpticalPort = (byte)evStruct[index++].value;   //6
                eventLogEK.userAtInternalModem = (byte)evStruct[index++].value; //7
                eventLogEK.userAtExternalModem = (byte)evStruct[index++].value; //8
            }

            eventLogEK.statusRegLoadProf = (byte)evStruct[index++].value;
            eventLogEK.IdEvent = (ushort)evStruct[index].value;  //LongUnsigned //Posso non incrementare index perchè è l'ultimo campo

            return eventLogEK;
        }

        protected override bool FillStrategyResultWithEvent(EventLog eventLog, List<MeterEvent> lme, LogSource logSrc)
        {
            if (eventLog == null)
                return false;

            MeterEvent meterEvent = new MeterEvent();

            if (eventLog is EventLogElsterThemis eEThemis)
            {   //ThemisPlus   StandardEvent
                meterEvent.ProgressivoEvento = EpochLibrary.Millenniumm.FromDateTime(eventLog.DateTime);
                meterEvent.DataEvento = eventLog.DateTime;

                meterEvent.InfoAggiuntive1 = "Tot_Vb = " + ((double)eEThemis.Tot_Vb / 100).ToString(CultureInfo.InvariantCulture);
                meterEvent.InfoAggiuntive2 = string.Format("User: {0}, Port: {1}", UserDecode(eEThemis.User), PortDecode(eEThemis.Port));
                meterEvent.SourceQueue = (int)logSrc;
                meterEvent.HexEvento = eventLog.IdEvent.ToString("X", CultureInfo.InvariantCulture);

                DeviceEventInfoV1 EventInfo = GetEventInfoNormalized(eventLog.IdEvent, LogSource.standard);
                if (EventInfo != null)
                {
                    CharacterizeEvent(meterEvent, EventInfo);
                }
                else
                {
                    EgId.EInfoBase Info = EventDescription(ElsterDeviceType, EventType.StandardEvent, eventLog.IdEvent);
                    meterEvent.Descrizione = Info.description;
                    meterEvent.InizioFine = Info.fase;
                }
            }
            else if (eventLog is EventLogElsterThemisMetrological eEThemismetrological)
            {
                meterEvent.ProgressivoEvento = EpochLibrary.Millenniumm.FromDateTime(eventLog.DateTime);
                meterEvent.DataEvento = eventLog.DateTime;
                meterEvent.InfoAggiuntive1 = eEThemismetrological.status;
                meterEvent.HexEvento = eventLog.IdEvent.ToString("X", CultureInfo.InvariantCulture);

                DeviceEventInfoV1 EventInfo = GetEventInfoNormalized(eventLog.IdEvent, logSrc);
                if (EventInfo != null)
                {
                    CharacterizeEvent(meterEvent, EventInfo);
                }
                else
                {
                    if (logSrc == LogSource.metrological)
                    {
                        EgId.EInfoBase Info = EventDescription(ElsterDeviceType, EventType.MetrologicalEvent, eventLog.IdEvent);
                        meterEvent.Descrizione = Info.description;
                        meterEvent.InizioFine = Info.fase;
                    }
                    else if (logSrc == LogSource.metrological_alarm)
                    {
                        EgId.EInfoBase Info = EventDescription(ElsterDeviceType, EventType.MetrologicalAlarmEvent, eventLog.IdEvent);
                        meterEvent.Descrizione = Info.description;
                        meterEvent.InizioFine = Info.fase;
                    }
                }

                meterEvent.SourceQueue = (int)logSrc;
            }
            else if (eventLog is EventLogElsterEK280 eK)
            {
                meterEvent.InfoAggiuntive1 = "Tot_Vb = " + ((double)eK.Tot_Vb / 10000).ToString(CultureInfo.InvariantCulture);
                //meterEvent.DataEvento = ((EventLog_Elster_EK280)eventLog).DateTime;
                meterEvent.DataEvento = eK.eventCaptureTime;
                meterEvent.ProgressivoEvento = EpochLibrary.Millenniumm.FromDateTime(meterEvent.DataEvento);// (uint)((EventLog_Elster_EK280)eventLog).eventCounter; spostato in InfoAggiuntive2
                meterEvent.HexEvento = eK.IdEvent.ToString("X4", CultureInfo.InvariantCulture);
                meterEvent.SourceQueue = (int)LogSource.standard;
                EgId.EInfoBase Info = EventDescription(ElsterDeviceType, eK.eventType, eventLog.IdEvent);
                meterEvent.Descrizione = Info.description;
                meterEvent.InizioFine = Info.fase;
                meterEvent.InfoAggiuntive2 = eK.eventCounter.ToString();
                if (eK.eventType == EventType.MetrologicalEvent)
                {
                    meterEvent.SourceQueue = (int)LogSource.metrological;
                    meterEvent.OperatoreEvento = eK.userAtOpticalPort;
                }
            }
            else
            {
                LoggerManager.Warn("Invalid event type");
                throw (new Exception("Invalid Elster event type"));
            }

            if (lme.Contains(meterEvent))    //Questo test controlla il contenuto di MeterEvent grazie all'interfaccia IEquatable di MeterEvent
                return false;
            lme.Add(meterEvent);
            return true;
        }

        private string UserDecode(byte user)
        {
            string retVal;
            switch (user)
            {
                case 0:
                    retVal = "Core";
                    break;

                case 4:
                    retVal = "User";
                    break;

                case 6:
                    retVal = "Administrator";
                    break;

                case 8:
                    retVal = "Metrology";
                    break;

                case 9:
                    retVal = "Mantainer";
                    break;

                default:
                    retVal = "Undefined user";
                    break;
            }
            return retVal;
        }

        private string PortDecode(byte port)
        {
            string retVal;
            switch (port)
            {
                case 0:
                    retVal = "Internal";
                    break;

                case 8:
                    retVal = "GPRS/Remote";
                    break;

                case 9:
                    retVal = "Optical/Local";
                    break;

                default:
                    retVal = "Undefined port";
                    break;
            }
            return retVal;
        }

        public enum EventType
        {
            StandardEvent,
            MetrologicalEvent,
            MetrologicalAlarmEvent
        }

        public enum ElsterDlmsDeviceType
        {
            EK280,
            ThemisPlus
        }


        public static EgId.EInfoBase EventDescription(ElsterDlmsDeviceType elsterDeviceType, EventType eType, uint iEventId)
        {
            EgId.EInfoBase Result;
            if (elsterDeviceType == ElsterDlmsDeviceType.ThemisPlus)
            {
                switch (eType)
                {
                    case EventType.StandardEvent:
                        return EventDescriptors.ThemisEventDescription.TryGetValue((int)iEventId, out Result) ? Result
                            : new EgId.EInfo("[UNKNOWN EVENT]", EventStartEnd.NonDefinito, EgId.Unknown);

                    case EventType.MetrologicalEvent:
                        return EventDescriptors.ThemisMetrologicalEventDescription.TryGetValue((int)iEventId, out Result) ? Result
                            : new EgId.EInfo("[UNKNOWN EVENT]", EventStartEnd.NonDefinito, EgId.Unknown);

                    case EventType.MetrologicalAlarmEvent:
                        return EventDescriptors.ThemisMetrologicalAlarmDescription.TryGetValue((int)iEventId, out Result) ? Result
                                : new EgId.EInfo("[UNKNOWN EVENT]", EventStartEnd.NonDefinito, EgId.Unknown);
                    default:
                        throw new ArgumentException("Invalid event type");
                }
            }
            else //Ek280
            {
                switch (eType)
                {
                    case EventType.StandardEvent:
                        return EventDescriptors.Ek280EventDescription.TryGetValue((int)iEventId, out Result) ? Result
                            : new EgId.EInfo("[UNKNOWN EVENT]", EventStartEnd.NonDefinito, EgId.Unknown);

                    case EventType.MetrologicalEvent:
                        return EventDescriptors.Ek280MetrologicalEventDescription.TryGetValue((int)iEventId, out Result) ? Result
                            : new EgId.EInfo("[UNKNOWN EVENT]", EventStartEnd.NonDefinito, EgId.Unknown);
                    default:
                        throw new ArgumentException("Invalid event type");
                }
            }
        }



        #endregion

    }
}
