using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class MINIDL_DataManager : FIO2DataManager
    {
        public MINIDL_DataManager(TimeSpan OFG, TimeZoneHelper.Zone ZoneCode, bool DSTAutomaticHandling) : base(OFG, ZoneCode, DSTAutomaticHandling)
        {
            INVALIDITY_BIT_MASK = 0x0048;
            DescrizioneEvento = DescrizioneEventiMiniDL;
            MAX_Type = 24;
        }

        protected override string Estrazione_Diagnostic(IStrategyResult sr, byte[] Report, byte byCanale, int offset)
        {
            //Verifica della lunghezza se OK tutto il resto va bene per forza Ripescare dal FIOobjingo §§§§
            if (Report.Length != 4)
                return string.Format("Bad format: buffer length is {0} instead of 4 byte", Report.Length);

            UInt32 ulTmp;
            if (!EstraiValore(Report, ref offset, out ulTmp))     //Mpt_status
                return "Extraction error";

            sr.DiagnosticInformation.AddRange(StringBitHelper.BitmappedFlagsToList(ulTmp, DiagnosticExplorerMiniDL));

            if (sr.InternalInfo.rtData != null)
            {
                if (sr.InternalInfo.rtData.rtdResults == null)
                    sr.InternalInfo.rtData.rtdResults.rtReading = new FIO2_RealTimeReading();
                ((FIO2_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).Fio2.Diagnostic = ulTmp;
            }
            string sLog = StringBitHelper.DecodeBitMask(ulTmp, DiagnosticDescriptionExplorerMiniDL, ',');
            return string.Format("Diagnostic: {0}b [{1}]", Convert.ToString(ulTmp, 2).PadLeft(32, '0'), sLog);
        }

        static MeterDiag?[] DiagnosticExplorerMiniDL = new MeterDiag?[] {
                null,                                       //digital input 1 status
                null,                                       //digital input 2 status (if counter not enable)
                MeterDiag.Low_battery,                      //Low battery
                MeterDiag.Allarme_generico,                 //General alarm
                MeterDiag.Pressione_upstream_fuori_range,   //Alarm sensor 1
                MeterDiag.Pressione_fuori_range,            //Alarm sensor 2
                MeterDiag.Disallineamento_clock,            //RTC error (time difference > 10 minutes)
                MeterDiag.Allarme_generico,                 //Alarms logged
                MeterDiag.Allarme_non_gestito,              //Communication error
                MeterDiag.Allarme_hardware,                 //Conversion error
        };

        static string[] DiagnosticDescriptionExplorerMiniDL = new string[] {
            "digital input 1 status",
            "digital input 2 status (if counter not enable)",
            "Low battery",
            "General alarm",
            "Alarm sensor 1",
            "Alarm sensor 2",
            "RTC error (time difference > 10 minutes)",
            "Alarms logged",
            "Communication error",
            "Conversion error",
            "UNUSED",
            "UNUSED",
            "UNUSED",
            "UNUSED",
            "UNUSED",
            "UNUSED",
            "UNUSED",
            "UNUSED",
            "UNUSED",
            "UNUSED",
            "UNUSED",
            "UNUSED",
            "UNUSED",
            "UNUSED",
            "UNUSED",
            "UNUSED",
            "UNUSED",
            "UNUSED",
            "UNUSED",
            "UNUSED",
            "UNUSED",
            "UNUSED"
        };
        public override int EstraiMisure(byte[] rxBuffer, int iOffset, int Linea, FioLogParameters.VartabElement[] parameters, DateTime dtDateTimeStamp)
        {
            return base.EstraiMisureA(rxBuffer, iOffset, Linea, parameters, dtDateTimeStamp, true);
        }

        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            string sLogResult = "OK";
            FioObjectReport request = (FioObjectReport)dataPack;
            FIOObjectId tmp = request.spObject.id;
            switch (tmp)
            {
                case FIOObjectId.GSM_PhoneNumber:
                    sLogResult = Estrazione_MINI_DL_PhoneNumber(sr, request.Report, 1, 0);
                    break;
                case FIOObjectId.VersioneFirmware:
                    sLogResult = Estrazione_MINI_DL_VersioneFirmware(sr, request.Report, 1, 0);
                    break;
                //Aggiunto da verificare
                case FIOObjectId.AutonomiaBatterie:
                    sLogResult = Estrazione_MINI_DL_AutonomiaBatterie(sr, request.Report, 1, 0);
                    break;
                case FIOObjectId.CampoGSM:
                    sLogResult = Estrazione_MINI_DL_CampoGSM(sr, request.Report, 1, 0);
                    break;
                default:
                    return base.EstraiDati(dataPack, sr);
            }
            LoggerManager.Info("ID {0} - Extracted '{1}': {2}", sr.IDTLT, request.spObject.id, sLogResult);
            return true;
        }

        protected string Estrazione_MINI_DL_PhoneNumber(IStrategyResult sr, byte[] Report, byte byCanale, int iOffset)
        {
            try
            {
                string str_tmp;
                iOffset = EstraiValore(Report, iOffset, 16, out str_tmp);

                sr.CurrentDeviceConfiguration.SimData ??= new SIMDataGroup();

                sr.CurrentDeviceConfiguration.SimData.TelephoneNumber = str_tmp;
                return $"PhoneNumber: {str_tmp}";
            }
            catch (Exception ex)
            {
                return "FAIL: " + ex.Message;
            }
        }

        protected string Estrazione_MINI_DL_VersioneFirmware(IStrategyResult sr, byte[] Report, byte byCanale, int iOffset)
        {
            try
            {
                string strFwVer = string.Format("{0}.{1}/{2}.{3}", Report[0], Report[1], Report[2], Report[3]);
                sr.MeterInfo.VF = strFwVer;
                return strFwVer;
            }
            catch (Exception ex)
            {
                return "FAIL: " + ex.Message;
            }
        }
        //Simone//Aggiunte da verificare
        protected string Estrazione_MINI_DL_AutonomiaBatterie(IStrategyResult sr, byte[] Report, byte byCanale, int iOffset)
        {
            try
            {
                double _CONST_TOTAL_BATTERY_MODEM = 22064;          //TODO Correzione batteria del modem MINI DL
                if (Report.Length < 4)
                {
                    LoggerManager.Error("ID {0} - Error extracting AutonomiaBatterie: not enough byte to parse", sr.IDTLT);
                    return "FAIL";
                }
                //Le operazioni andrebbero eseguite nella classe dataManager, 
                sr.MeterInfo.BatteryModem = _CONST_TOTAL_BATTERY_MODEM - (double)((Report[0] * 256) + Report[1]);                             //MODEM Battery left (hours) 
                sr.MeterInfo.BatteryDataLogger = (Report[2] * 256) + Report[3];                                                                    //EVCD Battery left (hours) 
                return string.Format("Autonomia batteria modem: {0}, batteria device {1}", sr.MeterInfo.BatteryModem, sr.MeterInfo.BatteryDataLogger);
            }
            catch (Exception ex)
            {
                return "FAIL: " + ex.Message;
            }
        }

        protected string Estrazione_MINI_DL_CampoGSM(IStrategyResult sr, byte[] Report, byte byCanale, int iOffset)
        {
            try
            {
                if (Report.Length < 2)
                {
                    LoggerManager.Error("ID {0} - Error extracting CampoGSM: not enough byte to parse", sr.IDTLT);
                    return "FAIL";
                }
                sr.MeterInfo.RadioSignal1 = (Int16)(Report[0] * 256 + Report[1]);
                return "GSM signal level: " + sr.MeterInfo.RadioSignal1.ToString();
            }
            catch (Exception ex)
            {
                return "FAIL: " + ex.Message;
            }
        }
        // // StatoDispositivo da gestire- diagnostica doppia ?

        protected override double? CheckValidityFor(ValidityCheck validity, double Valore, OutType Grandezza, string IDTLT)
        {
            // da estendere 
            if (Valore == 0)
            {
                LoggerManager.Warn("Id {0} - Abnormal value of {1} for {2}", IDTLT, Valore, Grandezza);
                return Valore;
            }
            if (validity != ValidityCheck.Ok)
                return null;
            if (Math.Abs(Valore) < 1E-5 || Math.Abs(Valore) > 1E+10)
            {
                LoggerManager.Warn("Id {0} - Abnormal value of {1} for {2}", IDTLT, Valore, Grandezza);
                return null;
            }
            return Valore;
        }

        static readonly string[] DescrizioneEventiMiniDL = new string[] {
                        "Analogue: ",
                        "Counter: ",
                        "Digital input: (0x",
                        "Configuration change",
                        "Calibration process",
                        "Normal Operating status ON",
                        "RTC error",
                        "Communication event",
                        "HW Reset",
                        "Analogue error: ",
                        "Low Battery",
                        "General Alarm",
                        "Event logbook erase",
                        "Set date and time",
                        "Configuration data modified",
                        "Maintenance status",
                        "New fw received",
                        "New fw activated",
                        "Power off",
                        "Prog key activation",
                        "Reset historical data",
                        "Battery substitution",
                        "Warm restart",
                        "Cold restart",
                        "Operator intervention"  };

        protected override EgId.EInfoFIO GetEventDescription(ushort id, LogSource logSrc)
        {
            EgId.EInfoFIO Result;
            if (MiniDL_EventDescription.TryGetValue(id, out Result))
                return Result;
            return new EgId.EInfoFIO("[UNKNOWN EVENT]", "", EventStartEnd.NonDefinito, EgId.Unknown, true);

        }

        public static readonly Dictionary<int, EgId.EInfoFIO> MiniDL_EventDescription = new Dictionary<int, EgId.EInfoFIO>()
        {
            { 10, new EgId.EInfoFIO("Analog: Input 1","Fault threshold low", EventStartEnd.NonDefinito, EgId.Input1_FaultThresholdLow, false) },
            { 11, new EgId.EInfoFIO("Analog: Input 1","Alarm threshold low-low", EventStartEnd.NonDefinito, EgId.Input1_AlarmThresholdLowLow, false) },
            { 12, new EgId.EInfoFIO("Analog: Input 1","Alarm threshold low", EventStartEnd.NonDefinito, EgId.Input1_AlarmThresholdLow, false) },
            { 13, new EgId.EInfoFIO("Analog: Input 1","Alarm threshold high", EventStartEnd.NonDefinito, EgId.Input1_AlarmThresholdHigh, false) },
            { 14, new EgId.EInfoFIO("Analog: Input 1","Alarm threshold high-high", EventStartEnd.NonDefinito, EgId.Input1_AlarmThresholdHighHigh, false) },
            { 15, new EgId.EInfoFIO("Analog: Input 1","Fault threshold high", EventStartEnd.NonDefinito, EgId.Input1_FaultThresholdHigh, false) },
            { 16, new EgId.EInfoFIO("Analog: Input 1","Threshold max range", EventStartEnd.NonDefinito, EgId.Input1_ThresholdMaxRange, false) },
            { 20, new EgId.EInfoFIO("Analog: Input 2","Fault threshold low", EventStartEnd.NonDefinito, EgId.Input2_FaultThresholdLow, false) },
            { 21, new EgId.EInfoFIO("Analog: Input 2","Alarm threshold low-low", EventStartEnd.NonDefinito, EgId.Input2_AlarmThresholdLowLow, false) },
            { 22, new EgId.EInfoFIO("Analog: Input 2","Alarm threshold low", EventStartEnd.NonDefinito, EgId.Input2_AlarmThresholdLow, false) },
            { 23, new EgId.EInfoFIO("Analog: Input 2","Alarm threshold high", EventStartEnd.NonDefinito, EgId.Input2_AlarmThresholdHigh, false) },
            { 24, new EgId.EInfoFIO("Analog: Input 2","Alarm threshold high-high", EventStartEnd.NonDefinito, EgId.Input2_AlarmThresholdHighHigh, false) },
            { 25, new EgId.EInfoFIO("Analog: Input 2","Fault threshold high", EventStartEnd.NonDefinito, EgId.Input2_FaultThresholdHigh, false) },
            { 26, new EgId.EInfoFIO("Analog: Input 2","Threshold max range", EventStartEnd.NonDefinito, EgId.Input2_ThresholdMaxRange, false) },
            { 1030, new EgId.EInfoFIO("Counter: Station gross volume totalizer","Fault threshold low", EventStartEnd.NonDefinito, EgId.StationGrossVolumeTotalizer_FaultThresholdLow, false) },
            { 1031, new EgId.EInfoFIO("Counter: Station gross volume totalizer","Alarm threshold low-low", EventStartEnd.NonDefinito, EgId.StationGrossVolumeTotalizer_AlarmThresholdLowLow, false) },
            { 1032, new EgId.EInfoFIO("Counter: Station gross volume totalizer","Alarm threshold low", EventStartEnd.NonDefinito, EgId.StationGrossVolumeTotalizer_AlarmThresholdLow, false) },
            { 1033, new EgId.EInfoFIO("Counter: Station gross volume totalizer","Alarm threshold high", EventStartEnd.NonDefinito, EgId.StationGrossVolumeTotalizer_AlarmThresholdHigh, false) },
            { 1034, new EgId.EInfoFIO("Counter: Station gross volume totalizer","Alarm threshold high-high", EventStartEnd.NonDefinito, EgId.StationGrossVolumeTotalizer_AlarmThresholdHighHigh, false) },
            { 1035, new EgId.EInfoFIO("Counter: Station gross volume totalizer","Fault threshold high", EventStartEnd.NonDefinito, EgId.StationGrossVolumeTotalizer_FaultThresholdHigh, false) },
            { 1040, new EgId.EInfoFIO("Counter: Station net volume totalizer","Fault threshold low", EventStartEnd.NonDefinito, EgId.StationNetVolumeTotalizer_FaultThresholdLow, false) },
            { 1041, new EgId.EInfoFIO("Counter: Station net volume totalizer","Alarm threshold low-low", EventStartEnd.NonDefinito, EgId.StationNetVolumeTotalizer_AlarmThresholdLowLow, false) },
            { 1042, new EgId.EInfoFIO("Counter: Station net volume totalizer","Alarm threshold low", EventStartEnd.NonDefinito, EgId.StationNetVolumeTotalizer_AlarmThresholdLow, false) },
            { 1043, new EgId.EInfoFIO("Counter: Station net volume totalizer","Alarm threshold high", EventStartEnd.NonDefinito, EgId.StationNetVolumeTotalizer_AlarmThresholdHigh, false) },
            { 1044, new EgId.EInfoFIO("Counter: Station net volume totalizer","Alarm threshold high-high", EventStartEnd.NonDefinito, EgId.StationNetVolumeTotalizer_AlarmThresholdHighHigh, false) },
            { 1045, new EgId.EInfoFIO("Counter: Station net volume totalizer","Fault threshold high", EventStartEnd.NonDefinito, EgId.StationNetVolumeTotalizer_FaultThresholdHigh, false) },
            { 1050, new EgId.EInfoFIO("Counter: Station error gross volume totalizer","Fault threshold low", EventStartEnd.NonDefinito, EgId.StationErrorGrossVolumeTotalizer_FaultThresholdLow, false) },
            { 1051, new EgId.EInfoFIO("Counter: Station error gross volume totalizer","Alarm threshold low-low", EventStartEnd.NonDefinito, EgId.StationErrorGrossVolumeTotalizer_AlarmThresholdLowLow, false) },
            { 1052, new EgId.EInfoFIO("Counter: Station error gross volume totalizer","Alarm threshold low", EventStartEnd.NonDefinito, EgId.StationErrorGrossVolumeTotalizer_AlarmThresholdLow, false) },
            { 1053, new EgId.EInfoFIO("Counter: Station error gross volume totalizer","Alarm threshold high", EventStartEnd.NonDefinito, EgId.StationErrorGrossVolumeTotalizer_AlarmThresholdHigh, false) },
            { 1054, new EgId.EInfoFIO("Counter: Station error gross volume totalizer","Alarm threshold high-high", EventStartEnd.NonDefinito, EgId.StationErrorGrossVolumeTotalizer_AlarmThresholdHighHigh, false) },
            { 1055, new EgId.EInfoFIO("Counter: Station error gross volume totalizer","Fault threshold high", EventStartEnd.NonDefinito, EgId.StationErrorGrossVolumeTotalizer_FaultThresholdHigh, false) },
            { 2000, new EgId.EInfoFIO("Digital: input #1", "Digital input changed status", EventStartEnd.NonDefinito, EgId.AllarmeIngressoDigitale1, false) },
            { 2001, new EgId.EInfoFIO("Digital: input #2", "Digital input changed status", EventStartEnd.NonDefinito, EgId.AllarmeIngressoDigitale2, false) },
            { 2002, new EgId.EInfoFIO("Digital: input #3", "Digital input changed status", EventStartEnd.NonDefinito, EgId.AllarmeIngressoDigitale3, false) },
            { 2003, new EgId.EInfoFIO("Digital: input #4", "Digital input changed status", EventStartEnd.NonDefinito, EgId.AllarmeIngressoDigitale4, false) },
            { 2004, new EgId.EInfoFIO("Digital: input #5", "Digital input changed status", EventStartEnd.NonDefinito, EgId.AllarmeIngressoDigitale5, false) },
            { 2005, new EgId.EInfoFIO("Digital: input #6", "Digital input changed status", EventStartEnd.NonDefinito, EgId.AllarmeIngressoDigitale6, false) },
            { 3000, new EgId.EInfoFIO("Configuration change","0003", EventStartEnd.NonDefinito, EgId.ConfigurationChange, false) },
            { 4000, new EgId.EInfoFIO("Calibration process","0004", EventStartEnd.NonDefinito, EgId.StartCalibration, false) },
            { 5000, new EgId.EInfoFIO("Normal Operating status ON","0005", EventStartEnd.NonDefinito, EgId.NormalOperatingStatusON, false) },
            { 6000, new EgId.EInfoFIO("RTC error","0006", EventStartEnd.NonDefinito, EgId.RTCError, false) },
            { 7000, new EgId.EInfoFIO("Communication event","Switch on failure", EventStartEnd.NonDefinito, EgId.SwitchOnFailure, false) },
            { 7010, new EgId.EInfoFIO("Communication event","SIM missing or not working", EventStartEnd.NonDefinito, EgId.SIMMissingOrNotWorking, false) },
            { 7020, new EgId.EInfoFIO("Communication event","SIM CCID not approved", EventStartEnd.NonDefinito, EgId.SIMCCIDNotApproved, false) },
            { 7030, new EgId.EInfoFIO("Communication event","PIN missing", EventStartEnd.NonDefinito, EgId.PINMissing, false) },
            { 7040, new EgId.EInfoFIO("Communication event","PIN wrong", EventStartEnd.NonDefinito, EgId.PINWrong, false) },
            { 7050, new EgId.EInfoFIO("Communication event","PUK required", EventStartEnd.NonDefinito, EgId.PUKRequired, false) },
            { 7060, new EgId.EInfoFIO("Communication event","Registration failed", EventStartEnd.NonDefinito, EgId.RegistrationFailed, false) },
            { 7070, new EgId.EInfoFIO("Communication event","GSM network signal low", EventStartEnd.NonDefinito, EgId.GSMNetworkSignalLow, false) },
            { 7080, new EgId.EInfoFIO("Communication event","Outgoing calls terminated without EOC", EventStartEnd.NonDefinito, EgId.OutgoingCallsTerminatedWithoutEOC, false) },
            { 7090, new EgId.EInfoFIO("Communication event","SMS dispatch error", EventStartEnd.NonDefinito, EgId.FallimentoInvioSMS, false) },
            { 8000, new EgId.EInfoFIO("HW Reset","0008", EventStartEnd.NonDefinito, EgId.ResetApparato, false) },
            { 9010, new EgId.EInfoFIO("Analogue error: Input 1","Input 1", EventStartEnd.NonDefinito, EgId.AnalogueErrorInput1, false) },
            { 9020, new EgId.EInfoFIO("Analogue error: Input 2","Input 2", EventStartEnd.NonDefinito, EgId.AnalogueErrorInput2, false) },
            { 9030, new EgId.EInfoFIO("Analogue error: Station gross volume totalizer","Station gross volume totalizer", EventStartEnd.NonDefinito, EgId.AnalogueErrorStationGrossVolumeTotalizer, false) },
            { 9040, new EgId.EInfoFIO("Analogue error: Station net volume totalizer","Station net volume totalizer", EventStartEnd.NonDefinito, EgId.AnalogueErrorStationNetVolumeTotalizer, false) },
            { 9050, new EgId.EInfoFIO("Analogue error: Station error gross volume totalizer","Station error gross volume totalizer", EventStartEnd.NonDefinito, EgId.AnalogueErrorStationErrorGrossVolumeTotalizer, false) },
            { 10000, new EgId.EInfoFIO("Low Battery","000A", EventStartEnd.NonDefinito, EgId.BatteriaSottoLivelloCritico, false) },
            { 11000, new EgId.EInfoFIO("General Alarm","000B", EventStartEnd.NonDefinito, EgId.ErroreGenerico, false) },
            { 12000, new EgId.EInfoFIO("Event logbook erase","000C", EventStartEnd.NonDefinito, EgId.EventLogbookErase, false) },
            { 13000, new EgId.EInfoFIO("Set date and time","000D", EventStartEnd.NonDefinito, EgId.SetDateAndTime, false) },
            { 14000, new EgId.EInfoFIO("Configuration data modified","000E", EventStartEnd.NonDefinito, EgId.ConfigurationDataModified, false) },
            { 15000, new EgId.EInfoFIO("Maintenance status","000F", EventStartEnd.NonDefinito, EgId.MaintenanceStatus, false) },
            { 16000, new EgId.EInfoFIO("New fw received","0010", EventStartEnd.NonDefinito, EgId.NewFwReceived, false) },
            { 17000, new EgId.EInfoFIO("New fw activated","0011", EventStartEnd.NonDefinito, EgId.NewFwActivated, false) },
            { 18000, new EgId.EInfoFIO("Power off","0012", EventStartEnd.NonDefinito, EgId.PowerOff, false) },
            { 19000, new EgId.EInfoFIO("Prog key activation","0013", EventStartEnd.NonDefinito, EgId.ProgKeyActivation, false) },
            { 20000, new EgId.EInfoFIO("Reset historical data","0014", EventStartEnd.NonDefinito, EgId.ResetHistoricalData, false) },
            { 21000, new EgId.EInfoFIO("Battery substitution","0015", EventStartEnd.NonDefinito, EgId.BatterySubstitution, false) },
            { 22000, new EgId.EInfoFIO("Warm restart","0016", EventStartEnd.NonDefinito, EgId.WarmRestart, false) },
            { 23000, new EgId.EInfoFIO("Cold restart","0017", EventStartEnd.NonDefinito, EgId.ColdRestart, false) },
            { 24000, new EgId.EInfoFIO("Operator intervention","0018", EventStartEnd.NonDefinito, EgId.OperatorIntervention, false) },
        };
    }
}
