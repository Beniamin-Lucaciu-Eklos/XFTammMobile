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
    public class FIO2DataManager : FIO_ECUDataManager
    {
        protected string[] DescrizioneEvento;
        public int MAX_Type;
        public FIO2DataManager(TimeSpan OFG, TimeZoneHelper.Zone ZoneCode, bool DSTAutomaticHandling) : base(OFG, ZoneCode, DSTAutomaticHandling)
        {
            INVALIDITY_BIT_MASK = 0x0048;
            PAR_SAC_ADDRESS_MAX_LEN = 22;
            DescrizioneEvento = DescrizioneFIO2;
            MAX_Type = 25;
        }
        //Estrazione misure dal record log
        //Mi pare che il buffer sia sprovvisto del timestamp!
        //public override int EstraiMisure(byte[] rxBuffer, int iOffset, int Canale, FioLogParameters.VartabElement[] parameters, DateTime dtDateTimeStamp, bool useParametersChannel)
        //{
        //    DateTime dtTmp;
        //    iOffset = EstraiCompactDateTime(rxBuffer, iOffset, out dtTmp);
        //    if (dtTmp == DateTime.MaxValue)
        //    {
        //        return 0;
        //    }
        //    if (dtTmp != dtDateTimeStamp)
        //        LoggerManager.Info("Campione asincrono: previsto {0} è presente {1}", dtDateTimeStamp, dtTmp);
        //    return base.EstraiMisure(rxBuffer, iOffset, Canale, parameters, dtTmp, true);
        //}
        public override int EstraiMisure(byte[] rxBuffer, int iOffset, int Linea, FioLogParameters.VartabElement[] parameters, DateTime dtDateTimeStamp)
        {
            return base.EstraiMisureA(rxBuffer, iOffset, Linea, parameters, dtDateTimeStamp, true);
        }


        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            FioObjectReport request = (FioObjectReport)dataPack;
            string sLogResult = "OK";

            byte byCanale = (byte)(request.spObject.channel - 1);
            FIOObjectId tmp = request.spObject.id;
            switch (tmp)
            {
                //case FIOObjectId.FIO2ActualStatusDiagnostic:
                //    EstraiValore(request.Report, 0, out usTmp);
                //    DiagnosticMap(usTmp, DiagnosticFIO2, sr.DiagnosticInformation);
                //    sLogResult = Convert.ToString(usTmp, 2).PadLeft(16, '0');
                //    break;
                case FIOObjectId.Qb1:
                    sLogResult = Estrazione_Qbx(sr, request, 1, 0);
                    break;
                case FIOObjectId.Qb2:
                    sLogResult = Estrazione_Qbx(sr, request, 2, 0);
                    break;
                case FIOObjectId.Rec_All_Dig:
                    sLogResult = Estrazione_Rec_All_Dig(sr, request.Report, 0, 0);
                    break;
                case FIOObjectId.Rec_All_All:
                    sLogResult = Estrazione_Rec_All_Ai(sr, request.Report, 0, 0);
                    sLogResult = Estrazione_Rec_All_Dig(sr, request.Report, 284, 0);
                    break;
                case FIOObjectId.RtMacroBlockStatus:
                    sLogResult = Estrazione_RtMacroBlockStatus(sr, request, 0);
                    break;
                case FIOObjectId.AirRelativeDensity:
                    sLogResult = Estrazione_AirRelativeDensity(sr, request.Report, byCanale, 0);
                    break;
                case FIOObjectId.FIO_mode:
                    sLogResult = Estrazione_FIO_mode(sr, request.Report, byCanale, 0);
                    break;
                case FIOObjectId.AutoConnect:
                    sLogResult = Extract_Autoconnect(sr, request.Report, 1, 0);
                    break;
                default:
                    return base.EstraiDati(dataPack, sr);
            }
            LoggerManager.Info("ID {0} - Extracted '{1}': {2}", sr.IDTLT, request.spObject.id, sLogResult);
            return true;
        }

        /// <summary>
        /// Conversione dalle unità di misura del dispositivo alle unità di misura dell'MDM
        /// </summary>
        /// <param name="mr">Lettura su cui operare l'eventuale conversione</param>
        protected override void UnitConverter(MeasureDescriptor md)
        {
            //Nel FIO2, a differenza del FIO1, non ci sono conversioni da fare
        }

        #region Gestione SingleSample dai Log

        public virtual void InsertLogsInSingleSamples(IStrategyResult sr, List<MeasureDescriptor> Measures)
        {
            //Distinct senza implementare  EqualityComparer/IEquatable            
            Measures = Measures.Distinct().ToList();

            //Prendo solo le misure che posso mandare all'MDM
            Measures = Measures.Where(md => DataHelper.IsAValidSingleSampleOutType(md.Grandezza)).ToList();
            foreach (MeasureDescriptor md in Measures)
            {
                sr.SamplesList.Add(new SingleSample()
                {
                    TimeStamp = BaseTime.ConvertUTCToRemoteTime(md.Timestamp_R - BaseTime.Device.BaseUtcOffset),

                    //Qui non è necessario apportare la correzione degli outtype perchè quelli usati dal FIO
                    //sono già tra quelli ammessi per la SingleSample
                    //PhysicalQuantity = DataHelper.GetOutTypeForSingleSample(md.Grandezza),
                    PhysicalQuantity = md.Grandezza,
                    Value = CheckValidityFor(md.Check, md.Valore, md.Grandezza, sr.IDTLT)
                });
            }
        }

        protected virtual double? CheckValidityFor(ValidityCheck validity, double Valore, OutType Grandezza, string IDTLT)
        {
            //if (validity != ValidityCheck.Ok)
            //{
            //    LoggerManager.Warn("Id {0} - Not valid value of {1} for {2}", IDTLT, Valore, PhysicalQuantity);
            //}
            //Eventuale riduzione ad un valore rappresentabile con un tipo Decimal
            if (Valore <= (double)decimal.MinValue)
            {
                LoggerManager.Warn("Id {0} - Abnormal value of {1} for {2}", IDTLT, Valore, Grandezza);
                return (double)-999999;
            }
            if (Valore >= (double)decimal.MaxValue)
            {
                LoggerManager.Warn("Id {0} - Abnormal value of {1} for {2}", IDTLT, Valore, Grandezza);
                return (double)999999;
            }
            return Valore;
        }

        #endregion Gestione SingleSample dai Log

        public const UInt16 REC_ALARMS_BYTES = 20;

        public override int EstraiValore(byte[] buffer, int iOffset, out MeterEvent meResult)
        {
            meResult = ExtractRecAlarms(buffer, iOffset);
            return meResult == null ? iOffset : iOffset + REC_ALARMS_BYTES;
        }

        /// <summary>
        /// Estrae gli eventi ed indica se occorre continuare a leggere eventi daal dispositivo
        /// </summary>
        /// <param name="bWindowBuffer"></param>
        /// <param name="REC_ALARMS_FOR_WINDOW"></param>
        /// <param name="LastKnown"></param>
        /// <param name="tmpLista"></param>
        /// <returns>Continuare la lettura</returns>
        public bool ExtractRecEvents(byte[] bWindowBuffer, UInt16 REC_ALARMS_FOR_WINDOW, UInt16 LastKnown, List<MeterEvent> tmpLista)
        {
            int byteSize = bWindowBuffer.Length / REC_ALARMS_FOR_WINDOW;
            for (int i = 0; i < REC_ALARMS_FOR_WINDOW; i++)
            {
                MeterEvent tmp = ExtractRecAlarms(bWindowBuffer, i * byteSize);
                if (tmp == null)
                    return false;
                if (tmp.ProgressivoEvento <= LastKnown)
                    return false;
                tmpLista.Add(tmp);
                if (tmp.ProgressivoEvento == LastKnown + 1)
                    return false;
            }
            return true;
        }

        public string Extract_Autoconnect(IStrategyResult sr, byte[] Report, byte byCanale, int iOffset)
        {
            if (Report.Length < 18)
            {
                LoggerManager.Error("Cannot extract calling windows data.");
                return "FAIL";
            }
            sr.CurrentDeviceConfiguration.AutoConnect = AutoconnectExtract(sr, Report, byCanale, iOffset);
            return string.Format("{0}{1}", "CallingWindow: ", sr.CurrentDeviceConfiguration.AutoConnect);
        }

        public string AutoconnectExtract(IStrategyResult sr, byte[] Report, byte byCanale, int iOffset)
        {
            try
            {
                string stringData = string.Empty;
                switch (Report[0] * 256 + Report[1])
                {
                    case 0:  // Periodic quindi fisso
                        {
                            int iHour = Report[8] * 256 + Report[9];
                            int iMinute = Report[10] * 256 + Report[11];
                            int iPeriod = Report[12] * 256 + Report[13];
                            stringData = string.Format("F;{0};AAAA;MM;GG;W;{1};{2};00;;;", iPeriod, iHour, iMinute);    //Al posto della durata c'è il periodo di connessione
                        }
                        break;
                    case 1: // By Calendar: potrebbero essere preenti fino a 31 giorni ... ne prendiamo comunque 5 al max
                        uint flag_days;
                        EstraiValore(Report, 4, out flag_days);
                        if (flag_days > 0)
                        {
                            int[] dayInMonth = GetCwDayInMonth(flag_days);
                            int iHour = Report[8] * 256 + Report[9];
                            int iMinute = Report[10] * 256 + Report[11];
                            int n = Math.Min(5, dayInMonth.Length);           //MAX SIZE = 5 per scelta
                            for (int i = 0; i < n; i++)
                            {
                                int iDayMonth = dayInMonth[i] + 1;
                                stringData += string.Format("F;;AAAA;MM;{0};W;{1};{2};0;;;-", iDayMonth, iHour, iMinute);
                            }
                        }
                        if (stringData.EndsWith("-"))
                            stringData = stringData.Remove(stringData.Length - 1);
                        break;
                    case 2: //Off
                        stringData = "FFFFFFFFFFFFFFFFFFFFFFFF";
                        break;
                    default:
                        stringData = "FFFFFFFFFFFFFFFFFFFFFFFF";
                        LoggerManager.Warn("ID {0} - Undefined Callind Window Found", sr.IDTLT);
                        break;
                }
                sr.CurrentDeviceConfiguration.AutoConnect = stringData;
                LoggerManager.Debug("ID {0} - Got AUTOCONNECT: {1}", sr.IDTLT, stringData);
            }
            catch (Exception ex)
            {
                LoggerManager.Debug("Error extracting callind window for ID {0}: Error - {1}", sr.IDTLT, ex.Message);
                sr.CurrentDeviceConfiguration.AutoConnect = string.Empty;
            }
            return sr.CurrentDeviceConfiguration.AutoConnect;
        }

        public List<MeterEvent> ExtractRecAlarms(byte[] bWindowBuffer, UInt16 FromRecord, UInt16 ToRecord)
        {
            List<MeterEvent> lResult = new List<MeterEvent>();
            int n = FromRecord - ToRecord;

            for (int i = 0; i < n; i++)
            {
                MeterEvent tmp = ExtractRecAlarms(bWindowBuffer, i * REC_ALARMS_BYTES);
                if (tmp == null)
                    LoggerManager.Debug("Error extracting alarm/event {0}", FromRecord - i);
                else
                {
                    //LoggerManager.Debug("Estratto evento con alarm ID {0} e posizione {1}", tmp.ProgressivoEvento, (uint)(FromRecord - i)); //Verboso
                    tmp.ProgressivoEvento = (uint)(FromRecord - i); //Come progresivo uso la posizione dell'evento. 0 il più vecchio.
                    lResult.Add(tmp);
                }
            }
            return lResult;
        }

        private static int[] GetCwDayInMonth(uint dayInMonth)
        {
            List<int> resu = new List<int>(32);
            int mask = 1;
            for (int i = 0; i < 31; i++)
            {
                if ((dayInMonth & mask) != 0)
                    resu.Add(i);
                mask <<= 1;
            }
            return resu.ToArray();
        }

        //Da riscrivere per gestire il dispositivo MINI-DL           ALLARMI_EVENTI_MINIDL
        public MeterEvent ExtractRecAlarms(byte[] buffer, int offset)
        {
            if (buffer.Length - offset < REC_ALARMS_BYTES)
                throw new Exception("Dimensione errata per estrarre REC_ALARM");
            MeterEvent meTmp = new MeterEvent();
            DateTime dtTmp;
            UInt16 usTmp;
            UInt32 ulTmp;
            //Timestamp
            if (!EstraiRemoteDateTime(buffer, ref offset, out dtTmp))
                return null;
            meTmp.DataEvento = dtTmp;
            //Alarm ID
            if (!EstraiValore(buffer, ref offset, out usTmp))
                return null;
            meTmp.ProgressivoEvento = usTmp;
            //Tipo
            if (!EstraiValore(buffer, ref offset, out usTmp))
                return null;
            meTmp.HexEvento = usTmp.ToString("X2");
            //Num
            if (!EstraiValore(buffer, ref offset, out usTmp))
                return null;
            meTmp.InfoAggiuntive1 = usTmp.ToString("X4");
            //Status
            if (!EstraiValore(buffer, ref offset, out usTmp))
                return null;
            meTmp.InizioFine = (usTmp == 0) ? EventStartEnd.Inizio : EventStartEnd.Fine;
            //Alarm.Mask
            if (!EstraiValore(buffer, ref offset, out usTmp))
                return null;
            meTmp.Descrizione = usTmp.ToString("X2");
            //Value
            if (!EstraiValore(buffer, ref offset, out ulTmp))
                return null;
            meTmp.InfoAggiuntive2 = ulTmp.ToString("X8");

            //Se non riesco ad estrarre il valore relativo a previus value per il MINI-DL allora ritorno null.

            meTmp.SourceQueue = (int)LogSource.standard;

            return meTmp;
        }

        #region Overrides di estrazioni specifiche per registri

        protected override string Estrazione_DigICurrentValue(IStrategyResult sr, byte[] Report, byte byCanale, int offset)
        {
            ushort usTmp;
            if (EstraiValore(Report, offset, out usTmp) == 0)
                return "FAIL";
            //Real Time
            if (sr.InternalInfo.rtData != null && sr.InternalInfo.rtData.rtdResults.rtReading.GetType() == typeof(FIO2_RealTimeReading))
            {
                ((FIO2_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).Fio2.DigitalInputStatus = ConvertToBoolArray(usTmp, FIO2_RealTimeReading.DIGITAL_INPUT_NUMBER);
            }
            return "OK " + Convert.ToString(usTmp, 2).PadLeft(16, '0');
        }

        private bool[] ConvertToBoolArray(UInt16 usTmp, uint n)
        {
            if (n > 16)
                throw new Exception("Sbagliato!!!");
            //return Convert.ToString(usTmp, 2).PadLeft((int)n, '0').Select(s => s.Equals('1')).ToArray();
            bool[] Result = new bool[n];
            for (int i = 0; i < n; i++)
            {
                Result[i] = ((usTmp & (1 << i)) != 0);
            }
            return Result;
        }

        protected override string Estrazione_VersioneFirmware(IStrategyResult sr, byte[] Report, byte byCanale, int offset)
        {
            try
            {
                //Formato: NUMERI ------------------------------------
                switch (Report.Length)
                {
                    case 4:
                        sr.MeterInfo.VF = string.Format("{0}.{1} H {2}.{3} L", Report[0], Report[1], Report[2], Report[3]);
                        break;
                    default:
                        return "FAIL: invalid length for firmware version";
                }
                //Formato; OCTETSTRING -------------------------------
                //sr.MeterInfo.VF = StringByteHelper.ByteArrayToString(Report);
                //Formato: ASCII -------------------------------------
                //sr.MeterInfo.VF = Encoding.ASCII.GetString(request.Report);
                return "OK VF: " + sr.MeterInfo.VF;

            }
            catch (Exception ex)
            {
                return "FAIL extracting firmware version: " + ex.Message;
            }
        }


        protected override string Estrazione_ParLimitation(IStrategyResult sr, byte[] Report, byte byCanale, int iOffset)
        {
            try
            {
                if (((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterFlowLimitation == null)
                    ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterFlowLimitation = new FIOECUConf.ParFlowLimitation();
                FIOECUConf.ParFlowLimitation ptr = ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterFlowLimitation;
                iOffset = EstraiValore(Report, iOffset, out ptr.LIM_Mode);
                if (!EstraiValore(Report, ref iOffset, out ptr.QLim))         //Float
                    return "Fail extracting QLim";
                if (!EstraiValore(Report, ref iOffset, out ptr.DeadBand))     //Float
                    return "Fail extracting DeadBand";
                if (!EstraiValore(Report, ref iOffset, out ptr.InsBand))      //Float
                    return "Fail extracting InsBand";
                if (!EstraiValore(Report, ref iOffset, out ptr.Pmin))         //Float
                    return "Fail extracting Pmin";
                if (!EstraiValore(Report, ref iOffset, out ptr.TrqSecondi))   //UInt32
                    return "Fail extracting TrqSecondi";
                if (!EstraiValore(Report, ref iOffset, out ptr.TmaxQsecondi)) //UInt32
                    return "Fail extracting TmaxQsecondi";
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
        protected override string Estrazione_ParRemoteShtdwn(IStrategyResult sr, byte[] Report, byte byCanale, int iOffset)
        {
            try
            {
                if (((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterRemoteShtdwn == null)
                    ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterRemoteShtdwn = new FIOECUConf.ParRemoteShtdwn();
                iOffset = EstraiValore(Report, iOffset, out ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterRemoteShtdwn.IPI_mod);
                iOffset += 4;
                UInt16 usYear, usMonth, usDay, usHour, usMinute;
                iOffset = EstraiValore(Report, iOffset, out usYear);
                iOffset = EstraiValore(Report, iOffset, out usMonth);
                iOffset = EstraiValore(Report, iOffset, out usDay);
                iOffset = EstraiValore(Report, iOffset, out usHour);
                iOffset = EstraiValore(Report, iOffset, out usMinute);
                //iOffset = EstraiValore(Report, iOffset, out usSecond);
                if (!CalendarHelper.IsAValidDate(usYear, usMonth, usDay, usHour, usMinute, 0))
                {
                    return "FAIL: invalid timestamp";
                }
                ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterRemoteShtdwn.ProgrammedInstant = new DateTime(usYear, usMonth, usDay, usHour, usMinute, 0);
                iOffset = EstraiValore(Report, iOffset, out ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterRemoteShtdwn.Ps_min);
                iOffset = EstraiValore(Report, iOffset, out ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterRemoteShtdwn.QLim_Eum);
                iOffset += 2;
                return "OK";
            }
            catch (Exception ex)
            {
                return "FAIL: " + ex.Message;
            }
        }

        protected string Estrazione_AirRelativeDensity(IStrategyResult sr, byte[] Report, byte byCanale, int iOffset)
        {
            if (((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterFlowMeasure == null)
                ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterFlowMeasure = new FIOECUConf.ParFlowMeasure();
            try
            {
                FIOECUConf.ParFlowMeasure ptr = ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterFlowMeasure;
                iOffset = EstraiValore(Report, iOffset, out ptr.RelDens);
                return "OK RelDens: " + ptr.RelDens.ToString();
            }
            catch (Exception ex)
            {
                return "FAIL: " + ex.Message;
            }
        }

        protected string Estrazione_FIO_mode(IStrategyResult sr, byte[] Report, byte byCanale, int iOffset)
        {
            //if (((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterFlowMeasure == null)
            //    ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterFlowMeasure = new FIOECUConf.ParFlowMeasure();
            try
            {
                UInt32 tmp;
                iOffset = EstraiValore(Report, iOffset, out tmp);
                ((FIOECUConf)sr.CurrentDeviceConfiguration).FIO_mode = tmp;
                return "OK FIO_mode: 0x" + tmp.ToString("X4");
            }
            catch (Exception ex)
            {
                return "FAIL: " + ex.Message;
            }
        }


        protected override string Estrazione_ParFlowMeasure1(IStrategyResult sr, byte[] Report, byte byCanale, int iOffset)
        {
            if (((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterFlowMeasure == null)
                ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterFlowMeasure = new FIOECUConf.ParFlowMeasure();
            try
            {
                iOffset = EstraiValore(Report, iOffset, out ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterFlowMeasure.K0_1);
                iOffset = EstraiValore(Report, iOffset, out ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterFlowMeasure.Kf_1);
                iOffset += 4;
                iOffset = EstraiValore(Report, iOffset, out ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterFlowMeasure.Calculation1);
                iOffset = EstraiValore(Report, iOffset, out ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterFlowMeasure.PresChannel1);
                ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterFlowMeasure.TipoReg1 = StringByteHelper.StripNonVisibleChar(Encoding.ASCII.GetString(Report, iOffset, 16));
                return "OK";
            }
            catch (Exception ex)
            {
                return "FAIL: " + ex.Message;
            }
        }
        protected override string Estrazione_ParFlowMeasure2(IStrategyResult sr, byte[] Report, byte byCanale, int iOffset)
        {
            if (((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterFlowMeasure == null)
                ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterFlowMeasure = new FIOECUConf.ParFlowMeasure();
            try
            {
                iOffset = EstraiValore(Report, iOffset, out ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterFlowMeasure.K0_2);
                iOffset = EstraiValore(Report, iOffset, out ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterFlowMeasure.Kf_2);
                iOffset += 4;
                iOffset = EstraiValore(Report, iOffset, out ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterFlowMeasure.Calculation2);
                iOffset = EstraiValore(Report, iOffset, out ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterFlowMeasure.PresChannel2);
                ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterFlowMeasure.TipoReg2 = StringByteHelper.StripNonVisibleChar(Encoding.ASCII.GetString(Report, iOffset, 16));
                return "OK";
            }
            catch (Exception ex)
            {
                return "FAIL: " + ex.Message;
            }
        }

        protected override string Estrazione_RtMacroBlock2(IStrategyResult sr, byte[] Report, byte byCanale)
        {
            //Puntatore per semplificare
            if (sr.InternalInfo.rtData == null)
            {
                //Se la struttura non era stata creata non DEVE essere usata!
                return "not required: skipped";
            }
            FIO2_RealTimeReading.FIO2SpecificReadings ptr = ((FIO2_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).Fio2;
            //Estrazione letture RT
            //Verifica della lunghezza per fare un solo test
            if (Report.Length != 120)
                return "Bad format!";
            //Patm
            float Patm;
            float fTmp;
            ValidityCheck PdCheck;
            ValidityCheck Pu1Check;
            ValidityCheck Pu2Check;
            ValidityCheck PTankCheck;
            EstraiValore(Report, 56, out Patm);
            ptr.Pd = ExtractPressure(Report, 0, Patm, out PdCheck);
            ptr.Pu1 = ExtractPressure(Report, 14, Patm, out Pu1Check);
            ptr.Pu2 = ExtractPressure(Report, 28, Patm, out Pu2Check);
            ptr.Ptank = ExtractPressure(Report, 42, Patm, out PTankCheck);
            ptr.PdCheck = PdCheck;
            ptr.Pu1Check = Pu1Check;
            ptr.Pu2Check = Pu2Check;

            ////Pd
            //{
            //    UInt16 SensorType;
            //    EstraiValore(Report, 0, out SensorType);
            //    EstraiValore(Report, 6, out fTmp);
            //    UInt16 tmp;
            //    EstraiValore(Report, 10, out tmp);
            //    if (tmp == 0)
            //    {
            //        ptr.Pd = fTmp;
            //        if (SensorType == 1)
            //            ptr.Pd -= Patm;
            //    }
            //    else
            //        ptr.Pd = 99999;
            //}
            ////Pu1
            //{
            //    UInt16 SensorType;
            //    EstraiValore(Report, 14, out SensorType);
            //    EstraiValore(Report, 20, out fTmp);
            //    UInt16 tmp;
            //    EstraiValore(Report, 24, out tmp);
            //    if (tmp == 0)
            //    {
            //        ptr.Pu1 = fTmp;
            //        if (SensorType == 1)
            //            ptr.Pu1 -= Patm;
            //    }
            //    else
            //        ptr.Pu1 = 99999;
            //}
            ////Pu2
            //{
            //    UInt16 SensorType;
            //    EstraiValore(Report, 28, out SensorType);
            //    EstraiValore(Report, 34, out fTmp);
            //    UInt16 tmp;
            //    EstraiValore(Report, 38, out tmp);
            //    if (tmp == 0)
            //    {
            //        switch (SensorType)
            //        {
            //            case 0:
            //                ptr.Pu2 = null;
            //                break;
            //            case 1:
            //                ptr.Pu2 = fTmp - Patm;
            //                break;
            //            case 2:
            //                ptr.Pu2 = fTmp;
            //                break;
            //            default:
            //                throw new Exception("Invalid sensor type");
            //        }
            //    }
            //    else
            //        ptr.Pu2 = 99999;
            //}
            //T
            {
                EstraiValore(Report, 70, out fTmp);
                ptr.Temperature = fTmp;
            }
            //Disp_1
            {
                UInt16 OpeningType;
                EstraiValore(Report, 78, out OpeningType);
                if (OpeningType == 0)
                    ptr.Opening1 = null;
                else
                {
                    EstraiValore(Report, 80, out fTmp);
                    ptr.Opening1 = fTmp;
                }
            }
            //Disp_2
            {
                UInt16 OpeningType;
                EstraiValore(Report, 86, out OpeningType);
                if (OpeningType == 0)
                    ptr.Opening2 = null;
                else
                {
                    EstraiValore(Report, 88, out fTmp);
                    ptr.Opening2 = fTmp;
                }
            }
            //DI
            {
                UInt16 usValue;
                EstraiValore(Report, 118, out usValue);
                //Nel Fio2 sono presenti 6 allarmi digitali, ma per compatibilità col FIO2 GRDF dove se ne devono gestire 8
                //utilizzo un array di 8 elementi.
                UInt16 wMask = 1;
                for (int i = 0; i < FIO2_RealTimeReading.DIGITAL_INPUT_NUMBER; i++, wMask <<= 1)
                {
                    ptr.DigitalInputStatus[i] = ((usValue & wMask) != 0);
                }
            }
            string seed = string.Format("1->{0}: ", FIO2_RealTimeReading.DIGITAL_INPUT_NUMBER);

            return string.Format("DONE - Pd: {0}, Pu1 {1}, Pu2 {2}, T: {3}, Disp1: {4}, Disp2: {5}, DI: {6}, Ptank:{7}",
                ptr.Pd,
                ptr.Pu1,
                ptr.Pu2,
                ptr.Temperature,
                ptr.Opening1,
                ptr.Opening2,
                //ptr.DigitalInputStatus.Aggregate("1->8: ", (a, b) => a + (b ? "+" : "-")));
                ptr.DigitalInputStatus.Aggregate(seed, (a, b) => a + (b ? "+" : "-")),
                ptr.Ptank);
        }

        //private float? ExtractPressure(byte[] buffer, int offset, float Patm)
        //{
        //    UInt16 usSensorType;
        //    float fValue;
        //    UInt16 usValidity;
        //    EstraiValore(buffer, offset + 0, out usSensorType);
        //    EstraiValore(buffer, offset + 6, out fValue);
        //    EstraiValore(buffer, offset + 10, out usValidity);
        //    if (usValidity == 0)
        //    {
        //        switch (usSensorType)
        //        {
        //            case 0:
        //                return null;
        //            case 1:
        //                return fValue - Patm;
        //            case 2:
        //                return fValue;
        //            default:
        //                throw new Exception("Invalid sensor type");
        //        }
        //    }
        //    else
        //        return 99999;
        //}

        private float? ExtractPressure(byte[] buffer, int offset, float Patm, out ValidityCheck check)
        {
            check = ValidityCheck.Ok;
            UInt16 usSensorType;
            float fValue;
            UInt16 usValidity;
            EstraiValore(buffer, offset + 0, out usSensorType);
            EstraiValore(buffer, offset + 6, out fValue);
            EstraiValore(buffer, offset + 10, out usValidity);
            if (usValidity == 0)
            {
                switch (usSensorType)
                {
                    case 0:
                        return null;
                    case 1:
                        return fValue - Patm;
                    case 2:
                        return fValue;
                    default:
                        throw new Exception("Invalid sensor type");
                }
            }
            else
            {
                check = ValidityCheck.Invalid;
                return 99999;
            }
        }

        protected override string Estrazione_Counters(IStrategyResult sr, byte[] Report, byte byCanale, int iOffset)
        {
            string sLog = string.Empty;
            if (sr.InternalInfo.rtData != null)
            {
                if (Report.Length < 8)
                    return "FAIL: not enough data";
                UInt16 usTmp1, usTmp2, usTmp3, usTmp4;
                iOffset = EstraiValore(Report, iOffset, out usTmp1);
                ((FIO2_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).Fio2.CntUp1 = usTmp1;
                iOffset = EstraiValore(Report, iOffset, out usTmp2);
                ((FIO2_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).Fio2.CntDown1 = usTmp2;
                iOffset = EstraiValore(Report, iOffset, out usTmp3);
                ((FIO2_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).Fio2.CntUp2 = usTmp3;
                iOffset = EstraiValore(Report, iOffset, out usTmp4);
                ((FIO2_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).Fio2.CntDown2 = usTmp4;
                sLog = string.Format(" 1: Up [{0}] Down [{1}] - 2: Up [{2}] Down [{3}]", usTmp1, usTmp2, usTmp3, usTmp4);
            }
            return "OK " + sLog;
        }

        //Ottimizzare unificando con il metodo base
        protected override string Estrazione_Rec_All_Ai(IStrategyResult sr, byte[] Report, byte byCanale, int unused)
        {
            if (sr.InternalInfo.rtData == null)
            {
                return "not required: skipped";
            }

            if (sr.InternalInfo.rtData.rtdResults.rtReading == null)
                sr.InternalInfo.rtData.rtdResults.rtReading = new FIO2_RealTimeReading();
            if (sr.InternalInfo.rtData.rtdResults.rtParameter == null)
                sr.InternalInfo.rtData.rtdResults.rtParameter = new FIO_RealTimeParameter(1);

            //Verifica della lunghezza se OK tutto il resto va bene per forza
            if (Report.Length != 216)
                return "Bad format!";

            //Puntatore per semplificare
            FIOECUConf.ParAnalogThreshold ptrParameter = ((FIO_RealTimeParameter)(sr.InternalInfo.rtData.rtdResults.rtParameter)).ECUParn[0].ParameterAnalogThreshold;
            if (ptrParameter == null)
            {
                ptrParameter = ((FIO_RealTimeParameter)(sr.InternalInfo.rtData.rtdResults.rtParameter)).ECUParn[0].ParameterAnalogThreshold = new FIOECUConf.ParAnalogThreshold();
            }
            string sLog = "[Max,FH,HH,H,L,LL,FL] ";
            UInt16 grandezza;
            for (int i = 0; i < 6; i++)
            {
                //Aggiornamento parametri
                EstraiValore(Report, (36 * i), out grandezza);
                ptrParameter.AnalogueAlarm[i].Grandezza = (FIOECUConf.TipoGrandezza)grandezza;

                EstraiValore(Report, (36 * i) + 2, out ptrParameter.AnalogueAlarm[i].Threshold_FLS.Value);
                EstraiValore(Report, (36 * i) + 6, out ptrParameter.AnalogueAlarm[i].Threshold_AA.Value);
                EstraiValore(Report, (36 * i) + 10, out ptrParameter.AnalogueAlarm[i].Threshold_A.Value);
                EstraiValore(Report, (36 * i) + 14, out ptrParameter.AnalogueAlarm[i].Threshold_B.Value);
                EstraiValore(Report, (36 * i) + 18, out ptrParameter.AnalogueAlarm[i].Threshold_BB.Value);
                EstraiValore(Report, (36 * i) + 20, out ptrParameter.AnalogueAlarm[i].Threshold_FLI.Value);
                EstraiValore(Report, (36 * i) + 24, out ptrParameter.AnalogueAlarm[i].Threshold_EXC.Value);

                UInt16 usMascheraEventi;
                EstraiValore(Report, (36 * i) + 30, out usMascheraEventi);
                ptrParameter.EnableMaskEventSet(i, usMascheraEventi);

                UInt16 usMascheraAllarmi;
                EstraiValore(Report, (36 * i) + 32, out usMascheraAllarmi);
                ptrParameter.EnableMaskAlarmSet(i, usMascheraAllarmi);

                //Aggiornamento letture
                UInt16 usStatoCorrente;
                EstraiValore(Report, (36 * i) + 34, out usStatoCorrente);

                UInt16 usRapporto = (UInt16)(usStatoCorrente & (usMascheraAllarmi | usMascheraEventi));  //Lo stato risulterà segnalato se è anche abilitato l'evento o l'allarme (in realtà l'allarme è compreso nelle'evento)

                FIO2_RealTimeReading.FIO2SpecificReadings ptrReading = ((FIO2_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).Fio2;
                ptrReading.AnalogAlarmsThresholds[i] = new FIO2_RealTimeReading.AnalogAlarmThresholds((FIOECUConf.TipoGrandezza)grandezza, usRapporto);
                sLog += string.Format("({0}) {1}: [{2}] ", i + 1, ptrReading.AnalogAlarmsThresholds[i].Grandezza, ptrReading.AnalogAlarmsThresholds[i]);


                ((FIOECUConf)sr.CurrentDeviceConfiguration).ParameterAnalogThreshold.x[0] = ptrParameter; //Aggiunta il 14/02/2019
            }
            return sLog;
        }

        #endregion

        protected override string Estrazione_Diagnostic(IStrategyResult sr, byte[] Report, byte byCanale, int offset)
        {
            //Verifica della lunghezza se OK tutto il resto va bene per forza Ripescare dal FIOobjinfo §§§§
            if (Report.Length != 4)
                return string.Format("Bad format: buffer length is {0} instead of 4 byte", Report.Length);

            UInt32 ulTmp;
            if (!EstraiValore(Report, ref offset, out ulTmp))     //Mpt_status
                return "Extraction error";

            sr.DiagnosticInformation.AddRange(StringBitHelper.BitmappedFlagsToList(ulTmp, DiagnosticFIO2));

            if (sr.InternalInfo.rtData != null)
            {
                if (sr.InternalInfo.rtData.rtdResults == null)
                    sr.InternalInfo.rtData.rtdResults.rtReading = new FIO2_RealTimeReading();
                ((FIO2_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).Fio2.Diagnostic = ulTmp;
            }
            string sLog = StringBitHelper.DecodeBitMask(ulTmp, DiagnosticDescriptionFIO2, ',');
            return string.Format("Diagnostic: {0}b [{1}]", Convert.ToString(ulTmp, 2).PadLeft(32, '0'), sLog);
        }

        static MeterDiag?[] DiagnosticFIO2 = new MeterDiag?[] {
                MeterDiag.Low_battery,                      //Low_battery
                MeterDiag.Allarme_generico,                 //General alarm
                MeterDiag.Pressione_upstream_fuori_range,   //Alarm pressure Pu1
                MeterDiag.Pressione_upstream_fuori_range,   //Alarm pressure Pu2
                MeterDiag.Temperatura_fuori_range,          //Alarm temperature
                MeterDiag.Disallineamento_clock,            //RTC error (time difference > 10')
                MeterDiag.Pressione_fuori_range,            //Alarm pressure Pd
                MeterDiag.Allarme_non_gestito,              //Alarm pressure Ptank
                MeterDiag.Allarme_non_gestito,              //Alarm spostamento 1
                MeterDiag.Allarme_non_gestito,              //Alarm spostamento 2
                MeterDiag.Allarme_non_gestito,              //Alarm velocità 1
                MeterDiag.Allarme_non_gestito,              //Alarm velocità 2
                MeterDiag.Stato_non_previsto,               //ECU functions error
                MeterDiag.Errore_attuazione,                //Irregular regulation (block/ timeout)
                MeterDiag.Flusso_inverso,                   //Back-pressure (ongoing wait)
                MeterDiag.Stato_non_previsto,               //Failure TPM (?)
                null,                                       //External power present
                null,                                       //Battery recharge failure
                null,                                       //Signal quality too low
                MeterDiag.Allarme_generico,                 //Alarms logged
                MeterDiag.Allarme_non_gestito,              //Cannot send SMS (no space in queue)
                null,                                       //Cannot send SMS (configuration missing)
                null,                                       //Cannot send SMS (other)
                null,                                       //Ongoing data call
                null,                                       //HW Reset
                null,                                       //Programmed maintenance date expired
                null,                                       //Modem error
        };

        static string[] DiagnosticDescriptionFIO2 = new string[] {
                "Low_battery",
                "General alarm",
                "Alarm pressure Pu1",
                "Alarm pressure Pu2",
                "Alarm temperature",
                "RTC error (time difference > 10')",
                "Alarm pressure Pd",
                "Alarm pressure Ptank",
                "Alarm spostamento 1",
                "Alarm spostamento 2",
                "Alarm velocità 1",
                "Alarm velocità 2",
                "ECU functions error",
                "Irregular regulation (block/ timeout)",
                "Back-pressure (ongoing wait)",
                "Failure TPM (?)",
                "External power present",
                "Battery recharge failure",
                "Signal quality too low",
                "Alarms logged",
                "Cannot send SMS (no space in queue)",
                "Cannot send SMS (configuration missing)",
                "Cannot send SMS (other)",
                "Ongoing data call",
                "HW Reset",
                "Programmed maintenance date expired",
                "Modem error",
                "UNUSED",
                "UNUSED",
                "UNUSED",
                "UNUSED",
                "UNUSED"
        };

        protected override string Estrazione_MaintenanceStatus(IStrategyResult sr, byte[] Report, byte byCanale, int offset)
        {
            if (sr.InternalInfo.rtData == null)
            {
                return "Not required: skipped";
            }
            //if (sr.InternalInfo.rtData == null)
            //{
            //    sr.InternalInfo.rtData = new RealTimeData();
            //    sr.InternalInfo.rtData.rtdResults.rtReading = new FIO2_RealTimeReading();
            //}

            if (Report.Length != 2)
                return string.Format("Bad format: buffer length is {0} instead of 2 byte", Report.Length);

            FIO2_RealTimeReading.FIO2SpecificReadings ptr = ((FIO2_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).Fio2;
            UInt16 uiTmp;
            if (!EstraiValore(Report, ref offset, out uiTmp))
                return "Extraction error";

            ptr.MaintenanceStatus = (bool?)(uiTmp > 0);
            return string.Format("Maintenance status {0}", uiTmp > 0 ? "ON" : "OFF");
        }

        protected string Estrazione_RtMacroBlockStatus(IStrategyResult sr, FioObjectReport request, int iOffset)
        {
            if (sr.InternalInfo.rtData == null)
            {
                return "Not required: skipped";
            }
            //Verifica della lunghezza se OK tutto il resto va bene per forza
            if (request.Report.Length != 26)
                return string.Format("Bad format: buffer length is {0} instead of 26 byte", request.Report.Length);
            //Puntatore per semplificare
            FIO2_RealTimeReading.FIO2SpecificReadings ptr = ((FIO2_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).Fio2;
            UInt16 usTmp;
            EstraiValore(request.Report, iOffset, out usTmp);         //Mpt_status
            //ptr.CurrentModulationStyle = (FIO2_RealTimeReading.ModulationStyle)(usTmp & 0x03);    //Da spostare nei parametri.
            FIO2_RealTimeReading.ModulationStyle CurrentModulationStyle = (FIO2_RealTimeReading.ModulationStyle)(usTmp & 0x03);
            ptr.BackPressureStatus = ((usTmp & 0x80) != 0);

            Estrazione_P_Setpoint(sr, request.Report, 1, 10);         //PSetpoint

            EstraiValore(request.Report, iOffset + 18, out usTmp);    //RegulationStatus
            ptr.CurrentModulationStatus = (FIO2_RealTimeReading.ModulationStatus)usTmp;

            EstraiValore(request.Report, iOffset + 20, out usTmp);    //EmergencyStatus
            ptr.EmergencyStatus = (usTmp != 0);

            Estrazione_LIM_Status(sr, request.Report, 1, 24);         //LIM_status

            EstraiValore(request.Report, iOffset + 32, out usTmp);    //DisconnectStatus
            ptr.CurrentDisconnectionStatus = (FIO2_RealTimeReading.DisconnectStatus)usTmp;

            return string.Format("Modulation style: {0} ({1}), BackPressure status: {2}, Limitation status: {3}, P_SetPoint: {4}, Disconnection Status: {5}",
                CurrentModulationStyle,
                ptr.CurrentModulationStatus,
                ptr.BackPressureStatus,
                ptr.CurrentLimitationStatus,
                ptr.P_SetPoint,
                ptr.CurrentDisconnectionStatus);
        }

        protected virtual string Estrazione_Rec_All_Dig(IStrategyResult sr, byte[] Report, int Offset, byte byCanale)
        {
            if (sr.InternalInfo.rtData == null)
            {
                sr.InternalInfo.rtData = new RealTimeData();
                sr.InternalInfo.rtData.rtdResults.rtReading = new FIO2_RealTimeReading();
            }
            //Verifica della lunghezza se OK tutto il resto va bene per forza
            if (Report.Length < Offset + 20)
                return string.Format("Bad format: not enough data to extract Digital status & alarm (buffer lengh {0} with offset {1} for 20 bytes", Report.Length, Offset);
            //Puntatore per semplificare
            FIO2_RealTimeReading.FIO2SpecificReadings ptr = ((FIO2_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).Fio2;
            UInt16 usStatoCorrente;
            EstraiValore(Report, 18, out usStatoCorrente);

            UInt16 usMascheraAllarmi;
            EstraiValore(Report, 4, out usMascheraAllarmi);

            int iAllarmiAttivi = usStatoCorrente & usMascheraAllarmi;

            string sLog = "Digital input alarm";
            int i, mask;
            for (i = 0, mask = 1; i < ptr.DigitalInputAlarm.Length; i++, mask *= 2)
            {
                ptr.DigitalInputAlarm[i] = ((iAllarmiAttivi & mask) != 0);
                ptr.DigitalInputStatus[i] = ((usStatoCorrente & mask) != 0);        //È lo stesso che viene letto dalo Slave 2 (acquisizione)?
                sLog += string.Format(" - {0} {1}", i + 1, ptr.DigitalInputAlarm[i]);
            }
            return sLog;
        }

        static readonly string[] AnalogTypes = new string[] {       "",    "Pu1",     "Pu2",    "Pd",     "T",
                                                              "TotVm1", "TotVb1", "TotVme1", "TotVm2", "TotVb2", "TotVme2",
                                                               "TotVm",  "TotVb",  "TotVme",    "Qm1",    "Qm2",      "Qm",
                                                                 "Qb1",    "Qb2",      "Qb",    "Vm1",    "Vm2",      "Vm",
                                                                 "Vb1",    "Vb2",      "Vb",   "Vme1",   "Vme2",     "Vme",
                                                              "Speed1", "Speed2",    "Diag",  "Ptank",
                                                              "Displ1", "Displ2",    "Patm",   "Tenv" };


        protected string Estrazione_Qbx(IStrategyResult sr, FioObjectReport request, byte byCanale, int offset)
        {
            float fTmp;
            if (EstraiValore(request.Report, offset, out fTmp) == 0)
                return "FAIL";
            //Real Time
            if (sr.InternalInfo.rtData != null)
                if (byCanale != 2)
                    ((FIO2_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).Fio2.Qb1 = fTmp;
                else
                    ((FIO2_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).Fio2.Qb2 = fTmp;
            return string.Format("OK Qb{0} = {1:0.000}", byCanale, fTmp);
        }

        protected override int EstraiDatiProfiloFascia(ref FIOECUConf.FasciaProfilo fascia, byte[] rxBuffer, int iOffset)
        {
            iOffset = base.EstraiDatiProfiloFascia(ref fascia, rxBuffer, iOffset);
            float fTmp;
            iOffset = EstraiValore(rxBuffer, iOffset, out fTmp);
            fascia.QLim = fTmp;
            return iOffset;
        }

        #region PostProcess

        public override void ProcessaDatiEvento(MeterEvent meterEv, string sLogHead)
        {
            ushort.TryParse(meterEv.HexEvento, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out ushort usTipo);
            ushort.TryParse(meterEv.InfoAggiuntive1, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out ushort usSignalID);
            ushort.TryParse(meterEv.Descrizione, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out ushort usAlarmMask);
            //meterEv.IdLinea = 0;
            // meterEv.IdLinea = 1;    //Nel RealTime gli eventi raccolti dal MDM non possono avere IdLinea=0 Si vengono quindi a creare doppioni quando arrivano eventi sia da Receiving che da RT. Per ora, forzando a 1 questo valore, si aggira il problema
            if (usTipo > MAX_Type)
            {
                meterEv.Descrizione = "Tipo allarme sconosciuto: 0x" + usTipo.ToString("X");
                meterEv.InfoAggiuntive1 = string.Format("Signal ID: 0x{0:X} Alarm Mask 0x{1:X}", usSignalID, usAlarmMask);
                meterEv.InfoAggiuntive2 = "Value: 0x" + meterEv.InfoAggiuntive2;
                meterEv.GlobalID = EgId.Unknown;
            }
            else
            {
                EgId.EInfoFIO EventDescriptor = GetEventDescription(usTipo, usSignalID, usAlarmMask);
                meterEv.Descrizione = EventDescriptor.description;
                meterEv.InfoAggiuntive1 = EventDescriptor.Info1;
                meterEv.GlobalID = EventDescriptor.globalID;
                if (EventDescriptor.ForcePhase)
                    meterEv.InizioFine = EventDescriptor.fase;
                if (meterEv.Descrizione != "[UNKNOWN EVENT]")
                {
                    switch (usTipo)
                    {
                        case 0: //analog
                            float fValore;
                            EstraiValore(StringByteHelper.StringToByteArray(meterEv.InfoAggiuntive2), 0, out fValore);
                            meterEv.InfoAggiuntive2 = fValore.ToString();
                            break;
                        case 1: //counter
                            uint uiResult;
                            EstraiValore(StringByteHelper.StringToByteArray(meterEv.InfoAggiuntive2), 0, out uiResult);
                            meterEv.InfoAggiuntive2 = uiResult.ToString();
                            break;
                        case 2: //digital
                            EstraiValore(StringByteHelper.StringToByteArray(meterEv.InfoAggiuntive2), 0, out uiResult);
                            meterEv.InfoAggiuntive2 = uiResult.ToString();
                            break;
                        default:
                            break;
                    }
                }

            }
        }


        protected EgId.EInfoFIO GetEventDescription(ushort Tipo, ushort Num, ushort Thr)
        {
            ushort ID;
            try
            {
                if ((Tipo == 0) || (Tipo == 1))  //Analog e Counter
                {
                    ID = Convert.ToUInt16((Tipo) * 1000 + Num * 10 + DecodeMask(Thr));
                }
                else if (Tipo == 2)  //Digital Input
                {
                    ID = Convert.ToUInt16((Tipo) * 1000 + Num * 10 + Thr);
                }
                else
                {
                    ID = Convert.ToUInt16((Tipo) * 1000 + Num * 10 + 0);
                }
                return GetEventDescription(ID, 0);
            }
            catch
            {
                return new EgId.EInfoFIO("[UNKNOWN EVENT]", "", EventStartEnd.NonDefinito, EgId.Unknown, true);
            }

        }
        public ushort DecodeMask(ushort Th)
        {
            switch (Th)
            {
                case 0x01:    //Fault threshold low
                    return 0;
                case 0x02:    //Alarm threshold low-low
                    return 1;
                case 0x04:    //Alarm threshold low
                    return 2;
                case 0x08:    //Alarm threshold high
                    return 3;
                case 0x10:    //Alarm threshold high-high
                    return 4;
                case 0x20:    //Fault threshold high
                    return 5;
                case 0x40:    //Threshold max range
                    return 6;
                default:
                    return 7; // nel dizionario non c'è il 7 e quindi si esce con Unknown Event
            }
        }

        protected virtual EgId.EInfoFIO GetEventDescription(ushort id, LogSource logSrc)
        {
            EgId.EInfoFIO Result;
            if (FIO2_EventDescription.TryGetValue(id, out Result))
                return Result;
            return new EgId.EInfoFIO("[UNKNOWN EVENT]", "", EventStartEnd.NonDefinito, EgId.Unknown, true);

        }

        public static readonly Dictionary<int, EgId.EInfoFIO> FIO2_EventDescription = new Dictionary<int, EgId.EInfoFIO>()
        {
            { 10, new EgId.EInfoFIO("Analog: Upstream pressure line 1", "Fault threshold low", EventStartEnd.NonDefinito, EgId.UpstreamPressureLine1_FaultThresholdLow, false) },
            { 11, new EgId.EInfoFIO("Analog: Upstream pressure line 1", "Alarm threshold low-low", EventStartEnd.NonDefinito, EgId.UpstreamPressureLine1_AlarmThresholdLowLow, false) },
            { 12, new EgId.EInfoFIO("Analog: Upstream pressure line 1", "Alarm threshold low", EventStartEnd.NonDefinito, EgId.UpstreamPressureLine1_AlarmThresholdLow, false) },
            { 13, new EgId.EInfoFIO("Analog: Upstream pressure line 1", "Alarm threshold high", EventStartEnd.NonDefinito, EgId.UpstreamPressureLine1_AlarmThresholdHigh, false) },
            { 14, new EgId.EInfoFIO("Analog: Upstream pressure line 1", "Alarm threshold high-high", EventStartEnd.NonDefinito, EgId.UpstreamPressureLine1_AlarmThresholdHighHigh, false) },
            { 15, new EgId.EInfoFIO("Analog: Upstream pressure line 1", "Fault threshold high", EventStartEnd.NonDefinito, EgId.UpstreamPressureLine1_FaultThresholdHigh, false) },
            { 16, new EgId.EInfoFIO("Analog: Upstream pressure line 1", "Threshold max range", EventStartEnd.NonDefinito, EgId.UpstreamPressureLine1_ThresholdMaxRange, false) },

            { 20, new EgId.EInfoFIO("Analog: Upstream pressure line 2", "Fault threshold low", EventStartEnd.NonDefinito, EgId.UpstreamPressureLine2_FaultThresholdLow, false) },
            { 21, new EgId.EInfoFIO("Analog: Upstream pressure line 2", "Alarm threshold low-low", EventStartEnd.NonDefinito, EgId.UpstreamPressureLine2_AlarmThresholdLowLow, false) },
            { 22, new EgId.EInfoFIO("Analog: Upstream pressure line 2", "Alarm threshold low", EventStartEnd.NonDefinito, EgId.UpstreamPressureLine2_AlarmThresholdLow, false) },
            { 23, new EgId.EInfoFIO("Analog: Upstream pressure line 2", "Alarm threshold high", EventStartEnd.NonDefinito, EgId.UpstreamPressureLine2_AlarmThresholdHigh, false) },
            { 24, new EgId.EInfoFIO("Analog: Upstream pressure line 2", "Alarm threshold high-high", EventStartEnd.NonDefinito, EgId.UpstreamPressureLine2_AlarmThresholdHighHigh, false) },
            { 25, new EgId.EInfoFIO("Analog: Upstream pressure line 2", "Fault threshold high", EventStartEnd.NonDefinito, EgId.UpstreamPressureLine2_FaultThresholdHigh, false) },
            { 26, new EgId.EInfoFIO("Analog: Upstream pressure line 2", "Threshold max range", EventStartEnd.NonDefinito, EgId.UpstreamPressureLine2_ThresholdMaxRange, false) },

            { 30, new EgId.EInfoFIO("Analog: Downstream pressure", "Fault threshold low", EventStartEnd.NonDefinito, EgId.DownstreamPressure_FaultThresholdLow, false) },
            { 31, new EgId.EInfoFIO("Analog: Downstream pressure", "Alarm threshold low-low", EventStartEnd.NonDefinito, EgId.DownstreamPressure_AlarmThresholdLowLow, false) },
            { 32, new EgId.EInfoFIO("Analog: Downstream pressure", "Alarm threshold low", EventStartEnd.NonDefinito, EgId.DownstreamPressure_AlarmThresholdLow, false) },
            { 33, new EgId.EInfoFIO("Analog: Downstream pressure", "Alarm threshold high", EventStartEnd.NonDefinito, EgId.DownstreamPressure_AlarmThresholdHigh, false) },
            { 34, new EgId.EInfoFIO("Analog: Downstream pressure", "Alarm threshold high-high", EventStartEnd.NonDefinito, EgId.DownstreamPressure_AlarmThresholdHighHigh, false) },
            { 35, new EgId.EInfoFIO("Analog: Downstream pressure", "Fault threshold high", EventStartEnd.NonDefinito, EgId.DownstreamPressure_FaultThresholdHigh, false) },
            { 36, new EgId.EInfoFIO("Analog: Downstream pressure", "Threshold max range", EventStartEnd.NonDefinito, EgId.DownstreamPressure_ThresholdMaxRange, false) },

            { 40, new EgId.EInfoFIO("Analog: Gas temperature", "Fault threshold low", EventStartEnd.NonDefinito, EgId.GasTemperature_FaultThresholdLow, false) },
            { 41, new EgId.EInfoFIO("Analog: Gas temperature", "Alarm threshold low-low", EventStartEnd.NonDefinito, EgId.GasTemperature_AlarmThresholdLowLow, false) },
            { 42, new EgId.EInfoFIO("Analog: Gas temperature", "Alarm threshold low", EventStartEnd.NonDefinito, EgId.GasTemperature_AlarmThresholdLow, false) },
            { 43, new EgId.EInfoFIO("Analog: Gas temperature", "Alarm threshold high", EventStartEnd.NonDefinito, EgId.GasTemperature_AlarmThresholdHigh, false) },
            { 44, new EgId.EInfoFIO("Analog: Gas temperature", "Alarm threshold high-high", EventStartEnd.NonDefinito, EgId.GasTemperature_AlarmThresholdHighHigh, false) },
            { 45, new EgId.EInfoFIO("Analog: Gas temperature", "Fault threshold high", EventStartEnd.NonDefinito, EgId.GasTemperature_FaultThresholdHigh, false) },
            { 46, new EgId.EInfoFIO("Analog: Gas temperature", "Threshold max range", EventStartEnd.NonDefinito, EgId.GasTemperature_ThresholdMaxRange, false) },

            { 140, new EgId.EInfoFIO("Analog: Gross flow line 1", "Fault threshold low", EventStartEnd.NonDefinito, EgId.GrossFlowLine1_FaultThresholdLow, false) },
            { 141, new EgId.EInfoFIO("Analog: Gross flow line 1", "Alarm threshold low-low", EventStartEnd.NonDefinito, EgId.GrossFlowLine1_AlarmThresholdLowLow, false) },
            { 142, new EgId.EInfoFIO("Analog: Gross flow line 1", "Alarm threshold low", EventStartEnd.NonDefinito, EgId.GrossFlowLine1_AlarmThresholdLow, false) },
            { 143, new EgId.EInfoFIO("Analog: Gross flow line 1", "Alarm threshold high", EventStartEnd.NonDefinito, EgId.GrossFlowLine1_AlarmThresholdHigh, false) },
            { 144, new EgId.EInfoFIO("Analog: Gross flow line 1", "Alarm threshold high-high", EventStartEnd.NonDefinito, EgId.GrossFlowLine1_AlarmThresholdHighHigh, false) },
            { 145, new EgId.EInfoFIO("Analog: Gross flow line 1", "Fault threshold high", EventStartEnd.NonDefinito, EgId.GrossFlowLine1_FaultThresholdHigh, false) },
            { 146, new EgId.EInfoFIO("Analog: Gross flow line 1", "Threshold max range", EventStartEnd.NonDefinito, EgId.GrossFlowLine1_ThresholdMaxRange, false) },

            { 150, new EgId.EInfoFIO("Analog: Gross flow line 2", "Fault threshold low", EventStartEnd.NonDefinito, EgId.GrossFlowLine2_FaultThresholdLow, false) },
            { 151, new EgId.EInfoFIO("Analog: Gross flow line 2", "Alarm threshold low-low", EventStartEnd.NonDefinito, EgId.GrossFlowLine2_AlarmThresholdLowLow, false) },
            { 152, new EgId.EInfoFIO("Analog: Gross flow line 2", "Alarm threshold low", EventStartEnd.NonDefinito, EgId.GrossFlowLine2_AlarmThresholdLow, false) },
            { 153, new EgId.EInfoFIO("Analog: Gross flow line 2", "Alarm threshold high", EventStartEnd.NonDefinito, EgId.GrossFlowLine2_AlarmThresholdHigh, false) },
            { 154, new EgId.EInfoFIO("Analog: Gross flow line 2", "Alarm threshold high-high", EventStartEnd.NonDefinito, EgId.GrossFlowLine2_AlarmThresholdHighHigh, false) },
            { 155, new EgId.EInfoFIO("Analog: Gross flow line 2", "Fault threshold high", EventStartEnd.NonDefinito, EgId.GrossFlowLine2_FaultThresholdHigh, false) },
            { 156, new EgId.EInfoFIO("Analog: Gross flow line 2", "Threshold max range", EventStartEnd.NonDefinito, EgId.GrossFlowLine2_ThresholdMaxRange, false) },

            { 160, new EgId.EInfoFIO("Analog: Station Gross flow", "Fault threshold low", EventStartEnd.NonDefinito, EgId.StationGrossFlow_FaultThresholdLow, false) },
            { 161, new EgId.EInfoFIO("Analog: Station Gross flow", "Alarm threshold low-low", EventStartEnd.NonDefinito, EgId.StationGrossFlow_AlarmThresholdLowLow, false) },
            { 162, new EgId.EInfoFIO("Analog: Station Gross flow", "Alarm threshold low", EventStartEnd.NonDefinito, EgId.StationGrossFlow_AlarmThresholdLow, false) },
            { 163, new EgId.EInfoFIO("Analog: Station Gross flow", "Alarm threshold high", EventStartEnd.NonDefinito, EgId.StationGrossFlow_AlarmThresholdHigh, false) },
            { 164, new EgId.EInfoFIO("Analog: Station Gross flow", "Alarm threshold high-high", EventStartEnd.NonDefinito, EgId.StationGrossFlow_AlarmThresholdHighHigh, false) },
            { 165, new EgId.EInfoFIO("Analog: Station Gross flow", "Fault threshold high", EventStartEnd.NonDefinito, EgId.StationGrossFlow_FaultThresholdHigh, false) },
            { 166, new EgId.EInfoFIO("Analog: Station Gross flow", "Threshold max range", EventStartEnd.NonDefinito, EgId.StationGrossFlow_ThresholdMaxRange, false) },

            { 170, new EgId.EInfoFIO("Analog: Net flow line 1", "Fault threshold low", EventStartEnd.NonDefinito, EgId.NetFlowLine1_FaultThresholdLow, false) },
            { 171, new EgId.EInfoFIO("Analog: Net flow line 1", "Alarm threshold low-low", EventStartEnd.NonDefinito, EgId.NetFlowLine1_AlarmThresholdLowLow, false) },
            { 172, new EgId.EInfoFIO("Analog: Net flow line 1", "Alarm threshold low", EventStartEnd.NonDefinito, EgId.NetFlowLine1_AlarmThresholdLow, false) },
            { 173, new EgId.EInfoFIO("Analog: Net flow line 1", "Alarm threshold high", EventStartEnd.NonDefinito, EgId.NetFlowLine1_AlarmThresholdHigh, false) },
            { 174, new EgId.EInfoFIO("Analog: Net flow line 1", "Alarm threshold high-high", EventStartEnd.NonDefinito, EgId.NetFlowLine1_AlarmThresholdHighHigh, false) },
            { 175, new EgId.EInfoFIO("Analog: Net flow line 1", "Fault threshold high", EventStartEnd.NonDefinito, EgId.NetFlowLine1_FaultThresholdHigh, false) },
            { 176, new EgId.EInfoFIO("Analog: Net flow line 1", "Threshold max range", EventStartEnd.NonDefinito, EgId.NetFlowLine1_ThresholdMaxRange, false) },

            { 180, new EgId.EInfoFIO("Analog: Net flow line 2", "Fault threshold low", EventStartEnd.NonDefinito, EgId.NetFlowLine2_FaultThresholdLow, false) },
            { 181, new EgId.EInfoFIO("Analog: Net flow line 2", "Alarm threshold low-low", EventStartEnd.NonDefinito, EgId.NetFlowLine2_AlarmThresholdLowLow, false) },
            { 182, new EgId.EInfoFIO("Analog: Net flow line 2", "Alarm threshold low", EventStartEnd.NonDefinito, EgId.NetFlowLine2_AlarmThresholdLow, false) },
            { 183, new EgId.EInfoFIO("Analog: Net flow line 2", "Alarm threshold high", EventStartEnd.NonDefinito, EgId.NetFlowLine2_AlarmThresholdHigh, false) },
            { 184, new EgId.EInfoFIO("Analog: Net flow line 2", "Alarm threshold high-high", EventStartEnd.NonDefinito, EgId.NetFlowLine2_AlarmThresholdHighHigh, false) },
            { 185, new EgId.EInfoFIO("Analog: Net flow line 2", "Fault threshold high", EventStartEnd.NonDefinito, EgId.NetFlowLine2_FaultThresholdHigh, false) },
            { 186, new EgId.EInfoFIO("Analog: Net flow line 2", "Threshold max range", EventStartEnd.NonDefinito, EgId.NetFlowLine2_ThresholdMaxRange, false) },

            { 190, new EgId.EInfoFIO("Analog: Station Net flow", "Fault threshold low", EventStartEnd.NonDefinito, EgId.StationNetFlow_FaultThresholdLow, false) },
            { 191, new EgId.EInfoFIO("Analog: Station Net flow", "Alarm threshold low-low", EventStartEnd.NonDefinito, EgId.StationNetFlow_AlarmThresholdLowLow, false) },
            { 192, new EgId.EInfoFIO("Analog: Station Net flow", "Alarm threshold low", EventStartEnd.NonDefinito, EgId.StationNetFlow_AlarmThresholdLow, false) },
            { 193, new EgId.EInfoFIO("Analog: Station Net flow", "Alarm threshold high", EventStartEnd.NonDefinito, EgId.StationNetFlow_AlarmThresholdHigh, false) },
            { 194, new EgId.EInfoFIO("Analog: Station Net flow", "Alarm threshold high-high", EventStartEnd.NonDefinito, EgId.StationNetFlow_AlarmThresholdHighHigh, false) },
            { 195, new EgId.EInfoFIO("Analog: Station Net flow", "Fault threshold high", EventStartEnd.NonDefinito, EgId.StationNetFlow_FaultThresholdHigh, false) },
            { 196, new EgId.EInfoFIO("Analog: Station Net flow", "Threshold max range", EventStartEnd.NonDefinito, EgId.StationNetFlow_ThresholdMaxRange, false) },

            { 290, new EgId.EInfoFIO("Analog: Gas velocity – line 1", "Fault threshold low", EventStartEnd.NonDefinito, EgId.GasVelocityLine1_FaultThresholdLow, false) },
            { 291, new EgId.EInfoFIO("Analog: Gas velocity – line 1", "Alarm threshold low-low", EventStartEnd.NonDefinito, EgId.GasVelocityLine1_AlarmThresholdLowLow, false) },
            { 292, new EgId.EInfoFIO("Analog: Gas velocity – line 1", "Alarm threshold low", EventStartEnd.NonDefinito, EgId.GasVelocityLine1_AlarmThresholdLow, false) },
            { 293, new EgId.EInfoFIO("Analog: Gas velocity – line 1", "Alarm threshold high", EventStartEnd.NonDefinito, EgId.GasVelocityLine1_AlarmThresholdHigh, false) },
            { 294, new EgId.EInfoFIO("Analog: Gas velocity – line 1", "Alarm threshold high-high", EventStartEnd.NonDefinito, EgId.GasVelocityLine1_AlarmThresholdHighHigh, false) },
            { 295, new EgId.EInfoFIO("Analog: Gas velocity – line 1", "Fault threshold high", EventStartEnd.NonDefinito, EgId.GasVelocityLine1_FaultThresholdHigh, false) },
            { 296, new EgId.EInfoFIO("Analog: Gas velocity – line 1", "Threshold max range", EventStartEnd.NonDefinito, EgId.GasVelocityLine1_ThresholdMaxRange, false) },

            { 300, new EgId.EInfoFIO("Analog: Gas velocity – line 2", "Fault threshold low", EventStartEnd.NonDefinito, EgId.GasVelocityLine2_FaultThresholdLow, false) },
            { 301, new EgId.EInfoFIO("Analog: Gas velocity – line 2", "Alarm threshold low-low", EventStartEnd.NonDefinito, EgId.GasVelocityLine2_AlarmThresholdLowLow, false) },
            { 302, new EgId.EInfoFIO("Analog: Gas velocity – line 2", "Alarm threshold low", EventStartEnd.NonDefinito, EgId.GasVelocityLine2_AlarmThresholdLow, false) },
            { 303, new EgId.EInfoFIO("Analog: Gas velocity – line 2", "Alarm threshold high", EventStartEnd.NonDefinito, EgId.GasVelocityLine2_AlarmThresholdHigh, false) },
            { 304, new EgId.EInfoFIO("Analog: Gas velocity – line 2", "Alarm threshold high-high", EventStartEnd.NonDefinito, EgId.GasVelocityLine2_AlarmThresholdHighHigh, false) },
            { 305, new EgId.EInfoFIO("Analog: Gas velocity – line 2", "Fault threshold high", EventStartEnd.NonDefinito, EgId.GasVelocityLine2_FaultThresholdHigh, false) },
            { 306, new EgId.EInfoFIO("Analog: Gas velocity – line 2", "Threshold max range", EventStartEnd.NonDefinito, EgId.GasVelocityLine2_ThresholdMaxRange, false) },

            { 320, new EgId.EInfoFIO("Analog: Tank pressure", "Fault threshold low", EventStartEnd.NonDefinito, EgId.TankPressure_FaultThresholdLow, false) },
            { 321, new EgId.EInfoFIO("Analog: Tank pressure", "Alarm threshold low-low", EventStartEnd.NonDefinito, EgId.TankPressure_AlarmThresholdLowLow, false) },
            { 322, new EgId.EInfoFIO("Analog: Tank pressure", "Alarm threshold low", EventStartEnd.NonDefinito, EgId.TankPressure_AlarmThresholdLow, false) },
            { 323, new EgId.EInfoFIO("Analog: Tank pressure", "Alarm threshold high", EventStartEnd.NonDefinito, EgId.TankPressure_AlarmThresholdHigh, false) },
            { 324, new EgId.EInfoFIO("Analog: Tank pressure", "Alarm threshold high-high", EventStartEnd.NonDefinito, EgId.TankPressure_AlarmThresholdHighHigh, false) },
            { 325, new EgId.EInfoFIO("Analog: Tank pressure", "Fault threshold high", EventStartEnd.NonDefinito, EgId.TankPressure_FaultThresholdHigh, false) },
            { 326, new EgId.EInfoFIO("Analog: Tank pressure", "Threshold max range", EventStartEnd.NonDefinito, EgId.TankPressure_ThresholdMaxRange, false) },

            { 1050, new EgId.EInfoFIO("Counter: Gross volume totalizer – line 1", "Fault threshold low", EventStartEnd.NonDefinito, EgId.GrossVolumeTotalizerLine1_FaultThresholdLow, false) },
            { 1051, new EgId.EInfoFIO("Counter: Gross volume totalizer – line 1", "Alarm threshold low-low", EventStartEnd.NonDefinito, EgId.GrossVolumeTotalizerLine1_AlarmThresholdLowLow, false) },
            { 1052, new EgId.EInfoFIO("Counter: Gross volume totalizer – line 1", "Alarm threshold low", EventStartEnd.NonDefinito, EgId.GrossVolumeTotalizerLine1_AlarmThresholdLow, false) },
            { 1053, new EgId.EInfoFIO("Counter: Gross volume totalizer – line 1", "Alarm threshold high", EventStartEnd.NonDefinito, EgId.GrossVolumeTotalizerLine1_AlarmThresholdHigh, false) },
            { 1054, new EgId.EInfoFIO("Counter: Gross volume totalizer – line 1", "Alarm threshold high-high", EventStartEnd.NonDefinito, EgId.GrossVolumeTotalizerLine1_AlarmThresholdHighHigh, false) },
            { 1055, new EgId.EInfoFIO("Counter: Gross volume totalizer – line 1", "Fault threshold high", EventStartEnd.NonDefinito, EgId.GrossVolumeTotalizerLine1_FaultThresholdHigh, false) },

            { 1060, new EgId.EInfoFIO("Counter: Net volume totalizer – line 1", "Fault threshold low", EventStartEnd.NonDefinito, EgId.NetVolumeTotalizerLine1_FaultThresholdLow, false) },
            { 1061, new EgId.EInfoFIO("Counter: Net volume totalizer – line 1", "Alarm threshold low-low", EventStartEnd.NonDefinito, EgId.NetVolumeTotalizerLine1_AlarmThresholdLowLow, false) },
            { 1062, new EgId.EInfoFIO("Counter: Net volume totalizer – line 1", "Alarm threshold low", EventStartEnd.NonDefinito, EgId.NetVolumeTotalizerLine1_AlarmThresholdLow, false) },
            { 1063, new EgId.EInfoFIO("Counter: Net volume totalizer – line 1", "Alarm threshold high", EventStartEnd.NonDefinito, EgId.NetVolumeTotalizerLine1_AlarmThresholdHigh, false) },
            { 1064, new EgId.EInfoFIO("Counter: Net volume totalizer – line 1", "Alarm threshold high-high", EventStartEnd.NonDefinito, EgId.NetVolumeTotalizerLine1_AlarmThresholdHighHigh, false) },
            { 1065, new EgId.EInfoFIO("Counter: Net volume totalizer – line 1", "Fault threshold high", EventStartEnd.NonDefinito, EgId.NetVolumeTotalizerLine1_FaultThresholdHigh, false) },

            { 1070, new EgId.EInfoFIO("Counter: Error gross volume totalizer – line 1", "Fault threshold low", EventStartEnd.NonDefinito, EgId.ErrorGrossVolumeTotalizerLine1_FaultThresholdLow, false) },
            { 1071, new EgId.EInfoFIO("Counter: Error gross volume totalizer – line 1", "Alarm threshold low-low", EventStartEnd.NonDefinito, EgId.ErrorGrossVolumeTotalizerLine1_AlarmThresholdLowLow, false) },
            { 1072, new EgId.EInfoFIO("Counter: Error gross volume totalizer – line 1", "Alarm threshold low", EventStartEnd.NonDefinito, EgId.ErrorGrossVolumeTotalizerLine1_AlarmThresholdLow, false) },
            { 1073, new EgId.EInfoFIO("Counter: Error gross volume totalizer – line 1", "Alarm threshold high", EventStartEnd.NonDefinito, EgId.ErrorGrossVolumeTotalizerLine1_AlarmThresholdHigh, false) },
            { 1074, new EgId.EInfoFIO("Counter: Error gross volume totalizer – line 1", "Alarm threshold high-high", EventStartEnd.NonDefinito, EgId.ErrorGrossVolumeTotalizerLine1_AlarmThresholdHighHigh, false) },
            { 1075, new EgId.EInfoFIO("Counter: Error gross volume totalizer – line 1", "Fault threshold high", EventStartEnd.NonDefinito, EgId.ErrorGrossVolumeTotalizerLine1_FaultThresholdHigh, false) },

            { 1080, new EgId.EInfoFIO("Counter: Gross volume totalizer – line 2", "Fault threshold low", EventStartEnd.NonDefinito, EgId.GrossVolumeTotalizerLine2_FaultThresholdLow, false) },
            { 1081, new EgId.EInfoFIO("Counter: Gross volume totalizer – line 2", "Alarm threshold low-low", EventStartEnd.NonDefinito, EgId.GrossVolumeTotalizerLine2_AlarmThresholdLowLow, false) },
            { 1082, new EgId.EInfoFIO("Counter: Gross volume totalizer – line 2", "Alarm threshold low", EventStartEnd.NonDefinito, EgId.GrossVolumeTotalizerLine2_AlarmThresholdLow, false) },
            { 1083, new EgId.EInfoFIO("Counter: Gross volume totalizer – line 2", "Alarm threshold high", EventStartEnd.NonDefinito, EgId.GrossVolumeTotalizerLine2_AlarmThresholdHigh, false) },
            { 1084, new EgId.EInfoFIO("Counter: Gross volume totalizer – line 2", "Alarm threshold high-high", EventStartEnd.NonDefinito, EgId.GrossVolumeTotalizerLine2_AlarmThresholdHighHigh, false) },
            { 1085, new EgId.EInfoFIO("Counter: Gross volume totalizer – line 2", "Fault threshold high", EventStartEnd.NonDefinito, EgId.GrossVolumeTotalizerLine2_FaultThresholdHigh, false) },

            { 1090, new EgId.EInfoFIO("Counter: Net volume totalizer – line 2", "Fault threshold low", EventStartEnd.NonDefinito, EgId.NetVolumeTotalizerLine2_FaultThresholdLow, false) },
            { 1091, new EgId.EInfoFIO("Counter: Net volume totalizer – line 2", "Alarm threshold low-low", EventStartEnd.NonDefinito, EgId.NetVolumeTotalizerLine2_AlarmThresholdLowLow, false) },
            { 1092, new EgId.EInfoFIO("Counter: Net volume totalizer – line 2", "Alarm threshold low", EventStartEnd.NonDefinito, EgId.NetVolumeTotalizerLine2_AlarmThresholdLow, false) },
            { 1093, new EgId.EInfoFIO("Counter: Net volume totalizer – line 2", "Alarm threshold high", EventStartEnd.NonDefinito, EgId.NetVolumeTotalizerLine2_AlarmThresholdHigh, false) },
            { 1094, new EgId.EInfoFIO("Counter: Net volume totalizer – line 2", "Alarm threshold high-high", EventStartEnd.NonDefinito, EgId.NetVolumeTotalizerLine2_AlarmThresholdHighHigh, false) },
            { 1095, new EgId.EInfoFIO("Counter: Net volume totalizer – line 2", "Fault threshold high", EventStartEnd.NonDefinito, EgId.NetVolumeTotalizerLine2_FaultThresholdHigh, false) },

            { 1100, new EgId.EInfoFIO("Counter: Error gross volume totalizer – line 2", "Fault threshold low", EventStartEnd.NonDefinito, EgId.ErrorGrossVolumeTotalizerLine2_FaultThresholdLow, false) },
            { 1101, new EgId.EInfoFIO("Counter: Error gross volume totalizer – line 2", "Alarm threshold low-low", EventStartEnd.NonDefinito, EgId.ErrorGrossVolumeTotalizerLine2_AlarmThresholdLowLow, false) },
            { 1102, new EgId.EInfoFIO("Counter: Error gross volume totalizer – line 2", "Alarm threshold low", EventStartEnd.NonDefinito, EgId.ErrorGrossVolumeTotalizerLine2_AlarmThresholdLow, false) },
            { 1103, new EgId.EInfoFIO("Counter: Error gross volume totalizer – line 2", "Alarm threshold high", EventStartEnd.NonDefinito, EgId.ErrorGrossVolumeTotalizerLine2_AlarmThresholdHigh, false) },
            { 1104, new EgId.EInfoFIO("Counter: Error gross volume totalizer – line 2", "Alarm threshold high-high", EventStartEnd.NonDefinito, EgId.ErrorGrossVolumeTotalizerLine2_AlarmThresholdHighHigh, false) },
            { 1105, new EgId.EInfoFIO("Counter: Error gross volume totalizer – line 2", "Fault threshold high", EventStartEnd.NonDefinito, EgId.ErrorGrossVolumeTotalizerLine2_FaultThresholdHigh, false) },

            { 1110, new EgId.EInfoFIO("Counter: Station gross volume totalizer", "Fault threshold low", EventStartEnd.NonDefinito, EgId.StationGrossVolumeTotalizer_FaultThresholdLow, false) },
            { 1111, new EgId.EInfoFIO("Counter: Station gross volume totalizer", "Alarm threshold low-low", EventStartEnd.NonDefinito, EgId.StationGrossVolumeTotalizer_AlarmThresholdLowLow, false) },
            { 1112, new EgId.EInfoFIO("Counter: Station gross volume totalizer", "Alarm threshold low", EventStartEnd.NonDefinito, EgId.StationGrossVolumeTotalizer_AlarmThresholdLow, false) },
            { 1113, new EgId.EInfoFIO("Counter: Station gross volume totalizer", "Alarm threshold high", EventStartEnd.NonDefinito, EgId.StationGrossVolumeTotalizer_AlarmThresholdHigh, false) },
            { 1114, new EgId.EInfoFIO("Counter: Station gross volume totalizer", "Alarm threshold high-high", EventStartEnd.NonDefinito, EgId.StationGrossVolumeTotalizer_AlarmThresholdHighHigh, false) },
            { 1115, new EgId.EInfoFIO("Counter: Station gross volume totalizer", "Fault threshold high", EventStartEnd.NonDefinito, EgId.StationGrossVolumeTotalizer_FaultThresholdHigh, false) },

            { 1120, new EgId.EInfoFIO("Counter: Station net volume totalizer", "Fault threshold low", EventStartEnd.NonDefinito, EgId.StationNetVolumeTotalizer_FaultThresholdLow, false) },
            { 1121, new EgId.EInfoFIO("Counter: Station net volume totalizer", "Alarm threshold low-low", EventStartEnd.NonDefinito, EgId.StationNetVolumeTotalizer_AlarmThresholdLowLow, false) },
            { 1122, new EgId.EInfoFIO("Counter: Station net volume totalizer", "Alarm threshold low", EventStartEnd.NonDefinito, EgId.StationNetVolumeTotalizer_AlarmThresholdLow, false) },
            { 1123, new EgId.EInfoFIO("Counter: Station net volume totalizer", "Alarm threshold high", EventStartEnd.NonDefinito, EgId.StationNetVolumeTotalizer_AlarmThresholdHigh, false) },
            { 1124, new EgId.EInfoFIO("Counter: Station net volume totalizer", "Alarm threshold high-high", EventStartEnd.NonDefinito, EgId.StationNetVolumeTotalizer_AlarmThresholdHighHigh, false) },
            { 1125, new EgId.EInfoFIO("Counter: Station net volume totalizer", "Fault threshold high", EventStartEnd.NonDefinito, EgId.StationNetVolumeTotalizer_FaultThresholdHigh, false) },

            { 1130, new EgId.EInfoFIO("Counter: Station error gross volume totalizer", "Fault threshold low", EventStartEnd.NonDefinito, EgId.StationErrorGrossVolumeTotalizer_FaultThresholdLow, false) },
            { 1131, new EgId.EInfoFIO("Counter: Station error gross volume totalizer", "Alarm threshold low-low", EventStartEnd.NonDefinito, EgId.StationErrorGrossVolumeTotalizer_AlarmThresholdLowLow, false) },
            { 1132, new EgId.EInfoFIO("Counter: Station error gross volume totalizer", "Alarm threshold low", EventStartEnd.NonDefinito, EgId.StationErrorGrossVolumeTotalizer_AlarmThresholdLow, false) },
            { 1133, new EgId.EInfoFIO("Counter: Station error gross volume totalizer", "Alarm threshold high", EventStartEnd.NonDefinito, EgId.StationErrorGrossVolumeTotalizer_AlarmThresholdHigh, false) },
            { 1134, new EgId.EInfoFIO("Counter: Station error gross volume totalizer", "Alarm threshold high-high", EventStartEnd.NonDefinito, EgId.StationErrorGrossVolumeTotalizer_AlarmThresholdHighHigh, false) },
            { 1135, new EgId.EInfoFIO("Counter: Station error gross volume totalizer", "Fault threshold high", EventStartEnd.NonDefinito, EgId.StationErrorGrossVolumeTotalizer_FaultThresholdHigh, false) },

            { 2000, new EgId.EInfoFIO("Digital: input #1", "Digital input changed status", EventStartEnd.NonDefinito, EgId.AllarmeIngressoDigitale1, false) },
            { 2001, new EgId.EInfoFIO("Digital: input #2", "Digital input changed status", EventStartEnd.NonDefinito, EgId.AllarmeIngressoDigitale2, false) },
            { 2002, new EgId.EInfoFIO("Digital: input #3", "Digital input changed status", EventStartEnd.NonDefinito, EgId.AllarmeIngressoDigitale3, false) },
            { 2003, new EgId.EInfoFIO("Digital: input #4", "Digital input changed status", EventStartEnd.NonDefinito, EgId.AllarmeIngressoDigitale4, false) },
            { 2004, new EgId.EInfoFIO("Digital: input #5", "Digital input changed status", EventStartEnd.NonDefinito, EgId.AllarmeIngressoDigitale5, false) },
            { 2005, new EgId.EInfoFIO("Digital: input #6", "Digital input changed status", EventStartEnd.NonDefinito, EgId.AllarmeIngressoDigitale6, false) },

            { 3000, new EgId.EInfoFIO("Configuration change", "0003", EventStartEnd.NonDefinito, EgId.ConfigurationChange, false) },
            { 4000, new EgId.EInfoFIO("Start calibration", "0004", EventStartEnd.NonDefinito, EgId.StartCalibration, false) },
            { 5000, new EgId.EInfoFIO("End calibration", "0005", EventStartEnd.NonDefinito, EgId.EndCalibration, false) },
            { 6000, new EgId.EInfoFIO("Programmed maintenance date", "0006", EventStartEnd.NonDefinito, EgId.FinestraManutenzione, false) },
            { 7000, new EgId.EInfoFIO("RTC error", "0007", EventStartEnd.NonDefinito, EgId.RTCError, false) },

            { 8000, new EgId.EInfoFIO("Communication event", "Switch on failure", EventStartEnd.NonDefinito, EgId.SwitchOnFailure, false) },
            { 8010, new EgId.EInfoFIO("Communication event", "SIM missing or not working", EventStartEnd.NonDefinito, EgId.SIMMissingOrNotWorking, false) },
            { 8020, new EgId.EInfoFIO("Communication event", "SIM CCID not approved", EventStartEnd.NonDefinito, EgId.SIMCCIDNotApproved, false) },
            { 8030, new EgId.EInfoFIO("Communication event", "PIN missing", EventStartEnd.NonDefinito, EgId.PINMissing, false) },
            { 8040, new EgId.EInfoFIO("Communication event", "PIN wrong", EventStartEnd.NonDefinito, EgId.PINWrong, false) },
            { 8050, new EgId.EInfoFIO("Communication event", "PUK required", EventStartEnd.NonDefinito, EgId.PUKRequired, false) },
            { 8060, new EgId.EInfoFIO("Communication event", "Registration failed", EventStartEnd.NonDefinito, EgId.RegistrationFailed, false) },
            { 8070, new EgId.EInfoFIO("Communication event", "GSM network signal low", EventStartEnd.NonDefinito, EgId.GSMNetworkSignalLow, false) },
            { 8080, new EgId.EInfoFIO("Communication event", "Outgoing calls terminated without EOC", EventStartEnd.NonDefinito, EgId.OutgoingCallsTerminatedWithoutEOC, false) },
            { 8090, new EgId.EInfoFIO("Communication event", "SMS dispatch error", EventStartEnd.NonDefinito, EgId.FallimentoInvioSMS, false) },
            { 8100, new EgId.EInfoFIO("Communication event", "Connection limited", EventStartEnd.NonDefinito, EgId.ConnectionLimited, false) },
            { 9000, new EgId.EInfoFIO("External power", "0009", EventStartEnd.NonDefinito, EgId.ExternalPower, false) },
            { 10000, new EgId.EInfoFIO("Battery recharge failure", "000A", EventStartEnd.NonDefinito, EgId.BatteryRechargeFailure, false) },
            { 11000, new EgId.EInfoFIO("HW Reset", "000B", EventStartEnd.NonDefinito, EgId.ResetApparato, false) },

            { 12010, new EgId.EInfoFIO("Analogue error: Upstream pressure line 1", "Upstream pressure line 1", EventStartEnd.NonDefinito, EgId.AnalogueErrorUpstreamPressureLine1, false) },
            { 12020, new EgId.EInfoFIO("Analogue error: Upstream pressure line 2", "Upstream pressure line 2", EventStartEnd.NonDefinito, EgId.AnalogueErrorUpstreamPressureLine2, false) },
            { 12030, new EgId.EInfoFIO("Analogue error: Downstream pressure", "Downstream pressure", EventStartEnd.NonDefinito, EgId.AnalogueErrorDownstreamPressure, false) },
            { 12040, new EgId.EInfoFIO("Analogue error: Gas temperature", "Gas temperature", EventStartEnd.NonDefinito, EgId.AnalogueErrorGasTemperature, false) },
            { 12050, new EgId.EInfoFIO("Analogue error: Gross volume totalizer – line 1", "Gross volume totalizer – line 1", EventStartEnd.NonDefinito, EgId.AnalogueErrorGrossVolumeTotalizerLine1, false) },
            { 12060, new EgId.EInfoFIO("Analogue error: Net volume totalizer – line 1", "Net volume totalizer – line 1", EventStartEnd.NonDefinito, EgId.AnalogueErrorNetVolumeTotalizerLine1, false) },
            { 12070, new EgId.EInfoFIO("Analogue error: Error gross volume totalizer – line 1", "Error gross volume totalizer – line 1", EventStartEnd.NonDefinito, EgId.AnalogueErrorErrorGrossVolumeTotalizerLine1, false) },
            { 12080, new EgId.EInfoFIO("Analogue error: Gross volume totalizer – line 2", "Gross volume totalizer – line 2", EventStartEnd.NonDefinito, EgId.AnalogueErrorGrossVolumeTotalizerLine2, false) },
            { 12090, new EgId.EInfoFIO("Analogue error: Net volume totalizer – line 2", "Net volume totalizer – line 2", EventStartEnd.NonDefinito, EgId.AnalogueErrorNetVolumeTotalizerLine2, false) },
            { 12100, new EgId.EInfoFIO("Analogue error: Error gross volume totalizer – line 2", "Error gross volume totalizer – line 2", EventStartEnd.NonDefinito, EgId.AnalogueErrorErrorGrossVolumeTotalizerLine2, false) },
            { 12110, new EgId.EInfoFIO("Analogue error: Station gross volume totalizer", "Station gross volume totalizer", EventStartEnd.NonDefinito, EgId.AnalogueErrorStationGrossVolumeTotalizer, false) },
            { 12120, new EgId.EInfoFIO("Analogue error: Station net volume totalizer", "Station net volume totalizer", EventStartEnd.NonDefinito, EgId.AnalogueErrorStationNetVolumeTotalizer, false) },
            { 12130, new EgId.EInfoFIO("Analogue error: Station error gross volume totalizer", "Station error gross volume totalizer", EventStartEnd.NonDefinito, EgId.AnalogueErrorStationErrorGrossVolumeTotalizer, false) },
            { 12140, new EgId.EInfoFIO("Analogue error: Gross flow line 1", "Gross flow line 1", EventStartEnd.NonDefinito, EgId.AnalogueErrorGrossFlowLine1, false) },
            { 12150, new EgId.EInfoFIO("Analogue error: Gross flow line 2", "Gross flow line 2", EventStartEnd.NonDefinito, EgId.AnalogueErrorGrossFlowLine2, false) },
            { 12160, new EgId.EInfoFIO("Analogue error: Station Gross flow", "Station Gross flow", EventStartEnd.NonDefinito, EgId.AnalogueErrorStationGrossFlow, false) },
            { 12170, new EgId.EInfoFIO("Analogue error: Net flow line 1", "Net flow line 1", EventStartEnd.NonDefinito, EgId.AnalogueErrorNetFlowLine1, false) },
            { 12180, new EgId.EInfoFIO("Analogue error: Net flow line 2", "Net flow line 2", EventStartEnd.NonDefinito, EgId.AnalogueErrorNetFlowLine2, false) },
            { 12190, new EgId.EInfoFIO("Analogue error: Station Net flow", "Station Net flow", EventStartEnd.NonDefinito, EgId.AnalogueErrorStationNetFlow, false) },
            { 12200, new EgId.EInfoFIO("Analogue error: Period Gross Volume – line 1", "Period Gross Volume – line 1", EventStartEnd.NonDefinito, EgId.AnalogueErrorPeriodGrossVolumeLine1, false) },
            { 12210, new EgId.EInfoFIO("Analogue error: Period Gross Volume – line 2", "Period Gross Volume – line 2", EventStartEnd.NonDefinito, EgId.AnalogueErrorPeriodGrossVolumeLine2, false) },
            { 12220, new EgId.EInfoFIO("Analogue error: Station Period Gross Volume", "Station Period Gross Volume", EventStartEnd.NonDefinito, EgId.AnalogueErrorStationPeriodGrossVolume, false) },
            { 12230, new EgId.EInfoFIO("Analogue error: Period Net Volume – line 1", "Period Net Volume – line 1", EventStartEnd.NonDefinito, EgId.AnalogueErrorPeriodNetVolumeLine1, false) },
            { 12240, new EgId.EInfoFIO("Analogue error: Period Net Volume – line 2", "Period Net Volume – line 2", EventStartEnd.NonDefinito, EgId.AnalogueErrorPeriodNetVolumeLine2, false) },
            { 12250, new EgId.EInfoFIO("Analogue error: Station Period Net Volume", "Station Period Net Volume", EventStartEnd.NonDefinito, EgId.AnalogueErrorStationPeriodNetVolume, false) },
            { 12260, new EgId.EInfoFIO("Analogue error: Period Error Gross Volume – line 1", "Period Error Gross Volume – line 1", EventStartEnd.NonDefinito, EgId.AnalogueErrorPeriodErrorGrossVolumeLine1, false) },
            { 12270, new EgId.EInfoFIO("Analogue error: Period Error Gross Volume – line 2", "Period Error Gross Volume – line 2", EventStartEnd.NonDefinito, EgId.AnalogueErrorPeriodErrorGrossVolumeLine2, false) },
            { 12280, new EgId.EInfoFIO("Analogue error: Station Period Error Gross Volume", "Station Period Error Gross Volume", EventStartEnd.NonDefinito, EgId.AnalogueErrorStationPeriodErrorGrossVolume, false) },
            { 12290, new EgId.EInfoFIO("Analogue error: Gas velocity – line 1", "Gas velocity – line 1", EventStartEnd.NonDefinito, EgId.AnalogueErrorGasVelocityLine1, false) },
            { 12300, new EgId.EInfoFIO("Analogue error: Gas velocity – line 2", "Gas velocity – line 2", EventStartEnd.NonDefinito, EgId.AnalogueErrorGasVelocityLine2, false) },
            { 12310, new EgId.EInfoFIO("Analogue error: Diagnostics (station + line1 + line 2)", "Diagnostics (station + line1 + line 2)", EventStartEnd.NonDefinito, EgId.AnalogueErrorDiagnosticsStationLine1Line2, false) },
            { 12320, new EgId.EInfoFIO("Analogue error: Tank pressure", "Tank pressure", EventStartEnd.NonDefinito, EgId.AnalogueErrorTankPressure, false) },
            { 12330, new EgId.EInfoFIO("Analogue error: Displacement line 1", "Displacement line 1", EventStartEnd.NonDefinito, EgId.AnalogueErrorDisplacementLine1, false) },
            { 12340, new EgId.EInfoFIO("Analogue error: Displacement line 2", "Displacement line 2", EventStartEnd.NonDefinito, EgId.AnalogueErrorDisplacementLine2, false) },
            { 12350, new EgId.EInfoFIO("Analogue error: Atmospheric pressure", "Atmospheric pressure", EventStartEnd.NonDefinito, EgId.AnalogueErrorAtmosphericPressure, false) },
            { 12360, new EgId.EInfoFIO("Analogue error: Environment temperature", "Environment temperature", EventStartEnd.NonDefinito, EgId.AnalogueErrorEnvironmentTemperature, false) },

            { 13000, new EgId.EInfoFIO("Low Battery", "000D", EventStartEnd.NonDefinito, EgId.BatteriaSottoLivelloCritico, false) },
            { 14000, new EgId.EInfoFIO("General Alarm", "000E", EventStartEnd.NonDefinito, EgId.ErroreGenerico, false) },
            { 15000, new EgId.EInfoFIO("Ecu Anomaly", "000F", EventStartEnd.NonDefinito, EgId.EcuAnomaly, false) },
            { 16000, new EgId.EInfoFIO("ECU On maintenance", "0010", EventStartEnd.NonDefinito, EgId.ECUOnMaintenance, false) },
            { 17000, new EgId.EInfoFIO("Emergency status", "0011", EventStartEnd.NonDefinito, EgId.EmergencyStatus, false) },
            { 18000, new EgId.EInfoFIO("EUM", "0012", EventStartEnd.NonDefinito, EgId.EUM, false) },
            { 19000, new EgId.EInfoFIO("EUM feedback fail", "0013", EventStartEnd.NonDefinito, EgId.EUMFeedbackFail, false) },
            { 20000, new EgId.EInfoFIO("Back pressure", "0014", EventStartEnd.NonDefinito, EgId.BackPressure, false) },
            { 21000, new EgId.EInfoFIO("TPM fail", "0015", EventStartEnd.NonDefinito, EgId.TPMFail, false) },
            { 22000, new EgId.EInfoFIO("TPM Ptank regulation", "0016", EventStartEnd.NonDefinito, EgId.TPMPtankRegulation, false) },
            { 23000, new EgId.EInfoFIO("Emergency empty tank", "0017", EventStartEnd.NonDefinito, EgId.EmergencyEmptyTank, false) },
            { 24000, new EgId.EInfoFIO("Cyphering disable", "0018", EventStartEnd.NonDefinito, EgId.CypheringDisable, false) },
            { 25000, new EgId.EInfoFIO("Cyphering enable", "0019", EventStartEnd.NonDefinito, EgId.CypheringEnable, false) }
        };

        //Descrizioni degli eventi. Sono molto semplici e potevano essere inserite direttamente nel codice della EstraiDati
        //ma ho preferito lasciarle separate per analogia con CTR e per avere sottomano i testi separati dal codice (utile per eventuali traduzioni)

        static readonly string[] DescrizioneFIO2 = new string[] {
                        "Analogue: ",
                        "Counter: ",
                        "Digital input: #",
                        "Configuration change",
                        "Start calibration",
                        "End calibration",
                        "Programmed maintenance date",
                        "RTC error",
                        "Communication event",
                        "External power",
                        "Battery recharge failure",
                        "HW Reset",
                        "Analogue error",
                        "Low Battery",
                        "General Alarm",
                        "Ecu Anomaly",
                        "ECU On maintenance",
                        "Emergency status",
                        "EUM",
                        "EUM feedback fail",
                        "Back pressure",
                        "TPM fail",
                        "TPM Ptank regulation",
                        "Emergency empty tank"  };
        static readonly string[] DescrizioneVarTabFIO2 = new string[] {
                        "---",
                        "Upstream pressure line 1",
                        "Upstream pressure line 2",
                        "Downstream pressure",
                        "Gas temperature",
                        "Gross volume totalizer – line 1",
                        "Net volume totalizer – line 1",
                        "Error gross volume totalizer – line 1",
                        "Gross volume totalizer – line 2",
                        "Net volume totalizer – line 2",
                        "Error gross volume totalizer – line 2",
                        "Station gross volume totalizer",
                        "Station net volume totalizer",
                        "Station error gross volume totalizer",
                        "Gross flow line 1",
                        "Gross flow line 2",
                        "Station Gross flow",
                        "Net flow line 1",
                        "Net flow line 2",
                        "Station Net flow",
                        "Period Gross Volume – line 1",
                        "Period Gross Volume – line 2",
                        "Station Period Gross Volume",
                        "Period Net Volume – line 1",
                        "Period Net Volume – line 2",
                        "Station Period Net Volume",
                        "Period Error Gross Volume - line 1",
                        "Period Error Gross Volume - line 2",
                        "Station Period Error Gross Volume",
                        "Gas velocity – line 1",
                        "Gas velocity – line 2",
                        "Diagnostics (station + line1 + line 2)",
                        "Tank pressure",
                        "Displacement line 1",
                        "Displacement line 2",
                        "Atmospheric pressure",
                        "Environment temperature"   };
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
        static readonly string[] DescrizioneCommEventsTabFIO2 = new string[] {
                        "Switch on failure",
                        "SIM missing or not working",
                        "SIM CCID not approved",
                        "PIN missing",
                        "PIN wrong",
                        "PUK required",
                        "Registration failed",
                        "GSM network signal low",
                        "Outgoing calls terminated without EOC",
                        "SMS dispatch error",
                        "Connection limited"};

        #endregion


        ////Gestione LOGs: aggregazione in record e cambio di formato
        //private List<RecordLOG> ExtractRecordLOG()
        //{
        //    List<RecordLOG> lista = new List<RecordLOG>();
        //    foreach (var item1 in MeasuresContainer.Distinct().GroupBy(t => t.IdLinea))
        //    {
        //        int canale = item1.Key;
        //        foreach (var item2 in item1.GroupBy(t => t.Timestamp_R))
        //        {
        //            RecordLOG nuovoRecord = new RecordLOG();
        //            nuovoRecord.Channel = canale;
        //            nuovoRecord.Timestamp = item2.Key;
        //            foreach (MeasureDescriptor item3 in item2)
        //            {
        //                nuovoRecord.Measure.Add(new RecordMeasure() { PhysicalQuantity = item3.PhysicalQuantity, Valore = item3.Valore });
        //            }
        //            lista.Add(nuovoRecord);
        //        }
        //    }
        //    MeasuresContainer.Clear();
        //    return lista;
        //}

        protected override string Estrazione_LIM_Status(IStrategyResult sr, byte[] Report, byte byCanale, int offset)
        {
            ushort usTmp;
            string retVal = "FAIL";
            if (EstraiValore(Report, offset, out usTmp) == 0)
                return retVal;
            //Real Time
            if (sr.InternalInfo.rtData != null)
            {
                ((FIO2_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).Fio2.CurrentLimitationStatus = (FIO2_RealTimeReading.LimitationStatus)usTmp;
                try
                {
                    retVal = "OK " + ((FIO2_RealTimeReading)(sr.InternalInfo.rtData.rtdResults.rtReading)).Fio2.CurrentLimitationStatus.ToString();
                }
                catch (Exception)
                {
                    retVal = "FAIL on decoding the value " + usTmp.ToString();
                }
            }
            return retVal;
        }
    }
}
