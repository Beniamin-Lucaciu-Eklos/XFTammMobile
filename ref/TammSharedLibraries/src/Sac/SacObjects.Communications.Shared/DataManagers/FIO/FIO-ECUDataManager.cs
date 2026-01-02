using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class FIO_ECUDataManager : MeasureStorageDataManager
    {
        //public TimeHelper TimeBase;

        /// <summary>
        /// Oggetti utilizzati per memorizzare i coefficienti di conversione AD letti ogni volta sul dispositivo
        /// </summary>
        class PercentValue
        {
            public PercentValue(float fOffset, float fMulti)
            {
                Offset = fOffset;
                Multiplier = fMulti;
            }
            float Offset, Multiplier;
            public double Decode(double x)
            {
                return x * Multiplier / 10000 + Offset;
            }
            public double Encode(double x)
            {
                return (x - Offset) * 10000 / Multiplier;
            }

        }
        PercentValue percentPressionUP, percentPressionDW, percentTemperature;

        protected ushort INVALIDITY_BIT_MASK;
        protected int PAR_SAC_ADDRESS_MAX_LEN;

        public FIO_ECUDataManager(TimeSpan OFG, TimeZoneHelper.Zone ZoneCode, bool? DSTAutomaticHandling)
            : base(OFG, ZoneCode, DSTAutomaticHandling)
        {
            INVALIDITY_BIT_MASK = 0x0A00;
            PAR_SAC_ADDRESS_MAX_LEN = 16;
        }

        private static byte GetLineIndex(FIOChannel channel)
        {
            switch (channel)
            {
                case FIOChannel.Default:
                    return 1;
                case FIOChannel.Common:
                    return 0;
                case FIOChannel.Line1:
                    return 1;
                case FIOChannel.Line2:
                    return 2;
                default:
                    throw new Exception("Not implemented yet");
            }
        }

        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            FioObjectReport request = (FioObjectReport)dataPack;
            string sLogResult = "OK";
            ushort usTmp;
            //uint uiTmp;
            float fTmp;
            int iOffset = 0;

            byte byCanale = GetLineIndex(request.spObject.channel); //0,1,2
            FIOObjectId tmp = request.spObject.id;
            switch (tmp)
            {
                case FIOObjectId.QLim:
                    EstraiValore(request.Report, 0, out fTmp);
                    LoggerManager.Error("ID {0} - Letto il valore QLim ma non so dove metterlo", sr.IDTLT);
                    break;
                case FIOObjectId.Qb:
                    sLogResult = Estrazione_Qb(sr, request.Report, byCanale, 0);
                    break;
                case FIOObjectId.P_SetPoint:
                    sLogResult = Estrazione_P_Setpoint(sr, request.Report, byCanale, 0);
                    break;
                case FIOObjectId.Counters:
                    sLogResult = Estrazione_Counters(sr, request.Report, byCanale, 0);
                    break;
                case FIOObjectId.LIM_status:
                    sLogResult = Estrazione_LIM_Status(sr, request.Report, byCanale, 0);
                    break;
                case FIOObjectId.MOD_status:
                    sLogResult = Estrazione_MOD_status(sr, request.Report, byCanale, 0);
                    break;
                case FIOObjectId.ParRemote:
                    sLogResult = Estrazione_ParRemote(sr, request.Report, byCanale, 0);
                    break;
                case FIOObjectId.ParCompensation:
                    sLogResult = Estrazione_ParCompensation(sr, request.Report, byCanale, 0);
                    break;
                case FIOObjectId.ParProfileDay1Get:
                    //EstraiDatiProfiloGiorno(0, request.Report, (FIOECUConf)sr.CurrentDeviceConfiguration);
                    Estrazione_ParProfileDay(0, sr, request.Report, byCanale, 0);
                    break;
                case FIOObjectId.ParProfileDay2Get:
                    //EstraiDatiProfiloGiorno(1, request.Report, (FIOECUConf)sr.CurrentDeviceConfiguration);
                    Estrazione_ParProfileDay(1, sr, request.Report, byCanale, 0);
                    break;
                case FIOObjectId.ParProfileDay3Get:
                    //EstraiDatiProfiloGiorno(2, request.Report, (FIOECUConf)sr.CurrentDeviceConfiguration);
                    Estrazione_ParProfileDay(2, sr, request.Report, byCanale, 0);
                    break;
                case FIOObjectId.ParProfileDay4Get:
                    //EstraiDatiProfiloGiorno(3, request.Report, (FIOECUConf)sr.CurrentDeviceConfiguration);
                    Estrazione_ParProfileDay(3, sr, request.Report, byCanale, 0);
                    break;
                case FIOObjectId.ParProfileDay5Get:
                    //EstraiDatiProfiloGiorno(4, request.Report, (FIOECUConf)sr.CurrentDeviceConfiguration);
                    Estrazione_ParProfileDay(4, sr, request.Report, byCanale, 0);
                    break;
                case FIOObjectId.ParProfileDay6Get:
                    //EstraiDatiProfiloGiorno(5, request.Report, (FIOECUConf)sr.CurrentDeviceConfiguration);
                    Estrazione_ParProfileDay(5, sr, request.Report, byCanale, 0);
                    break;
                case FIOObjectId.ParProfileDay7Get:
                    //EstraiDatiProfiloGiorno(6, request.Report, (FIOECUConf)sr.CurrentDeviceConfiguration);
                    Estrazione_ParProfileDay(6, sr, request.Report, byCanale, 0);
                    break;
                case FIOObjectId.ParLimitation:
                    sLogResult = Estrazione_ParLimitation(sr, request.Report, byCanale, 0);
                    break;
                case FIOObjectId.ParCommons:
                    sLogResult = Estrazione_ParCommons(sr, request.Report, byCanale, 0);
                    break;
                case FIOObjectId.ParRemoteShtdwn:
                    sLogResult = Estrazione_ParRemoteShtdwn(sr, request.Report, byCanale, 0);
                    break;
                case FIOObjectId.ParFlowMeasure1:
                    sLogResult = Estrazione_ParFlowMeasure1(sr, request.Report, byCanale, 0);
                    break;
                case FIOObjectId.ParFlowMeasure2:
                    sLogResult = Estrazione_ParFlowMeasure2(sr, request.Report, byCanale, 0);
                    break;
                case FIOObjectId.ParPatrols:
                    if ((((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterPatrols == null))
                        ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterPatrols = new FIOECUConf.ParPatrol();
                    iOffset = EstraiValore(request.Report, iOffset, out ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterPatrols.Frequency);
                    iOffset = EstraiValore(request.Report, iOffset, out ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterPatrols.Number);
                    iOffset = EstraiValore(request.Report, iOffset, out ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterPatrols.MinutesInterval);
                    iOffset = EstraiValore(request.Report, iOffset, out ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterPatrols.Day);
                    iOffset = EstraiValore(request.Report, iOffset, out ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterPatrols.Hour);
                    iOffset = EstraiValore(request.Report, iOffset, out ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterPatrols.Minute);
                    break;
                case FIOObjectId.ParSacAddress:
                    if ((((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterRifTel == null))
                        ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterRifTel = new FIOECUConf.ParRifTel();
                    sLogResult = Encoding.ASCII.GetString(request.Report, 0, PAR_SAC_ADDRESS_MAX_LEN).Replace("\0", string.Empty);
                    ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterRifTel.SacAddress = sLogResult.Trim();
                    break;
                case FIOObjectId.VersioneFirmware:
                    //case FIOObjectId.FirmwareVersion:
                    sLogResult = Estrazione_VersioneFirmware(sr, request.Report, byCanale, 0);
                    break;
                case FIOObjectId.VersioneProtocollo:
                    //EstraiValore(request.Report, 0, out usTmp);
                    //sr.MeterInfo.VS_PRO = usTmp.ToString();
                    //sLogResult = sr.MeterInfo.VS_PRO;
                    break;
                case FIOObjectId.AutonomiaBatterie:
                    EstraiValore(request.Report, 0, out usTmp);
                    sr.MeterInfo.BatteryModem = usTmp * 24 * 30; //Dato in mesi da passare in ore
                    EstraiValore(request.Report, 2, out usTmp);
                    //if (response.GetWord(1) == 1)
                    if (usTmp == 1)
                        sr.MeterInfo.BatteryModem = 9999999 + sr.MeterInfo.BatteryModem; //Alimentazione esterna presente
                    sLogResult = sr.MeterInfo.BatteryModem.ToString();
                    //Real Time
                    if (sr.InternalInfo.rtData != null)
                        //lock (sr.InternalInfo.rtData.rtdResultsLock)
                        ((FIO1_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).PeCD.uiOreAutonomiaBatterie = (uint)sr.MeterInfo.BatteryModem;
                    break;
                case FIOObjectId.CampoGSM:
                    sLogResult = Estrazione_CampoGSM(sr, request.Report, byCanale, 0);
                    break;
                case FIOObjectId.StatusPeCD:
                    sLogResult = Estrazione_StatusPeCD(sr, request.Report, byCanale, 0);
                    break;
                case FIOObjectId.StatusECU:
                    EstraiValore(request.Report, 0, out usTmp);
                    sr.DiagnosticInformation.AddRange(StringBitHelper.BitmappedFlagsToList(usTmp, DiagnosticECU));
                    sLogResult = Convert.ToString(usTmp, 2).PadLeft(16, '0');
                    //Real Time
                    if (sr.InternalInfo.rtData != null)
                        //lock (sr.InternalInfo.rtData.rtdResultsLock)
                        ((FIO1_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).ECUn[byCanale - 1].StatusECU = usTmp;
                    break;
                case FIOObjectId.Diagnostic:
                    sLogResult = Estrazione_Diagnostic(sr, request.Report, byCanale, 0);
                    break;
                case FIOObjectId.MaintenanceStatus:
                    sLogResult = Estrazione_MaintenanceStatus(sr, request.Report, byCanale, 0);
                    break;
                case FIOObjectId.EventRecord:
                case FIOObjectId.AlarmRecord:
                    List<MeterEvent> melGenerica = (request.spObject.id == FIOObjectId.EventRecord) ? sr.Events : sr.AlarmEvent;
                    //Attenzione, questo oggetto può essere richiesto anche in forma di vettore, occorre verificare che il buffer sia esaurito prima di ritornare
                    if (melGenerica == null)
                        melGenerica = new List<MeterEvent>();
                    int iCnt = 0;
                    MeterEvent meV;
                    while (iOffset < request.Length)
                    {
                        iOffset = EstraiValore(request.Report, iOffset, out meV);
                        if (meV != null)
                        {
                            melGenerica.Add(meV);
                            iCnt++;
                        }
                        else
                        {
                            LoggerManager.Error("ID {0} - Unable to extract {1}", sr.IDTLT, request.spObject.id);
                            return false;
                        }
                    }
                    sLogResult = iCnt.ToString() + " events/alarms";
                    break;
                case FIOObjectId.Rec_Analog_In:
                    sLogResult = Estrazione_Rec_Analog_In(sr, request.Report, byCanale, 0);
                    break;
                case FIOObjectId.DigICurrentValue:
                    sLogResult = Estrazione_DigICurrentValue(sr, request.Report, byCanale, 0);
                    break;
                case FIOObjectId.Rec_All_Ai:
                    sLogResult = Estrazione_Rec_All_Ai(sr, request.Report, byCanale, 0);
                    break;
                //Macro blocchi per velocizzare la lettura RealTime24 =|=|=|=|=|=|=|=|=|=|=|=|=|=|=|=|=|=|=|=|=|=|=|=|=|=|=|=|=|=|=|=|=|=|=|=|=|=|=|=|=|=|=|=|=
                case FIOObjectId.RtMacroBlock7:
                    sLogResult = "BLOCK -> ";
                    sLogResult += Estrazione_ParRemoteShtdwn(sr, request.Report, byCanale, 2) + "/";
                    sLogResult += Estrazione_Diagnostic(sr, request.Report, byCanale, 4) + "/";
                    sLogResult += Estrazione_MOD_status(sr, request.Report, byCanale, 6) + "/";
                    sLogResult += Estrazione_P_Setpoint(sr, request.Report, byCanale, 16) + "/";
                    sLogResult += Estrazione_Qb(sr, request.Report, byCanale, 28) + "/";
                    sLogResult += Estrazione_LIM_Status(sr, request.Report, byCanale, 32);
                    break;
                case FIOObjectId.RtMacroBlock2:
                    sLogResult = "BLOCK -> ";
                    sLogResult = Estrazione_RtMacroBlock2(sr, request.Report, byCanale); //con overrun per fio2
                    break;
                default:
                    LoggerManager.Info("ID {0} - Unknown Object Identifier '{1}'", sr.IDTLT, request.spObject.id);
                    return false;
            }
            LoggerManager.Info("ID {0} - Extracted '{1}': {2}", sr.IDTLT, request.spObject.id, sLogResult);
            return true;
        }

        #region Estrazioni specifiche per registri ------------------------------------------------

        protected virtual string Estrazione_CampoGSM(IStrategyResult sr, byte[] Report, byte byCanale, int offset)
        {
            UInt16 usTmp;
            EstraiValore(Report, 0, out usTmp);
            sr.MeterInfo.RadioSignal1 = RadioLevel.ConvertCSQ((byte)usTmp);
            //MeterTableDEC mt = new MeterTableDEC();         //TODO ma vale la pena creare una Table per il solo campo GSM? Per ora Sì!
            //mt.Tipo = TipoTable.TableDEC;
            //mt.DataS = DateTime.Now;
            //mt.CampoGSM = (double)usTmp * 2 - 113;
            ////annullo i valori che non conosco
            //mt.CoefficienteDiCompressibilitaCheck = ValidityCheck.Null;
            //mt.FattoreDiConversioneCheck = ValidityCheck.Null; 
            //mt.PortataIstantaneaCorrettaCheck = ValidityCheck.Null;
            //mt.PortataIstantaneaLordaCheck = ValidityCheck.Null;
            //mt.PressioneAssolutaDiMisuraCheck = ValidityCheck.Null;
            //mt.TemperaturaAssolutaDiMisuraCheck = ValidityCheck.Null;
            //mt.TotalizzatoreVolumiCorrettiCheck = ValidityCheck.Null;
            //mt.TotalizzatoreVolumiLordiCheck = ValidityCheck.Null;
            //mt.TotalizzatoreVolumiLordiInAllarmeCheck = ValidityCheck.Null;
            //sr.StTable.Add(mt);

            //Real Time
            if (sr.InternalInfo.rtData != null)
            {
                if (sr.InternalInfo.rtData.rtdResults.rtReading.GetType() == typeof(FIO1_RealTimeReading))
                    ((FIO1_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).PeCD.usGSMSignalStrength = usTmp;
                if (sr.InternalInfo.rtData.rtdResults.rtReading.GetType() == typeof(FIO2_RealTimeReading))
                    ((FIO2_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).Fio2.usGSMSignalStrength = usTmp;
            }
            return sr.MeterInfo.RadioSignal1.ToString();
        }

        protected virtual string Estrazione_StatusPeCD(IStrategyResult sr, byte[] Report, byte byCanale, int offset)
        {
            UInt32 uiTmp;
            EstraiValore(Report, 0, out uiTmp);
            //Devo eseguire lo SWAP delle WORD perchè è stata prodotta una documetazone per l'MDM a WORD invertite :-)
            uiTmp = (uiTmp >> 16) | (uiTmp << 16);
            sr.DiagnosticInformation.AddRange(StringBitHelper.BitmappedFlagsToList(uiTmp, DiagnosticPeCD));
            //Real Time
            if (sr.InternalInfo.rtData != null)
                ((FIO1_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).PeCD.uiStatusPeCD = uiTmp;
            return "OK " + Convert.ToString(uiTmp, 2).PadLeft(32, '0');
        }

        //In caso di più moduli le corrispondenti versioni FW vengono divise per canale (P&CD/ECU1/ECU2)
        protected virtual string Estrazione_VersioneFirmware(IStrategyResult sr, byte[] Report, byte byCanale, int offset)
        {
            string[] VersioneModulo = new string[0];
            if (!string.IsNullOrEmpty(sr.MeterInfo.VF))
                VersioneModulo = sr.MeterInfo.VF.Split('/');
            ushort usTmp;
            EstraiValore(Report, 0, out usTmp);
            if (byCanale >= VersioneModulo.Length)
            {
                string[] tmp = new string[byCanale + 1];
                for (int i = 0; i < VersioneModulo.Length; i++)
                {
                    tmp[i] = VersioneModulo[i];
                }
                VersioneModulo = tmp;
            }
            VersioneModulo[byCanale] = usTmp.ToString();
            sr.MeterInfo.VF = string.Join("/", VersioneModulo);
            return "OK " + sr.MeterInfo.VF;
        }

        protected virtual string Estrazione_Diagnostic(IStrategyResult sr, byte[] Report, byte byCanale, int offset)
        {
            ushort usTmp;
            if (EstraiValore(Report, offset, out usTmp) == 0)
                return "FAIL";
            sr.DiagnosticInformation.AddRange(StringBitHelper.BitmappedFlagsToList(usTmp, DiagnosticSystemECU));
            sr.DiagnosticInformation = sr.DiagnosticInformation.Distinct().ToList();    //Rimozione elementi duplicati che si presentano regolarmente quando il metodo è ustato nella RT
            //Real Time
            if (sr.InternalInfo.rtData != null)  //Non c'è bisogno di lock perché la copia è locale
                ((FIO1_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).ECUn[byCanale - 1].DiagECU = usTmp;
            return "OK " + Convert.ToString(usTmp, 2).PadLeft(16, '0');
        }

        protected virtual string Estrazione_MaintenanceStatus(IStrategyResult sr, byte[] Report, byte byCanale, int offset)
        {
            return string.Empty;
        }

        protected virtual string Estrazione_ParFlowMeasure1(IStrategyResult sr, byte[] Report, byte byCanale, int iOffset)
        {
            try
            {
                if (((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterFlowMeasure == null)
                    ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterFlowMeasure = new FIOECUConf.ParFlowMeasure();
                FIOECUConf.ParFlowMeasure ptr = ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterFlowMeasure;
                iOffset = EstraiValore(Report, iOffset, out ptr.RelDens);
                iOffset = EstraiValore(Report, iOffset, out ptr.Kf_1);
                iOffset = EstraiValore(Report, iOffset, out ptr.MIS_SetCmd);
                iOffset = EstraiValore(Report, iOffset, 16, out ptr.TipoReg1);
                iOffset = EstraiValore(Report, iOffset, out ptr.RegTypeId);
                return string.Format("OK: RelDens {0}; Kf_1 {1}; MIS_SetCmd {2}; TipoReg1 {3}; RegTypeId {4}",
                    ptr.RelDens,
                    ptr.Kf_1,
                    ptr.MIS_SetCmd,
                    ptr.TipoReg1,
                    ptr.RegTypeId);
            }
            catch (Exception ex)
            {
                return "FAIL: " + ex.Message;
            }
        }

        protected virtual string Estrazione_ParFlowMeasure2(IStrategyResult sr, byte[] Report, byte byCanale, int iOffset)
        {
            try
            {
                if (((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterFlowMeasure == null)
                    ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterFlowMeasure = new FIOECUConf.ParFlowMeasure();
                iOffset = EstraiValore(Report, iOffset, out ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterFlowMeasure.PresChannel1);
                return "OK PresChannel1: " + ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterFlowMeasure.PresChannel1.ToString();
            }
            catch (Exception ex)
            {
                return "FAIL: " + ex.Message;
            }
        }

        protected string Estrazione_ParRemote(IStrategyResult sr, byte[] Report, byte byCanale, int iOffset)
        {
            try
            {
                ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterRemote = new FIOECUConf.ParRemote();
                EstraiValore(Report, iOffset, out ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterRemote.SetPoint);
                return "OK: SetPoint " + ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterRemote.SetPoint.ToString();
            }
            catch (Exception ex)
            {
                return "FAIL: " + ex.Message;
            }
        }

        private static string Estrazione_MOD_status(IStrategyResult sr, byte[] Report, byte byCanale, int offset)
        {
            ushort usTmp;
            EstraiValore(Report, offset, out usTmp);
            //Real Time
            ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterModulationStyle = new FIOECUConf.ParModulationStyle();
            ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterModulationStyle.MOD_status = usTmp;
            return "OK " + MapOperativeStatus(usTmp);
        }
        private static string MapOperativeStatus(UInt16 usStatus)
        {
            string sResult;
            switch (usStatus & 0x7F)
            {
                case 0:
                    sResult = "Idle";
                    break;
                case 1:
                    sResult = "Remote";
                    break;
                case 2:
                    sResult = "Profiling";
                    break;
                case 3:
                    sResult = "Compensation";
                    break;
                default:
                    sResult = "UNKNOWN";
                    break;
            }
            if ((usStatus & 0x80) != 0)
                sResult += " + BackPressure functionality";
            return sResult;
        }

        protected string Estrazione_ParCompensation(IStrategyResult sr, byte[] Report, byte byCanale, int iOffset)
        {
            try
            {
                ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterCompensation = new FIOECUConf.ParCompensation();
                iOffset = EstraiValore(Report, iOffset, out ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterCompensation.Flow);
                for (int i = 0; i < 10; i++)
                    iOffset = EstraiValore(Report, iOffset, out ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterCompensation.Pressure[i]);
                return "OK";
            }
            catch (Exception ex)
            {
                return "FAIL: " + ex.Message;
            }
        }

        protected string Estrazione_P_Setpoint(IStrategyResult sr, byte[] Report, byte byCanale, int offset)
        {
            float fTmp;

            if (EstraiValore(Report, offset, out fTmp) == 0)
            {
                return "FAIL";
            }
            //Real Time
            if (sr.InternalInfo.rtData != null)
            {
                if (sr.InternalInfo.rtData.rtdResults.rtReading.GetType() == typeof(FIO1_RealTimeReading))
                    ((FIO1_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).ECUn[byCanale - 1].P_SetPoint = fTmp;
                if (sr.InternalInfo.rtData.rtdResults.rtReading.GetType() == typeof(FIO2_RealTimeReading))
                    ((FIO2_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).Fio2.P_SetPoint = fTmp;
            }
            return "OK " + fTmp.ToString("0.000");
        }

        protected virtual string Estrazione_ParLimitation(IStrategyResult sr, byte[] Report, byte byCanale, int iOffset)
        {
            try
            {
                if (((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterFlowLimitation == null)
                    ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterFlowLimitation = new FIOECUConf.ParFlowLimitation();
                FIOECUConf.ParFlowLimitation ptr = ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterFlowLimitation;
                iOffset = EstraiValore(Report, iOffset, out ptr.LIM_Mode);
                if (!EstraiValore(Report, ref iOffset, out ptr.QLim))        //Float
                    return "Fail extracting QLim";
                if (!EstraiValore(Report, ref iOffset, out ptr.DeadBand))    //Float
                    return "Fail extracting DeadBand";
                if (!EstraiValore(Report, ref iOffset, out ptr.InsBand))     //Float
                    return "Fail extracting InsBand";
                if (!EstraiValore(Report, ref iOffset, out ptr.Pmin))        //Float
                    return "Fail extracting Pmin";
                float fTmp;
                if (!EstraiValore(Report, ref iOffset, out fTmp))            //Float
                    return "Fail extracting TrqSecondi";
                ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterFlowLimitation.TrqSecondi = (UInt32)fTmp;
                if (!EstraiValore(Report, ref iOffset, out fTmp))            //Float
                    return "Fail extracting TmaxQsecondi";
                ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterFlowLimitation.TmaxQsecondi = (UInt32)fTmp;
                return string.Format("OK Par Flow: {0}, QLim {1}, DeadBand {2}, InsBand {3}, Pmin {4}",
                    ptr.LIM_Mode,
                    ptr.QLim,
                    ptr.DeadBand,
                    ptr.InsBand,
                    ptr.Pmin);
            }
            catch (Exception ex)
            {
                return "FAIL extracting Flow Limitation Parameter: " + ex.Message;
            }
        }

        protected virtual string Estrazione_ParRemoteShtdwn(IStrategyResult sr, byte[] Report, byte byCanale, int offset)
        {
            ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterRemoteShtdwn = new FIOECUConf.ParRemoteShtdwn();
            offset = EstraiValore(Report, offset, out ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterRemoteShtdwn.IPI_mod);
            if (offset == 0)
                return "FAIL";

            ((FIOECUConf)sr.CurrentDeviceConfiguration).FIO_mode = ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterRemoteShtdwn.IPI_mod; //Nel FIO1 lo shutdown è compreso nel FIO_mode
            return "OK ParRemoteShtdwn: 0x" + ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterRemoteShtdwn.IPI_mod.ToString("X4");
        }

        protected virtual string Estrazione_Counters(IStrategyResult sr, byte[] Report, byte byCanale, int iOffset)
        {
            UInt16 usTmp;
            float fTmp;
            string sLog = string.Empty;
            if (sr.InternalInfo.rtData != null)
            //lock (sr.InternalInfo.rtData.rtdResultsLock)
            {
                iOffset = EstraiValore(Report, 0, out usTmp);
                ((FIO1_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).ECUn[byCanale - 1].CntUp = usTmp;
                sLog = usTmp.ToString();
                iOffset = EstraiValore(Report, iOffset, out usTmp);
                ((FIO1_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).ECUn[byCanale - 1].CntDown = usTmp;
                sLog += "/" + usTmp.ToString();
                iOffset = EstraiValore(Report, iOffset, out fTmp);
                ((FIO1_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).ECUn[byCanale - 1].CntCom = fTmp;
                sLog += "/" + fTmp.ToString();
            }
            return "OK " + sLog;
        }

        protected virtual string Estrazione_LIM_Status(IStrategyResult sr, byte[] Report, byte byCanale, int offset)
        {
            ushort usTmp;
            if (EstraiValore(Report, offset, out usTmp) == 0)
                return "FAIL";
            //Real Time
            if (sr.InternalInfo.rtData != null)
                ((FIO1_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).ECUn[byCanale - 1].LIM_status = usTmp;
            string[] stato = new string[] { "DISABLED", "ENABLED", "ACTIVE", "RETURN" };
            try
            {
                return "OK " + stato[usTmp];
            }
            catch (Exception)
            {
                return "FAIL on decoding the value " + usTmp.ToString();
            }
        }

        protected virtual string Estrazione_RtMacroBlock2(IStrategyResult sr, byte[] Report, byte byCanale)
        {
            string sResult;
            sResult = Estrazione_Rec_Analog_In(sr, Report, byCanale, 2) + "/";
            sResult += Estrazione_DigICurrentValue(sr, Report, byCanale, 134);
            return sResult;
        }

        private string Estrazione_ParCommons(IStrategyResult sr, byte[] Report, byte byCanale, int iOffset)
        {
            try
            {
                ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterCommons = new FIOECUConf.ParCommons();
                iOffset = EstraiValore(Report, iOffset, out ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterCommons.DurInc);
                iOffset = EstraiValore(Report, iOffset, out ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterCommons.DurDec);
                iOffset = EstraiValore(Report, iOffset, out ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterCommons.Trp);
                iOffset = EstraiValore(Report, iOffset, out ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterCommons.Tmax);
                iOffset += 4;
                iOffset = EstraiValore(Report, iOffset, out ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterCommons.DeadBand);
                iOffset = EstraiValore(Report, iOffset, out ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterCommons.InsensitivityBand);
                iOffset = EstraiValore(Report, iOffset, out ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterCommons.PoutMax);
                iOffset = EstraiValore(Report, iOffset, out ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterCommons.PoutMin);
                iOffset = EstraiValore(Report, iOffset, out ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterCommons.Velocity);
                return "OK";
            }
            catch (Exception ex)
            {
                return "FAIL: " + ex.Message;
            }
        }

        private string Estrazione_Qb(IStrategyResult sr, byte[] Report, byte byCanale, int offset)
        {
            float fTmp;
            if (EstraiValore(Report, offset, out fTmp) == 0)
                return "FAIL";
            //Real Time
            if (sr.InternalInfo.rtData != null)
                ((FIO1_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).ECUn[byCanale - 1].Qb = fTmp;
            return "OK " + fTmp.ToString("0.000");
        }

        protected virtual string Estrazione_Rec_All_Ai(IStrategyResult sr, byte[] Report, byte byCanale, int iOffset)
        {
            if (sr.InternalInfo.rtData == null)
            {
                return "Not required: skipped";
            }

            if (Report.Length != 216)
                return string.Format("Error: bad length of the buffer ({0} instead of 216", Report.Length);

            //Le letture sono in InternalInfo
            if (((FIO1_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).ECUn[byCanale - 1].RecAllAiStatus == null)
                ((FIO1_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).ECUn[byCanale - 1].RecAllAiStatus = new ushort[6];
            //I parametri sono in CurrentDeviceConfiguration
            FIOECUConf tmpC = (FIOECUConf)(sr.CurrentDeviceConfiguration);
            FIOECUConf.ParAnalogThreshold Params = tmpC.ParameterAnalogThreshold.x[byCanale - 1];
            if (Params == null)
            {
                Params = new FIOECUConf.ParAnalogThreshold();
                tmpC.ParameterAnalogThreshold.x[byCanale - 1] = Params;
            }
            UInt16 usTmp;
            for (int i = 0; i < 6; i++)
            {
                iOffset = EstraiValore(Report, i * 36 + 2, out Params.AnalogueAlarm[i].Threshold_FLS.Value);
                iOffset = EstraiValore(Report, iOffset, out Params.AnalogueAlarm[i].Threshold_AA.Value);
                iOffset = EstraiValore(Report, iOffset, out Params.AnalogueAlarm[i].Threshold_A.Value);
                iOffset = EstraiValore(Report, iOffset, out Params.AnalogueAlarm[i].Threshold_B.Value);
                iOffset = EstraiValore(Report, iOffset, out Params.AnalogueAlarm[i].Threshold_BB.Value);
                iOffset = EstraiValore(Report, iOffset, out Params.AnalogueAlarm[i].Threshold_FLI.Value);
                iOffset = EstraiValore(Report, iOffset, out Params.AnalogueAlarm[i].Threshold_EXC.Value);
                iOffset = EstraiValore(Report, iOffset, out usTmp);
                Params.EnableMaskEventSet(i, usTmp);
                iOffset = EstraiValore(Report, iOffset, out usTmp);
                Params.EnableMaskAlarmSet(i, usTmp);

                EstraiValore(Report, iOffset, out usTmp);
                ((FIO1_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).ECUn[byCanale - 1].RecAllAiStatus[i] = usTmp;
            }
            return "Done";
        }

        private string Estrazione_Rec_Analog_In(IStrategyResult sr, byte[] Report, byte byCanale, int offset)
        {
            float fTmp;
            if (!GetLinearizators(Report, offset))
                LoggerManager.Error("ID {0} - Reading failure, default 'linear constants' loaded", sr.IDTLT);
            //Estrazione letture RT
            //RealTime
            if (sr.InternalInfo.rtData != null)
            {
                //lock (sr.InternalInfo.rtData.rtdResultsLock)
                {
                    int localOffset = (8) * 2 + offset;
                    if (EstraiValore(Report, localOffset, out fTmp) > localOffset)
                        ((FIO1_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).ECUn[byCanale - 1].Pd = fTmp;
                    else
                        ((FIO1_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).ECUn[byCanale - 1].Pd = null;
                    localOffset = (11 + 8) * 2 + offset;
                    if (EstraiValore(Report, localOffset, out fTmp) > localOffset)
                        ((FIO1_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).ECUn[byCanale - 1].Pu = fTmp;
                    else
                        ((FIO1_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).ECUn[byCanale - 1].Pu = null;
                    localOffset = (22 + 8) * 2 + offset;
                    if (EstraiValore(Report, localOffset, out fTmp) > localOffset)
                        ((FIO1_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).ECUn[byCanale - 1].Opening = fTmp;
                    else
                        ((FIO1_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).ECUn[byCanale - 1].Opening = null;
                }
            }
            return "DONE";
        }
        public bool GetLinearizators(byte[] rxBuffer, int offset)
        {
            try
            {
                if (rxBuffer.Length - offset >= 66)
                {
                    float fOff, fMult;
                    EstraiValore(rxBuffer, 1 * 2 + offset, out fOff);
                    EstraiValore(rxBuffer, 3 * 2 + offset, out fMult);
                    //LoggerManager.Debug("Pup: q = {0}, \t m = {1}", fOff, fMult);
                    percentPressionDW = new PercentValue(fOff, fMult);       //Ottimizzabile aggiornando i valori dei campi anziché costuire un nuovo oggetto
                    EstraiValore(rxBuffer, (11 + 1) * 2 + offset, out fOff);
                    EstraiValore(rxBuffer, (11 + 3) * 2 + offset, out fMult);
                    //LoggerManager.Debug("Pdw: q = {0}, \t m = {1}", fOff, fMult);
                    percentPressionUP = new PercentValue(fOff, fMult);
                    EstraiValore(rxBuffer, (22 + 1) * 2 + offset, out fOff);
                    EstraiValore(rxBuffer, (22 + 3) * 2 + offset, out fMult);
                    //LoggerManager.Debug("Ap.: q = {0}, \t m = {1}", fOff, fMult);
                    percentTemperature = new PercentValue(fOff, fMult);
                    return true;
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Info("Exception {0}", ex);
            }
            percentPressionUP = new PercentValue(0, 1);
            percentPressionDW = new PercentValue(0, 1);
            percentTemperature = new PercentValue(0, 1);
            return false;
        }

        protected virtual string Estrazione_DigICurrentValue(IStrategyResult sr, byte[] Report, byte byCanale, int offset)
        {
            ushort usTmp;
            if (EstraiValore(Report, offset, out usTmp) == 0)
                return "FAIL";
            //Real Time
            if (sr.InternalInfo.rtData != null)
            {
                if (sr.InternalInfo.rtData.rtdResults.rtReading.GetType() == typeof(FIO1_RealTimeReading))
                    ((FIO1_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).ECUn[byCanale - 1].DigitalInputs = usTmp;
            }
            return "OK " + Convert.ToString(usTmp, 2).PadLeft(16, '0');
        }


        protected string Estrazione_ParProfileDay(int nGiorno, IStrategyResult sr, byte[] rxBuffer, byte byCanale, int offset)
        {
            if (((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterProfile == null)
                ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterProfile = new FIOECUConf.ParProfile();
            FIOECUConf.ParProfile pippo = ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterProfile;

            int iOffset;
            iOffset = EstraiValore(rxBuffer, offset, out pippo.Profilo[nGiorno].RestPoint);

            for (int i = 0; i < 7; i++)
            {
                pippo.Profilo[nGiorno].Fascia[i] = new FIOECUConf.FasciaProfilo();
                iOffset = EstraiDatiProfiloFascia(ref pippo.Profilo[nGiorno].Fascia[i], rxBuffer, iOffset);
            }
            return "OK"; // +fTmp.ToString("0.000");
        }

        //protected int EstraiDatiProfiloGiorno(int nGiorno, byte [] rxBuffer, FIOECUConf configurazione)
        //{
        //    float fRestPoint;
        //    int iOffset;
        //    iOffset = EstraiValore(rxBuffer, 0, out fRestPoint);
        //    if (configurazione.ParameterProfile == null)
        //        configurazione.ParameterProfile = new FIOECUConf.ParProfile();
        //    configurazione.ParameterProfile.Profilo[nGiorno] = new FIOECUConf.Profile();
        //    configurazione.ParameterProfile.Profilo[nGiorno].RestPoint = fRestPoint;
        //    for (int i = 0; i < 7; i++)
        //    {
        //        configurazione.ParameterProfile.Profilo[nGiorno].Fascia[i] = new FIOECUConf.FasciaProfilo();
        //        iOffset = EstraiDatiProfiloFascia(configurazione.ParameterProfile.Profilo[nGiorno].Fascia[i], rxBuffer, iOffset);
        //    }
        //    return iOffset;
        //}

        protected virtual int EstraiDatiProfiloFascia(ref FIOECUConf.FasciaProfilo fascia, byte[] rxBuffer, int iOffset)
        {
            float fTmp;
            iOffset = EstraiValore(rxBuffer, iOffset, out fTmp);
            fascia.HourStart = (int)fTmp;
            iOffset = EstraiValore(rxBuffer, iOffset, out fTmp);
            fascia.MinuteStart = (int)fTmp;
            iOffset = EstraiValore(rxBuffer, iOffset, out fTmp);
            fascia.HourEnd = (int)fTmp;
            iOffset = EstraiValore(rxBuffer, iOffset, out fTmp);
            fascia.MinuteEnd = (int)fTmp;
            iOffset = EstraiValore(rxBuffer, iOffset, out fTmp);
            fascia.SetPoint = fTmp;
            return iOffset;
        }

        #endregion

        //------------------------------------------------------------------------------------------------

        public static byte[] FIOFormatValue(ushort usValue)
        {
            byte[] buffer = new byte[2];
            buffer[0] = (byte)(usValue >> 8);
            buffer[1] = (byte)(usValue);
            return buffer;
        }
        public static byte[] FIOFormatValue(UInt32 uiValue)
        {
            byte[] buffer = BitConverter.GetBytes(uiValue);
            Array.Reverse(buffer);
            return buffer;
        }

        public static byte[] FIOFormatValue(float fValue)
        {
            byte[] buffer = BitConverter.GetBytes(fValue);
            Array.Reverse(buffer);
            return buffer;
        }
        public static byte[] FIOFormatValue(DateTime dtOrario)
        {
            //Le seguenti righe servono per lasciare l'ora Solare sul dispositivo e poi convertire qui, al volo, in fase di lettura
            //if (dtOrario.IsDaylightSavingTime())
            //    dtOrario = dtOrario.AddHours(-1);
            //
            List<int> tmpList = new List<int>();
            tmpList.Add(dtOrario.Year);
            tmpList.Add(dtOrario.Month);
            tmpList.Add(dtOrario.Day);
            tmpList.Add(dtOrario.Hour);
            tmpList.Add(dtOrario.Minute);
            tmpList.Add(dtOrario.Second);
            return ConvertToBuffer(tmpList);
        }

        /// <summary>
        /// Preparazione di comando da stringa. Usato per la preparazione dei comandi di inizializzazione
        /// </summary>
        /// <param name="values">Elenco parametri: Modulo . Progressivo . Tipo Slave . Registro ; Comando (questo in HEX, gli altri in DEC)(SENZA SPAZI)</param>
        /// <param name="lobj">Oggetto logico cui indirizzare la scrittura</param>
        /// <param name="byPayload">Buffer di dati da trasmettere</param>
        /// <returns>True se i valori precedenti sono stati decodificati senza errori</returns>
        public static bool FIOformatRAWvalue(string values, out FioLogicalObject lobj, out byte[] byPayload)
        {
            string[] sParti = values.Split(';');
            lobj = ParseLogicalAddress(sParti[0]);
            byPayload = ParsePayload(sParti[1]);
            return (lobj != null) && (byPayload != null);
        }
        public static FioLogicalObject ParseLogicalAddress(string sAddress)
        {   //Prametri per una RAW: Modulo.Progressivo.Tipo.Registro;Valore <--Tassativo in esadecimale, da qui si deduce la lunghezza della trasmissione
            try
            {
                string[] value = sAddress.Split('.');
                if (value.Length != 4)
                {
                    return null;
                }
                int iModulo = int.Parse(value[0]);      //0, 1, 2
                int iProgressivo = int.Parse(value[1]); //1..15
                int iTipo = int.Parse(value[2]);        //1..15
                UInt16 wRegistro = UInt16.Parse(value[3]);
                return new FioLogicalObject((FIOModule)iModulo, (uint)iProgressivo, (FIODatabaseType)iTipo, wRegistro);
            }
            catch (Exception)
            {
                return null;
            }
        }
        public static byte[] ParsePayload(string sPayload)
        {   //Prametri per una RAW: Modulo.Progressivo.Tipo.Registro;Valore <--Tassativo in esadecimale, da qui si deduce la lunghezza della trasmissione Multiplo di 4
            try
            {
                if ((sPayload.Length % 4) != 0)
                {
                    return null;
                }

                return StringByteHelper.StringToByteArray(sPayload);
            }
            catch (Exception)
            {
                return null;
            }
        }
        //Estrazione valori ----------------------------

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
        public static int EstraiValore(byte[] buffer, int iOffset, out float fResult)
        {
            if (buffer == null || buffer.Length < iOffset + 4)
            {
                fResult = 0;
                return iOffset;
            }
            byte[] swapped = new byte[4];
            swapped[3] = buffer[iOffset++];
            swapped[2] = buffer[iOffset++];
            swapped[1] = buffer[iOffset++];
            swapped[0] = buffer[iOffset++];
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


        //public static int EstraiValoreRevert(byte[] buffer, int iOffset, out float fResult)
        //{
        //    if (buffer == null || buffer.Length < iOffset + 4)
        //    {
        //        fResult = 0;
        //        return iOffset;
        //    }
        //    byte[] swapped = new byte[4];
        //    swapped[0] = buffer[iOffset++];
        //    swapped[1] = buffer[iOffset++];
        //    swapped[2] = buffer[iOffset++];
        //    swapped[3] = buffer[iOffset++];
        //    fResult = BitConverter.ToSingle(swapped, 0);
        //    return iOffset;
        //}

        public static int EstraiCompactDateTime(byte[] buffer, int iOffset, out DateTime dtResult)
        {
            //NOTA (Simone)
            //Questo metodo accetta solo date formalmente corrette.
            //Ad esempio rifiuta una data con orario 24.00 perchè l'ora al massimo può assuemrere il valore 23
            int error = iOffset;
            if (buffer == null || buffer.Length < iOffset + 6)
            {
                dtResult = DateTime.MaxValue;
                return error;
            }
            int iYear, iMonth, iDay, iHour, iMinute, iSecond;
            iYear = buffer[iOffset++] + 2000;
            iMonth = buffer[iOffset++];
            iDay = buffer[iOffset++];
            iHour = buffer[iOffset++];
            iMinute = buffer[iOffset++];
            iSecond = buffer[iOffset++];
            if (!CalendarHelper.IsAValidDate(iYear, iMonth, iDay, iHour, iMinute, iSecond))
            {
                dtResult = DateTime.MaxValue;
                return error;
            }
            dtResult = new DateTime(iYear, iMonth, iDay, iHour, iMinute, iSecond);

            return iOffset;
        }

        public static bool EstraiDeviceDateTime(byte[] buffer, ref int iOffset, out DateTime dtResult)
        {
            int offset = EstraiCompactDateTime(buffer, iOffset, out dtResult);
            if (offset == iOffset)
                return false;
            iOffset = offset;
            return true;
        }

        public bool EstraiRemoteDateTime(byte[] buffer, ref int iOffset, out DateTime dtResult)
        {
            if (!EstraiDeviceDateTime(buffer, ref iOffset, out dtResult))
                return false;
            dtResult = BaseTime.ConvertDeviceToRemoteTime(dtResult);
            return true;
        }

        public static int EstraiValore(byte[] buffer, int iOffset, out DateTime dtResult)
        {
            //NOTA (Simone)
            //Questo metodo accetta solo date formalmente corrette.
            //Ad esempio rifiuta una data con orario 24.00 perchè l'ora al massimo può assuemrere il valore 23
            int error = iOffset;
            if (buffer == null || buffer.Length < iOffset + 12)
            {
                dtResult = DateTime.MaxValue;
                return error;
            }
            ushort usYear, usMonth, usDay, usHour, usMinute, usSecond;
            iOffset = EstraiValore(buffer, iOffset, out usYear);
            iOffset = EstraiValore(buffer, iOffset, out usMonth);
            iOffset = EstraiValore(buffer, iOffset, out usDay);
            iOffset = EstraiValore(buffer, iOffset, out usHour);
            iOffset = EstraiValore(buffer, iOffset, out usMinute);
            iOffset = EstraiValore(buffer, iOffset, out usSecond);
            if (!CalendarHelper.IsAValidDate(usYear, usMonth, usDay, usHour, usMinute, usSecond))
            {
                dtResult = DateTime.MaxValue;
                return error;
            }
            dtResult = new DateTime(usYear, usMonth, usDay, usHour, usMinute, usSecond);
            return iOffset;
        }
        public static int EstraiValore(byte[] buffer, int iOffset, int nChar, out string sResult)   //La stringa conterrà solo caratteri stampabili quindi potrebbe essere più corta di nChar
        {
            int error = iOffset;
            if (buffer == null || buffer.Length < iOffset + nChar)
            {
                sResult = null;
                return error;
            }
            if (nChar > 0)
            {
                string sTemp = Encoding.ASCII.GetString(buffer, iOffset, nChar);
                sResult = new String(sTemp.Where(c => c > 31).ToArray());
            }
            else
                sResult = string.Empty;
            return iOffset + nChar;
        }

        public virtual int EstraiValore(byte[] buffer, int iOffset, out MeterEvent meResult)
        {
            if (buffer == null || buffer.Length < iOffset + 18)
            {
                meResult = null;
                return iOffset;
            }
            meResult = new MeterEvent();

            meResult.DataEvento = new DateTime(2000 + buffer[iOffset++], buffer[iOffset++], buffer[iOffset++],
                                                    buffer[iOffset++], buffer[iOffset++], buffer[iOffset++]);
            meResult.DataEvento = BaseTime.ConvertDeviceToRemoteTime(meResult.DataEvento);
            //meResult.DataEvento = TimeBase.TimeWithDST(meResult.DataEvento);  //Se l'ora del dispositivo è già regolare nonla devo cambiare ancora.
            //In generale ho 2 possibilità: ora visualizzata dal dispositivo (con DST e TMZ indicate in anagrafica) o ora del SAC
            //manca, in generale, l'ora del posto dove si trova il meter e che qui sarebbe più corretto visualizzare. Meglio lasciare l'ora di registrazionde del dispositivo
            ushort usAlarmType;
            iOffset = EstraiValore(buffer, iOffset, out usAlarmType);
            ushort usNum;
            iOffset = EstraiValore(buffer, iOffset, out usNum);
            ushort usStatus;
            iOffset = EstraiValore(buffer, iOffset, out usStatus);
            ushort usAlarmMask;
            iOffset = EstraiValore(buffer, iOffset, out usAlarmMask);
            uint uiValue;
            iOffset = EstraiValore(buffer, iOffset, out uiValue);

            meResult.InizioFine = usStatus == 0 ? EventStartEnd.Inizio : EventStartEnd.Fine;
            meResult.Descrizione = usAlarmMask.ToString("X2");
            meResult.HexEvento = usAlarmType.ToString("X2");
            meResult.InfoAggiuntive1 = usNum.ToString("X4");
            meResult.InfoAggiuntive2 = uiValue.ToString("X8");
            meResult.SourceQueue = (int)LogSource.standard; // TODO(Gabriele): nel FIO per ora metto 0, gestire con ID giusto

            //meResult.ProgressivoEvento = int.Parse(meResult.DataEvento.ToString("yyMMddHHmm")); //??? al massimo arrivo al 4212312359 (31/12/2042) o, consierando il segno a 2112312359 (31/12/2021)
            meResult.ProgressivoEvento = 0;
            return iOffset;
        }

        /// <summary>
        /// Costruzione Readings basate sui valori ottenuti dai Log del dispositivo. Le letture sono per ora etichettate con l'orario del dispositivo.
        /// Le letture saranno poi rielaborate per rimettere l'orario e/o ricostruire le trace
        /// </summary>
        /// <param name="rxBuffer">Sequenza di byte ricevuti dal dispositivo</param>
        /// <param name="Canale">Canale di lettura</param>
        /// <param name="parameters">Vettore di parametri configurati</param>
        /// <param name="dtDateTimeStamp">TimeStamp dei dati (orario dispositivo)</param>
        /// <param name="lmr">Lista di Readings</param>
        /// <returns>Numero di Readings inserite in lista</returns>
        public virtual int EstraiMisure(byte[] rxBuffer, int iOffset, int Linea, FioLogParameters.VartabElement[] parameters, DateTime dtDateTimeStamp)
        {
            return EstraiMisureA(rxBuffer, iOffset, Linea, parameters, dtDateTimeStamp, false);
        }
        protected int EstraiMisureA(byte[] rxBuffer, int iOffset, int Linea, FioLogParameters.VartabElement[] parameters, DateTime dtDateTimeStamp, bool useParametersChannel)
        {
            int iResult = 0;
            List<MeasureDescriptor> lMisure = new List<MeasureDescriptor>();
            for (int c = 0; c < parameters.Length; c++)
            {
                if (parameters[c].otGrandezza != OutType.None)
                {
                    //int iLinea = (Canale == 3) ? parameters[c].Channel : Canale; //Nel caso del FIO2 il canale è dato dal parametro
                    int iLinea = useParametersChannel ? parameters[c].Channel : Linea; //Nel caso del FIO2 il canale è dato dal parametro

                    //MeterReading mr = BuildEmptyReading(parameters[c].otGrandezza, bCanale, dtDateTimeStamp);
                    MeasureDescriptor md = new MeasureDescriptor() { Grandezza = parameters[c].otGrandezza, Timestamp_R = dtDateTimeStamp, Check = ValidityCheck.Null, Valore = 0 };
                    //Estrazione valori
                    if (rxBuffer == null)
                        md.Check = ValidityCheck.Null; //ValidityCheck.Invalid;
                    else
                    {
                        switch (parameters[c].tSourceType)
                        {
                            case FioLogParameters.FIOECUvartabType.varTab_NONE:
                                continue;
                            case FioLogParameters.FIOECUvartabType.varTab_UINT:
                                ushort usTmp;
                                iOffset = FIO_ECUDataManager.EstraiValore(rxBuffer, iOffset, out usTmp);
                                md.Valore = usTmp;
                                break;
                            case FioLogParameters.FIOECUvartabType.varTab_ULONG:
                                uint uiTmp;
                                iOffset = FIO_ECUDataManager.EstraiValore(rxBuffer, iOffset, out uiTmp);
                                md.Valore = uiTmp;
                                break;
                            case FioLogParameters.FIOECUvartabType.varTab_FLOAT:
                                float fTmp;
                                iOffset = FIO_ECUDataManager.EstraiValore(rxBuffer, iOffset, out fTmp);
                                md.Valore = fTmp;
                                break;
                            default:
                                throw new Exception(string.Format("FIOECUvartabType {0} sconosciuto", parameters[c].tSourceType));
                        }
                        md.Check = ValidityCheck.Ok; //Nel dubbio lo considero valido, se la diagnostica è presente verrà adeguato in seguito
                    }
                    double pre = md.Valore;
                    UnitConverter(md);
                    lMisure.Add(md);
                    //Log prolisso
                    //LoggerManager.Debug("Parameter {0} -> {1} {2} {3}->{4}", c, dtDateTimeStamp, md.PhysicalQuantity, pre, md.Valore);
                    iResult++;
                }
            }
            CheckRecordValidity(lMisure);
            if (MeasuresContainer == null)
                MeasuresContainer = new List<MeasureDescriptor>(lMisure.Count);
            MeasuresContainer.AddRange(lMisure);
            //Log Prolisso per debug
            //LoggerManager.Debug("Extraceted {0} measures from LOG Module #{1}", lEstrazioni.Count, Canale);
            return iResult;
        }

        public void EstraiLettureDalleMisure(IStrategyResult sr)
        {
            foreach (MeasureDescriptor item in MeasuresContainer)
            {
                sr.Readings.Add(new MeterReading() { Check = item.Check, Timestamp = item.Timestamp_R, Value = item.Valore, PhysicalQuantity = item.Grandezza });
            }
            MeasuresContainer.Clear();
        }


        /// <summary>
        /// Controllo di validità: possibile se la diagnostica è stata loggata
        /// </summary>
        /// <param name="lEstrazioni">Lista dei valori estratti (senza l'eventuale diagnostica!)</param>
        private void CheckRecordValidity(List<MeasureDescriptor> lEstrazioni)
        {
            /* Bit di diagnostica
             * 0x0001 1 Local programming Level 0 (push button)
             * 0x0002 2 Local programming Level 1 (password)
             * 0x0004 3 Remote programming Level 0
             * 0x0008 4 Remote programming Level 1
             * 0x0010 5 Low battery
             * 0x0020 6 General alarm
             * 0x0040 7 Alarm pressure 1
             * 0x0080 8 Alarm pressure 2
             * 0x0100 9 Alarm temperature
             * 0x0200 10 RTC error (time difference > 10 minutes)  *
             * 0x0400 11 Calibration executed
             * 0x0800 12 Calculation error Z factor                *
             * 0x1000 13 Over Nominal Qmax
             * 0x2000 14 Power off
             * 0x4000 15 **FIO**: ECU functions error
             * 0x8000 16 HW Reset
             * 
             * 0x4BE0 Maschera dei bit invalidanti la lettura (corrispondenti a *)
             */
            //const ushort BIT_MASK = 0x0A00;
            MeasureDescriptor letturaDiagnostica = lEstrazioni.Find(mr => mr.Grandezza == OutType.StatoDispositivo);
            if (letturaDiagnostica != null)
            {
                lEstrazioni.Remove(letturaDiagnostica);
                foreach (MeasureDescriptor item in lEstrazioni)
                {
                    item.Check = (((ushort)letturaDiagnostica.Valore & INVALIDITY_BIT_MASK) == 0) ? ValidityCheck.Ok : ValidityCheck.Invalid;
                }
            }
        }

        /// <summary>
        /// Crea una lista di letture nulle (con validità NULL) per tutte le Grandezze presenti le LOG a partire dalla data iniziale con periodo dato dal LOG fino alla seconda data esclusa
        /// </summary>
        /// <param name="logDbHelper">Oggetto di aiuto per l'accesso al LOG</param>
        /// <param name="dtWaitedTimestamp">Data di inizio delle misure nulle</param>
        /// <param name="dtFirstValidSample">Data di fine che non deve essere presente in lista</param>
        /// <returns>Lista di letture nulle</returns>
        /// 
        public int SetMisureNulle(int Canale, FioLogParameters.VartabElement[] parameters, DateTime dtDateTimeStamp)
        {
            int n = 0;
            foreach (FioLogParameters.VartabElement item in parameters)
            {
                MeasuresContainer.Add(new MeasureDescriptor() { Check = ValidityCheck.Null, Grandezza = item.otGrandezza, Valore = 0, Timestamp_R = dtDateTimeStamp });
                n++;
            }
            return n;
        }

        public static MeterReading BuildEmptyReading(OutType grandezza, byte canale, DateTime timestamp)
        {
            MeterReading mr = new MeterReading();
            mr.Timestamp = timestamp;
            mr.PhysicalQuantity = grandezza;
            mr.Check = ValidityCheck.Null;
            mr.Value = null;
            return mr;
        }

        /// <summary>
        /// Controllo di validità: possibile se la diagnostica è stata loggata
        /// </summary>
        /// <param name="lEstrazioni">Lista dei valori estratti (senza l'eventuale diagnostica!)</param>
        //private void CheckSamplesValidity(List<MeasureDescriptor> lEstrazioni)
        //{
        //    /* Bit di diagnostica
        //     * 0x0001 1 Local programming Level 0 (push button)
        //     * 0x0002 2 Local programming Level 1 (password)
        //     * 0x0004 3 Remote programming Level 0
        //     * 0x0008 4 Remote programming Level 1
        //     * 0x0010 5 Low battery
        //     * 0x0020 6 General alarm                              *
        //     * 0x0040 7 Alarm pressure 1                           *
        //     * 0x0080 8 Alarm pressure 2                           *
        //     * 0x0100 9 Alarm temperature                          *
        //     * 0x0200 10 RTC error (time difference > 10 minutes)  *
        //     * 0x0400 11 Calibration executed
        //     * 0x0800 12 Calculation error Z factor                *
        //     * 0x1000 13 Over Nominal Qmax
        //     * 0x2000 14 Power off
        //     * 0x4000 15 **FIO**: ECU functions error              *
        //     * 0x8000 16 HW Reset
        //     * 
        //     * 0x4BE0 Maschera dei bit invalidanti la lettura (corrispondenti a *)
        //     */
        //    const ushort BIT_MASK = 0x4BE0;
        //    MeterReading letturaDiagnostica = lEstrazioni.Find(mr => mr.PhysicalQuantity == OutType.StatoDispositivo);
        //    if (letturaDiagnostica != null)
        //    {
        //        lEstrazioni.Remove(letturaDiagnostica);
        //        foreach (MeterReading item in lEstrazioni)
        //        {
        //            item.Check = (((ushort)letturaDiagnostica.Valore & BIT_MASK) == 0) ? ValidityCheck.Ok : ValidityCheck.Invalid;
        //        }
        //    }
        //}


        /// <summary>
        /// Conversione da Lista di interi a sequenza di byte per la trsmissione (big-endian)
        /// </summary>
        /// <param name="parametri"></param>
        /// <returns></returns>
        protected static byte[] ConvertToBuffer(List<int> parametri)
        {
            byte[] buffer = new byte[parametri.Count * 2];
            for (int i = 0; i < parametri.Count; i++)
            {
                buffer[i * 2] = (byte)(parametri[i] >> 8);
                buffer[i * 2 + 1] = (byte)parametri[i];
            }
            return buffer;
            ////Quale delle due versioni è più efficiente? Quale più leggibile?
            //List<byte> tmpList = new List<byte>(parametri.Count * 2);
            //for (int i = 0; i < parametri.Count; i++)
            //{
            //    int a = parametri[i];
            //    if (BitConverter.IsLittleEndian)
            //        a = System.Net.IPAddress.HostToNetworkOrder(a);
            //    tmpList.AddRange(BitConverter.GetBytes(a));
            //}
            //return tmpList.ToArray();            
        }

        #region Diagnostica


        //Sarebbe stato comodo definire un vettore di MeterDiag e la funzione DiagnosticMap avrebbe potuto scandire l'intero
        //alla ricerca di bit alzati per andare poi a prelevare l'elemento corrispondente nel vettore
        //Non risolve però il problema che alcuni bit potrebbero NON essere mappati su alcun MeterDiag devo usare dei Nullabili

        static MeterDiag?[] DiagnosticPeCD = new MeterDiag?[] {
                null,                                       //SYS_STATUS_1: system reset
                MeterDiag.Stato_non_previsto,               //SYS_STATUS_1: P&CD not configured
                MeterDiag.Disallineamento_clock,            //SYS_STATUS_1: date/hour not configured
                MeterDiag.Stato_non_previsto,               //SYS_STATUS_1: P&CD on maintenance
                null,                                       //SYS_STATUS_1: Data communication active
                null,                                       //SYS_STATUS_1: GSM signal too low            
                MeterDiag.Low_battery,                      //SYS_STATUS_1: Low battery
                MeterDiag.Stato_non_previsto,               //SYS_STATUS_1: power off
                MeterDiag.Stato_non_previsto,               //SYS_STATUS_1: error during diagnostic check
                null,                                       //SYS_STATUS_1: new alarm in memory
                null,                                       //SYS_STATUS_1: alarm in ECU2            
                null,                                       //SYS_STATUS_1: alarm in ECU1
                MeterDiag.No_connessione_convertitore,      //SYS_STATUS_1: communication error ECU2
                MeterDiag.No_connessione_convertitore,      //SYS_STATUS_1: communication error ECU1
                MeterDiag.Allarme_non_gestito,              //SYS_STATUS_1: alarm digital input 2
                MeterDiag.Allarme_non_gestito,              //SYS_STATUS_1: alarm digital input 1
                null,                                       //SYS_STATUS_2: high consumption state
                MeterDiag.Allarme_non_gestito,              //SYS_STATUS_2: SMS buffer full: SMS lost
                null,                                       //SYS_STATUS_2: error sending SMS
                MeterDiag.Stato_non_previsto,               //SYS_STATUS_2: P&CD not configured: SMS lost
                null,                                       //SYS_STATUS_2: battery replaced
                null,                                       //SYS_STATUS_2: cold restart
                MeterDiag.Allarme_non_gestito,              //SYS_STATUS_2: reset counter 1
                MeterDiag.Allarme_non_gestito,              //SYS_STATUS_2: reset counter 2
        };
        static MeterDiag?[] DiagnosticECU = new MeterDiag?[] {
                null,                                       //Local programming Level 0 (push button)
                null,                                       //Local programming Level 1 (password)
                null,                                       //Remote programming Level 0
                null,                                       //Remote programming Level 1
                MeterDiag.Low_battery,                      //Low battery
                MeterDiag.Allarme_generico,                 //General alarm
                MeterDiag.Pressione_upstream_fuori_range,   //Alarm pressure 1
                MeterDiag.Pressione_fuori_range,            //Alarm pressure 2
                MeterDiag.Temperatura_fuori_range,          //Alarm temperature
                MeterDiag.Disallineamento_clock,            //RTC error (time difference > 10 minutes)
                null,                                       //Calibration executed            
                MeterDiag.Allarme_hardware,                 //Calculation error Z factor
                MeterDiag.Portata_contatore_fuori_limite,   //Over nominal Qmax
                MeterDiag.Stato_non_previsto,               //power off
                MeterDiag.Stato_non_previsto,               //ECU functions error
                null                                        //HW reset            
        };
        static MeterDiag?[] DiagnosticSystemECU = new MeterDiag?[] {
                MeterDiag.Allarme_generico,                 //General alarm
                null, //MeterDiag.Low_battery,                      //Low battery      Questa segnalazione è un duplicato di quella in DiagnosticECU
                MeterDiag.Errore_attuazione,                //Irregular regulation
                null,                                       //Regulation status IDLE
                null,                                       //Regulation status RUN
                null,                                       //Regulation status COMPLETE
                MeterDiag.Stato_non_previsto,               //Device in maintenance
                MeterDiag.Flusso_inverso                    //Back pressure
        };

        ///// <summary>
        ///// Ricava una lista di MeterDiag dai bit di un intero 
        ///// </summary>
        ///// <param name="uiValue">Valore intero in cui a ogni bit corrisponde un MeterDiag</param>
        ///// <param name="elenco">Vettore di elementi Meterdiag</param>
        ///// <param name="lmd">Lista di MeterDiag da riempire</param>
        ///// <returns>Il numero di MeterDiag inserite in lista</returns>
        //protected static int DiagnosticMap(UInt32 uiValue, MeterDiag?[] elenco, List<MeterDiag> lmd)
        //{
        //    int iResult = 0;
        //    int bitMask = 1;
        //    int iMax = elenco.Length;
        //    for (int i = 0; i < iMax; bitMask = bitMask << 1, i++)
        //    {
        //        if ((uiValue & bitMask) != 0 && elenco[i].HasValue)
        //        {
        //            lmd.Add(elenco[i].Value);
        //            ++iResult;
        //        }
        //    }
        //    return iResult;
        //}

        #endregion

        #region Post Process

        /// <summary>
        /// Metodo di PostProcessing dei Dati, viene eseguito a dispositivo ormai disconnesso
        /// </summary>
        /// <param name="sr"></param>
        public override void ProcessDati(IStrategyResult sr, DeviceParameters Dtm)
        {
            foreach (MeterEvent meterEv in sr.Events)
            {
                ProcessaDatiEvento(meterEv, sr.IDTLT);
            }

            if (sr.InternalInfo.rtData == null)     //In caso di RT non eseguo controllo allarmi né aggregazione trace
            {
                CheckAlarms(sr);
                ReadingsAggregation(sr);
                //Commento l'aggiornamento delle DTM perchè ad oggi 26/02/24 non è chiaro cosa debba essere raccolto durante la patrol
                //UpdateTraceMeasures(sr, KPDR);
            }
            if (sr.CommunicationResult == MeterCommunicationResult.OK_OK && (sr.Readings.Any() || sr.Trace.Any() || sr.SamplesList.Any()))
                sr.CommunicationResult = MeterCommunicationResult.OK_OK;
        }
        /// <summary>
        /// Verifica presenza allarmi attivi e, in caso, creazione nuova strategia specifica per inoltro veloce (FAST)
        /// </summary>
        /// <param name="sr">Strategy result da verificare</param>
        protected void CheckAlarms(IStrategyResult sr)
        {
            if (sr.AlarmEvent.Count == 0)
                return;
            foreach (MeterEvent meterEv in sr.AlarmEvent)
            {
                ProcessaDatiEvento(meterEv, sr.IDTLT);
            }

            //TODO: Mappare questi dati da qualche parte (prima era nella FAST)
            //TODO: Oppure mandare direttamente a MDM
            sr.AlarmEvent = new List<MeterEvent>();         //TODO va bene così? O è meglio lasciare una copia in strategy result?            
            sr.CommMode = CommunicationMode.Primary; //CommunicationMode.Alarm;
        }

        #endregion

        #region Post Processing Dati Trace

        /// <summary>
        /// Aggiornamento delle TraceMeasures per registrare le misure raccolte ed evitare di richiederle in seguito
        /// </summary>
        /// <param name="sr">Strategy result contenente la lista di Trace e di Readings raccolte</param>
        //private void UpdateTraceMeasures(IStrategyResult sr, string KPDR)
        //{
        //    foreach (MeterReading mr in sr.Readings)
        //    {
        //        DateTime ConventionalDate = BaseTime.ConvertRemoteToConventionalTime(mr.Timestamp).Date;
        //        TraceMeasures.Instance.MeasureAcquired(KPDR, mr.PhysicalQuantity, ConventionalDate);
        //        LoggerManager.Debug("ID {0} - Daily measure acquired for {1} at {2:d}", sr.IDTLT, mr.PhysicalQuantity, ConventionalDate);
        //    }
        //    foreach (MeterTrace mt in sr.Trace)
        //    {
        //        TraceMeasures.Instance.MeasureAcquired(KPDR, mt.PhysicalQuantity, mt.ReferenceDate);
        //        LoggerManager.Debug("ID {0} - Trace measure acquired for {1} at {2:d}", sr.IDTLT, mt.PhysicalQuantity, mt.ReferenceDate);
        //    }
        //}

        /// <summary>
        /// Rimozione delle letture che non riempiono una trace. Può accadere che il processo di lettura venga interrotto e che non tutti i dati per riempire una trace vengano raccolti.
        /// </summary>
        /// <param name="misure">Lista delle misure raccolte</param>
        /// <returns>Lista di misure ripulita dalle misure che andranno ripetute</returns>
        public int RejectUncompleteMeasures()
        {
            List<MeasureDescriptor> uncompleteMeasures = new List<MeasureDescriptor>();
            foreach (var item in MeasuresContainer.GroupBy(md => DataHelper.GetSamplePeriod(md.Grandezza)))
            {
                if (item.Key < TimeSpan.FromDays(1) && item.Key != TimeSpan.Zero)    //Solo per le grandezze con periodo di campionamento subday
                {
                    int log0;
                    log0 = uncompleteMeasures.Count;
                    //Verifica se il giorno incompleto è quello con data più vecchia
                    DateTime first = item.Min(me => me.Timestamp_R);
                    if (BaseTime.ConvertRemoteToConventionalTime(first).TimeOfDay != item.Key)
                    {
                        DateTime inferiorLimit = BaseTime.ConvertRemoteToConventionalTime(first).Date + TimeSpan.FromDays(1) + item.Key;
                        inferiorLimit = BaseTime.ConvertConventionalToRemoteTime(inferiorLimit);
                        //uncompleteMeasures.AddRange(item.TakeWhile(md => md.Timestamp_R < inferiorLimit));
                        uncompleteMeasures.AddRange(item.Where(md => md.Timestamp_R < inferiorLimit));
                        LoggerManager.Info("{0} measures removed as part of uncomplete day {1:d} with period {2}", uncompleteMeasures.Count - log0, inferiorLimit, item.Key);
                    }
                    //Verifica se il giorno incompleto è quello con data più recente
                    log0 = uncompleteMeasures.Count;
                    DateTime last = item.Max(me => me.Timestamp_R);
                    if (BaseTime.ConvertRemoteToConventionalTime(last).TimeOfDay != TimeSpan.Zero)
                    {
                        DateTime superiorLimit = BaseTime.ConvertRemoteToConventionalTime(last).Date;
                        superiorLimit = BaseTime.ConvertConventionalToRemoteTime(superiorLimit);
                        //uncompleteMeasures.AddRange(item.TakeWhile(me => me.Timestamp_R < superiorLimit));
                        uncompleteMeasures.AddRange(item.Where(me => me.Timestamp_R > superiorLimit));
                        LoggerManager.Info("{0} measures removed as part of uncomplete day {1:d} with period {2}", uncompleteMeasures.Count - log0, superiorLimit, item.Key);
                    }
                }
            }
            if (uncompleteMeasures.Count > 0)
            {
                LoggerManager.Info("{0} total measures removed as part of uncomplete days", uncompleteMeasures.Count);
                MeasuresContainer = MeasuresContainer.Except(uncompleteMeasures).ToList();
                //lmrResults.RemoveAll(me => uncompleteMeasures.Contains(me));
            }
            return uncompleteMeasures.Count;
        }

        /// <summary>
        /// Conversione dalle unità di misura del dispositivo alle unità di misura dell'MDM
        /// </summary>
        /// <param name="mr">Lettura su cui operare l'eventuale conversione</param>
        protected virtual void UnitConverter(MeasureDescriptor md)
        {
            string sType = md.Grandezza.ToString();
            if (sType.Length > 2)
                sType = (sType.Length > 2) ? sType.Substring(0, 2) : sType.PadRight(2, '_');
            switch (sType)
            {
                case "P_":
                case "P":
                    md.Valore = percentPressionDW.Decode(md.Valore);
                    break;
                case "Pu":
                    md.Valore = percentPressionUP.Decode(md.Valore);
                    break;
                case "Ap":
                case "T_":
                    UInt16 tmp = (UInt16)md.Valore;                         //Rinvenuto il valore FFAE che corrisponde ad un valore negativo (chiusura totale)
                    md.Valore = percentTemperature.Decode((Int16)tmp);
                    break;
                //Volumi e portate sono già in (s)mc
                //La temperatura non lo so perchè i modelli in prova non la riportano
                default:
                    break;
            }
        }

        #endregion

        #region Post Processing Dati Evento

        public virtual void ProcessaDatiEvento(MeterEvent meterEv, string sLogHead)
        {
            ushort.TryParse(meterEv.HexEvento, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out ushort usTipo);
            ushort.TryParse(meterEv.InfoAggiuntive1, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out ushort usSignalID);
            ushort.TryParse(meterEv.Descrizione, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out ushort usAlarmMask);

            //P&CD ---------------------------------------------------------------------------------------------------------
            // TO DO LINEE - da approfondire quali discriminanti (intanto leverei questo caso con minor contenuto informativo ) 
            //if (meterEv.IdLinea == 0)
            //{
            //    meterEv.Descrizione = (usAlarmMask < DescrizionePeCD.Length) ?
            //                          DescrizionePeCD[usAlarmMask] :
            //                          "Unknown event n. " + usAlarmMask.ToString("X2");
            //    meterEv.InfoAggiuntive1 = "n/a";
            //    meterEv.InfoAggiuntive2 = "n/a";
            //}
            //ECU  ---------------------------------------------------------------------------------------------------------
            //else if (meterEv.IdLinea == 1 || meterEv.IdLinea == 2)
            //{
            if (usTipo == 0)    //analog
            {
                meterEv.Descrizione = (usSignalID < DescrizioneECUanalog.Length) ?
                                      DescrizioneECUanalog[usSignalID] :
                                      "Unknown analog event n. " + usSignalID.ToString("X2");
                meterEv.InfoAggiuntive1 = StringBitHelper.DecodeBitMask(usAlarmMask, sAnalogAlarmBit, ',');
                //meterEv.InfoAggiuntive2 = BitConverter.ToSingle(StringByteHelper.StringToByteArray(meterEv.InfoAggiuntive2), 0).ToString();
                float fValore;
                EstraiValore(StringByteHelper.StringToByteArray(meterEv.InfoAggiuntive2), 0, out fValore);
                meterEv.InfoAggiuntive2 = fValore.ToString();
            }
            else if (usTipo == 1)    //counter
            {
                meterEv.Descrizione = "Pulse counter " + usSignalID.ToString();
                meterEv.InfoAggiuntive1 = StringBitHelper.DecodeBitMask(usAlarmMask, sAnalogAlarmBit, ',');
                uint uiResult;
                EstraiValore(StringByteHelper.StringToByteArray(meterEv.InfoAggiuntive2), 0, out uiResult);
                meterEv.InfoAggiuntive2 = uiResult.ToString();
            }
            else if (usTipo == 2)    //digital
            {
                meterEv.Descrizione = "Digital input (" + usSignalID.ToString("X2") + ")";
                meterEv.InfoAggiuntive1 = StringBitHelper.DecodeBitMask(usAlarmMask, sDigitalAlarmBit, ',');
                meterEv.InfoAggiuntive2 = "n/a";
            }
            else if (usTipo <= 16)    //gli altri
            {
                meterEv.Descrizione = DescrizioneECUallarm[usTipo - 3];
                meterEv.InfoAggiuntive1 = "n/a";
                meterEv.InfoAggiuntive2 = "n/a";
            }
            else                      //anomalia
            {
                meterEv.Descrizione = "Tipo allarme sconosciuto: 0x" + usTipo.ToString("X");
                meterEv.InfoAggiuntive1 = string.Format("Signal ID: 0x{0:X} Alarm Mask 0x{1:X}", usSignalID, usAlarmMask);
                meterEv.InfoAggiuntive2 = "Value: 0x" + meterEv.InfoAggiuntive2;
            }
            //}
            //else
            //    LoggerManager.Warn("ID {0} - Evento su canale ({1}) sconosciuto", sLogHead, meterEv.IdLinea);
        }

        //Descrizioni degli eventi. Sono molto semplici e potevano essere inserite direttamente nel codice della EstraiDati
        //ma ho preferito lasciarle separate per analogia con CTR e per avere sottomano i testi separati dal codice (utile per eventuali traduzioni)

        static readonly string[] DescrizionePeCD = new string[] {
                        "PeCD reset",
                        "PeCD not configured",
                        "data/hour not set",
                        "PeCD on maintenance",
                        "dati communication active",
                        "GSM signal strenght too low",
                        "Low battery",
                        "Power off",
                        "Diagnostic fault",
                        "n.a. (Code 9)",
                        "Alarm from ECU2",
                        "Alarm from ECU1",
                        "ECU2 communication error",
                        "ECU1 communication error",
                        "alarm digital input 2",
                        "alarm digital input 1",
                        "PeCD in high consumption mode",
                        "Sms lost (buffer full)",
                        "error sending sms",
                        "sms lost (PeCD not configured)",
                        "battery replaced",
                        "cold restart",
                        "reset counter 1",
                        "reset counter 2",
                        "[DEBUG] GPRS send id (invio del pacchettino UDP)",
                        "[DEBUG] GPRS server start (per la ricezione di connessioni TCP)",
                        "[DEBUG] GPRS answer call (stabilita connessione TCP in ingresso)",
                        "[DEBUG] GPRS connect (stabilita connessione TCP in uscita)",
                        "[DEBUG] modem switch on",
                        "[DEBUG] modem init",
                        "[DEBUG] GPRS not available"  };
        static readonly string[] DescrizioneECUanalog = new string[] {
                        "not used",
                        "Upstream pressure",
                        "Downstream pressure",
                        "Temperature/opening input",
                        "Flow rate A",
                        "Flow rate B",
                        "Flow rate C"          };
        static readonly string[] DescrizioneECUallarm = new string[] {
                        "configuration change",
                        "start calibration",
                        "end calibration",
                        "n/a",
                        "RTC error",
                        "Z calculation error",
                        "max flow rate",
                        "Power Off",
                        "HW Reset",
                        "Analogue error",
                        "Low Battery",
                        "General Alarm",
                        "Ecu Anomaly",
                        "ECU On maintenance"   };
        static readonly string[] sAnalogAlarmBit = new string[] {
                        "Fault threshold low",
                        "Alarm threshold low-low",
                        "Alarm threshold low",
                        "Alarm threshold high",
                        "Alarm threshold high-high",
                        "Fault threshold high",
                        "Threshold max range"  };
        static readonly string[] sDigitalAlarmBit = new string[] {
                        "Not used (bit 0)",
                        "Not used (bit 1)",
                        "Not used (bit 2)",
                        "Not used (bit 3)",
                        "Not used (bit 4)",
                        "Not used (bit 5)",
                        "Low battery",
                        "Power fail",
                        "Digital input 8",
                        "Digital input 7",
                        "Not used (bit 10)",
                        "Digital input 5",
                        "Digital input 4",
                        "Digital input 3",
                        "Digital input 2",
                        "Digital input 1"      };

        #endregion
    }
}
