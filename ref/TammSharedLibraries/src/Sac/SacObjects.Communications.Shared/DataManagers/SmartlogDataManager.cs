using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SharedDataStore;
//using SACObjects.Communications.GDF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;

namespace SACObjects.Communications.DataManagers
{
    public class SmartlogDataManager : FIO_ECUDataManager
    {
        //Brutto ma necessario. Il date time in formato UTC per calcolare lo scostamento del clock della macchina 
        public DateTime IdentifictionDateTime;

        public SmartlogDataManager(TimeSpan ofg, TimeZoneHelper.Zone zoneCode, bool dstAutomaticHandling)
            : base(ofg, zoneCode, null)
        { }

        public override int EstraiMisure(byte[] rxBuffer, int iOffset, int Canale, FioLogParameters.VartabElement[] parameters, DateTime dtDateTimeStamp)
        {
            return base.EstraiMisureA(rxBuffer, iOffset, Canale, parameters, dtDateTimeStamp, true);
        }


        public override bool EstraiDati(object dataPack, IStrategyResult sr)
        {
            FioObjectReport request = (FioObjectReport)dataPack;
            string sLogResult = "OK";
            string tmpStr;
            bool done = false;
            int offset = 0;

            byte byCanale = (byte)(request.spObject.channel - 1);
            FIOObjectId tmp = request.spObject.id;
            switch (tmp)
            {
                case FIOObjectId.GdFParameters1:
                    sLogResult = Estrazione_GdFParameters1(sr, request, 0);
                    break;
                case FIOObjectId.GdFParameters2:
                    sLogResult = Estrazione_GdFParameters2(sr, request, 0);
                    break;
                case FIOObjectId.GdFParameters1And2:
                    sLogResult = Estrazione_GdFParameters1And2(sr, request, 0);
                    break;
                case FIOObjectId.GdFLabels:
                    sLogResult = Estrazione_GdFLabels(sr, request, 0);
                    break;
                case FIOObjectId.GdFLabelsAndRemainingData:
                    sLogResult = Estrazione_GdFLabelsAndRemainingData(sr, request, 0);
                    break;
                case FIOObjectId.GdFStationName:
                    //string stationName;
                    //done = Estrazione_GdFStationName(request, ref offset, out stationName);
                    done = EstraiValore(request, ref offset, out tmpStr, 32);
                    if (done)
                    {
                        smartlogCurrentData.StationName = tmpStr;
                    }
                    break;
                case FIOObjectId.GdFStationId:
                    done = EstraiValore(request, ref offset, out tmpStr, 32);
                    if (done)
                    {
                        smartlogCurrentData.StationId = tmpStr;
                    }
                    break;
                case FIOObjectId.GdFFirmwareFtpServerData:
                    done = EstraiValore(request, ref offset, out tmpStr, 64);
                    if (done)
                    {
                        smartlogCurrentData.FTPAddressLoginAndPassword = tmpStr;
                    }
                    break;
                default:
                    return base.EstraiDati(dataPack, sr);
            }
            LoggerManager.Info("ID {0} - Extracted '{1}': {2}", sr.IDTLT, request.spObject.id, sLogResult);
            return true;
        }

        protected override string Estrazione_VersioneFirmware(IStrategyResult sr, byte[] Report, byte byCanale, int offset)
        {
            try
            {
                switch (Report.Length)
                {
                    case 2:
                        sr.MeterInfo.VF = extractGrdfVF(Report);
                        break;
                    default:
                        return "FAIL: invalid length for firmware version";
                }
                return "OK VF: " + sr.MeterInfo.VF;

            }
            catch (Exception ex)
            {
                return "FAIL extracting firmware version: " + ex.Message;
            }
        }


        //Usata anche nel terminale
        public string extractGrdfVF(byte[] vf)
        {
            string retVal = string.Empty;
            if (vf.Length == 2)
            {
                if (vf[1] < 10)
                {
                    retVal = string.Format("{0}.{1:D2}", vf[0], vf[1]);
                }
                else
                {
                    retVal = string.Format("{0}.{1}", vf[0], vf[1]);
                }
            }
            return retVal;
        }


        private const char ZonePDRSeparator = '-';
        private string extractPdrFromStationID(string stationId)
        {
            string retVal = stationId;
            if (stationId.Contains(ZonePDRSeparator))
            {
                retVal = stationId.Split(ZonePDRSeparator)[1];
            }
            return retVal;
        }

        //Aggiornato alla mappa versione 20I
        protected string Estrazione_GdFParameters1(IStrategyResult sr, FioObjectReport request, int offset)
        {
            UInt32 uiTmp;
            UInt16 usTmp;
            string strTmp;
            DateTime dtResult;
            if (smartlogCurrentData != null)
            {
                if (!EstraiValore(request.Report, ref offset, out uiTmp))
                    return "FAIL on: Hourly Measured Volume";
                smartlogCurrentData.HourlyMeasuredVolume = uiTmp;
                LoggerManager.Debug("Hourly Measured Volume = {0}", smartlogCurrentData.HourlyMeasuredVolume);

                if (!EstraiValore(request, ref offset, out strTmp, 16))
                    return "FAIL on: Station ID";
                smartlogCurrentData.StationId = strTmp;
                LoggerManager.Debug("StationID = {0}", smartlogCurrentData.StationId);
                smartlogCurrentData.PDR = extractPdrFromStationID(smartlogCurrentData.StationId);

                if (!EstraiValore(request, ref offset, out strTmp, 64))
                    return "FAIL on: Station Name";
                smartlogCurrentData.StationName = strTmp;
                LoggerManager.Debug("StationName = {0}", smartlogCurrentData.StationName);

                byte[] encryptedPassword = new byte[16];
                Array.Copy(request.Report, offset, encryptedPassword, 0, encryptedPassword.Length);
                offset = offset + 16;

                byte[] serialNumberBuffer = new byte[12];
                Array.Copy(request.Report, offset, serialNumberBuffer, 0, serialNumberBuffer.Length);
                offset = offset + 12;

                byte[] key = FioInfo.BuildAES256Key(serialNumberBuffer);
                byte[] decryptedPassword = AESCryptoHelper.DecryptAes256Ecb(encryptedPassword, key);
                LoggerManager.Debug("encryptedPassword = \"{0}\"", StringByteHelper.ByteArrayToString(encryptedPassword));

                smartlogCurrentData.LocalPassword = getPasswordString(decryptedPassword);
                LoggerManager.Debug("LocalPassword = \"{0}\"", smartlogCurrentData.LocalPassword);


                byte[] vf = new byte[2];
                vf[0] = request.Report[offset++];
                vf[1] = request.Report[offset++];
                sr.MeterInfo.VF = extractGrdfVF(vf);

                smartlogCurrentData.FWVer = sr.MeterInfo.VF;// Brutto eh!
                LoggerManager.Debug("Versione firmware = {0}", smartlogCurrentData.FWVer);

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Battery left";
                smartlogCurrentData.BatteryLeft = usTmp;
                LoggerManager.Debug("Battery left = {0}", smartlogCurrentData.BatteryLeft);

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Alimentation status";
                smartlogCurrentData.AlimentationStatus = usTmp;
                LoggerManager.Debug("Alimentation status = {0}", smartlogCurrentData.AlimentationStatus);

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Number of records";
                smartlogCurrentData.NumberOfRecords = usTmp;
                LoggerManager.Debug("Number of records = {0}", smartlogCurrentData.NumberOfRecords);

                smartlogCurrentData.UtcTimeStamp = IdentifictionDateTime;
                smartlogCurrentData.StrUtcTimeStamp = IdentifictionDateTime.ToString("yyyyMMddHHmmss");
                LoggerManager.Debug("UtcTimeStamp = {0}", smartlogCurrentData.UtcTimeStamp);

                int newOffset = EstraiValore(request.Report, offset, out dtResult);
                if (newOffset == offset)
                {
                    return "FAIL on: device time";
                }
                offset = newOffset;
                dtResult = new DateTime(dtResult.Year, dtResult.Month, dtResult.Day, dtResult.Hour, dtResult.Minute, dtResult.Second, DateTimeKind.Utc);
                //tsResult = _DataManager.BaseTime.ConvertDeviceToUTC(singleClock) - DateTime.UtcNow;
                TimeSpan difference = dtResult - IdentifictionDateTime; //i due tempi sono in UTC. posso fare la differenza
                smartlogCurrentData.timeDifference = difference;
                smartlogCurrentData.MinutesClockOffset = (UInt64)(difference.TotalMinutes < 0 ? (difference.TotalMinutes * -1) : difference.TotalMinutes);
                //LoggerManager.Debug("IdentifictionDateTime = {0}", IdentifictionDateTime.ToString());
                //LoggerManager.Debug("dtResult = {0}", dtResult.ToString());
                LoggerManager.Debug("Time difference = {0}", smartlogCurrentData.timeDifference.ToString());
                LoggerManager.Debug("Time difference (minutes) = {0}", smartlogCurrentData.MinutesClockOffset.ToString());

                //Salto i seguenti campi:
                //percentuale avanzamento trasmissione              1 reg 2 bytes

                offset = offset + 2;

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Upstream Pressure";
                smartlogCurrentData.Pu = usTmp;
                LoggerManager.Debug("Upstream Pressure = {0}", smartlogCurrentData.Pu);

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Downstream Pressure";
                smartlogCurrentData.Pd = usTmp;
                LoggerManager.Debug("Downstream Pressure = {0}", smartlogCurrentData.Pd);

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Full range upstream pressure";
                smartlogCurrentData.PuFullRange = usTmp;
                LoggerManager.Debug("Full range upstream Pressure = {0}", smartlogCurrentData.PuFullRange);

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Full range downstream pressure";
                smartlogCurrentData.PdFullRange = usTmp;
                LoggerManager.Debug("Full range downstream Pressure = {0}", smartlogCurrentData.PdFullRange);

                //Salto un registro  vuoto:             1 reg 2 bytes
                offset = offset + 2;

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Measured volume totalizer decimal part";
                smartlogCurrentData.IndexDecimalPart = usTmp;
                LoggerManager.Debug("Measured volume totalizer decimal part = {0}", smartlogCurrentData.IndexDecimalPart);

                if (!EstraiValore(request.Report, ref offset, out uiTmp))
                    return "FAIL on: Measured volume totalizer integer part";
                smartlogCurrentData.IndexIntegerPart = uiTmp;
                LoggerManager.Debug("Measured volume totalizer integer part = {0}", smartlogCurrentData.IndexIntegerPart);

                smartlogCurrentData.Index = getIndexFromParts(smartlogCurrentData.IndexIntegerPart, smartlogCurrentData.IndexDecimalPart);

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Digital inputs current status";
                LoggerManager.Debug("Current digital input status: {0}", usTmp);
                Estrazione_GdFCurrentDigitalInputStatus(usTmp);

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Alarms current status";
                LoggerManager.Debug("Current alarm status: {0}", usTmp);
                Estrazione_GdFCurrentAlarmStatus(usTmp);

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Faults current status";
                LoggerManager.Debug("Current fault status: {0}", usTmp);
                Estrazione_GdFCurrentFaultStatus(usTmp);

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Call reason";
                smartlogCurrentData.CallReason = usTmp;
                LoggerManager.Debug("DriverType: {0}", smartlogCurrentData.driverType);

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Firmware download running flag";
                smartlogCurrentData.FwDownloadRunningFlag = usTmp > 0;
                LoggerManager.Debug("FwDownloadFlag: {0}", smartlogCurrentData.FwDownloadRunningFlag);

                //Salto i seguenti campi: 
                //Action de la communication (IHM LCD_v2.doc)                   1 reg 2 bytes
                //(IHM LCD_v2.doc) Etat de la communication                     1 reg 2 bytes

                offset = offset + 4;


                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: GSM signal level hourly mean value";
                smartlogCurrentData.GSMSignalHourlyMean = (short)usTmp;
                LoggerManager.Debug("GSM signal level hourly mean value = {0}", smartlogCurrentData.GSMSignalHourlyMean);  //ATTENZIONE ADESSO è IN SCALA 0-30

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: GSM signal";
                smartlogCurrentData.GSMSignal = (short)usTmp;
                LoggerManager.Debug("GSM signal level = {0}", smartlogCurrentData.GSMSignal);  //ATTENZIONE ADESSO è IN SCALA 0-30

                //Non richiesto
                //if (!EstraiValore(request.Report, ref offset, out usTmp))
                //    return "FAIL on: External RTC modem presence";
                //GdFParameters.ExternalRTCModemPresence = usTmp;

                offset = offset + 2;

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Operator presence status";
                smartlogCurrentData.OperatorPresenceStatus = usTmp;
                LoggerManager.Debug("Operator presence status: {0}", usTmp);

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Number of digits of integer part of Index";
                smartlogCurrentData.NumbOfDigitsOfIntegerPartOfIndex = usTmp;

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Pressure measures history depth";
                smartlogCurrentData.PressureMeasuresHistoryDepth = usTmp;

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: multi variables history depth";
                smartlogCurrentData.MultiValuesHistoryDepth = usTmp;

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Journal events history depth";
                smartlogCurrentData.JournalEventHistoryDepth = usTmp;
            }
            return "DONE";
        }

        private string getPasswordString(byte[] decryptedPassword)
        {
            int firstZeroIndex = new List<byte>(decryptedPassword).IndexOf(0);
            if (firstZeroIndex == -1)
            {
                //non c'è nessuno zero nell'array di bytes, devo usare tutto l'array per estrarre la stringa
                return StringByteHelper.FixStringLength(Encoding.ASCII.GetString(decryptedPassword), 16);
            }

            //Questo sarebbe inutile perchè è compreso nella regola successiva.
            //Lo lascio così evito di fare il substring
            if (firstZeroIndex == 0)
            {
                //lo zero è il primo byte dell'array: la stringa è vuota.
                return string.Empty;
            }

            return Encoding.ASCII.GetString(decryptedPassword).Substring(0, firstZeroIndex);
        }

        //Aggiornato alla mappa versione 20I
        protected string Estrazione_GdFParameters2(IStrategyResult sr, FioObjectReport request, int offset)
        {
            int i;
            UInt16 usTmp;
            string strTmp;
            if (smartlogCurrentData != null)
            {
                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Alarms inhibition";
                for (i = 0; i < 8; i++)
                {
                    smartlogCurrentData.DigitalInputs[i].Alarm.Inhibit = ((usTmp & (ushort)1 << i) > 0);
                }
                smartlogCurrentData.PuPressureInput.High.Inhibit = ((usTmp & (ushort)1 << 8) > 0);
                smartlogCurrentData.PuPressureInput.Low.Inhibit = ((usTmp & (ushort)1 << 9) > 0);
                smartlogCurrentData.PdPressureInput.High.Inhibit = ((usTmp & (ushort)1 << 10) > 0);
                smartlogCurrentData.PdPressureInput.Low.Inhibit = ((usTmp & (ushort)1 << 11) > 0);
                //smartlogCurrentData.OperatorPresenceAlarmInfo.Inhibit = ((usTmp & (ushort)1 << 12) > 0);
                smartlogCurrentData.OperatorPresenceAlarmInhibition = ((usTmp & (ushort)1 << 12) > 0);

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Pu low threshold";
                smartlogCurrentData.PuPressureInput.Low.Threshold = usTmp;

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Pu high threshold";
                smartlogCurrentData.PuPressureInput.High.Threshold = usTmp;

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Pu low threshold alarm delay";
                smartlogCurrentData.PuPressureInput.Low.Delay = usTmp;

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Pu high threshold alarm delay";
                smartlogCurrentData.PuPressureInput.High.Delay = usTmp;

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Pd low threshold";
                smartlogCurrentData.PdPressureInput.Low.Threshold = usTmp;

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Pd high threshold";
                smartlogCurrentData.PdPressureInput.High.Threshold = usTmp;

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Pd low threshold alarm delay";
                smartlogCurrentData.PdPressureInput.Low.Delay = usTmp;

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Pd high threshold alarm delay";
                smartlogCurrentData.PdPressureInput.High.Delay = usTmp;


                for (i = 0; i < 8; i++)
                {
                    if (!EstraiValore(request.Report, ref offset, out usTmp))
                        return "FAIL on: TOR " + (i + 1).ToString() + " alarm delay";
                    smartlogCurrentData.DigitalInputs[i].Alarm.Delay = usTmp;
                }

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Pressure acquisition period";
                smartlogCurrentData.PressionMeasuresAcquisitionTime = usTmp;

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on; Pressure registration period";
                smartlogCurrentData.PressionMeasuresRecordingTime = usTmp;

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Statistical pressure registration period";
                smartlogCurrentData.PressionStatisticsRecordingTime = usTmp;

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Pressure logs to be read in case of alarm (before alarm)";
                smartlogCurrentData.PressionHistoryBeforeAlarm = usTmp;

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Pressure logs to be read in case of alarm (after alarm)";
                smartlogCurrentData.PressionHistoryAfterAlarm = usTmp;

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Digital inputs acquisition period";
                smartlogCurrentData.ToRAcquisitionTime = usTmp;

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Communucation mode (2G/3G)";
                smartlogCurrentData.CommunicationMode2G3G = usTmp;

                DateTime alarmTimeStamp;
                for (i = 0; i < smartlogCurrentData.AlarmsCurrentStatus.Length; i++)
                {
                    alarmTimeStamp = new DateTime();
                    if (!EstraiGdfDeviceLogDateTime(request.Report, ref offset, out alarmTimeStamp))
                    {
                        return String.Format("FAIL on: {0}-th alarm timestamp", i);
                    }
                    smartlogCurrentData.AlarmsCurrentStatus[i].lastChangeTimestamp = alarmTimeStamp;
                }

                //A questo punto prima di leggere l'indirizzo IP ci sono 8 bytes non usati che servirebbero 
                //per riempire i timestamp deglieventuali allarmi relativi ai bytes 14 e 15
                offset = offset + 8;


                if (!EstraiValore(request, ref offset, out strTmp, 32))
                    return "FAIL on: Nominal alarm driver address";
                smartlogCurrentData.NominalAlarmDriverAddress = strTmp;

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Nominal alarm driver port";
                smartlogCurrentData.NominalAlarmDriverPort = usTmp;

                if (!EstraiValore(request, ref offset, out strTmp, 32))
                    return "FAIL on: Backup alarm driver address";
                smartlogCurrentData.BackupAlarmDriverAddress = strTmp;

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Backup alarm driver port";
                smartlogCurrentData.BackupAlarmDriverPort = usTmp;

                if (!EstraiValore(request, ref offset, out strTmp, 32))
                    return "FAIL on: Nominal communication driver address";
                smartlogCurrentData.NominalCommunicationDriverAddress = strTmp;

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Nominal communication driver port";
                smartlogCurrentData.NominalCommunicationDriverPort = usTmp;

                if (!EstraiValore(request, ref offset, out strTmp, 32))
                    return "FAIL on: Backup communication driver address";
                smartlogCurrentData.BackupCommunicationDriverAddress = strTmp;

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Backup communication driver port";
                smartlogCurrentData.BackupCommunicationDriverPort = usTmp;

                if (!EstraiValore(request, ref offset, out strTmp, 32))
                    return "FAIL on: SMS destination number";
                smartlogCurrentData.SMSDestinationNumber = strTmp;

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Digital input fault status";
                Estrazione_GdFDigitalInputFaultStatus(usTmp);

                //Salto il seguente campo: 
                //Generic faults abilitation mask (see table FAULTS_TAB)    1 reg 2 bytes
                offset = offset + 2;

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Pu hysteresis";
                smartlogCurrentData.PuPressureInput.Hysteresis = usTmp;

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Pd hysteresis";
                smartlogCurrentData.PdPressureInput.Hysteresis = usTmp;

                //Salto i seguenti campi:
                //Pulse weight                                          1 reg 2 bytes
                //primary alarm destination maximum retries             1 reg 2 bytes
                //primary alarm destination retry delay (seconds)       1 reg 2 bytes
                //secondary alarm destination maximum retries           1 reg 2 bytes
                //secondary alarm destination retry delay (seconds)     1 reg 2 bytes
                //primary communication maximum retries                 1 reg 2 bytes
                //primary communication retry delay (seconds)           1 reg 2 bytes
                //secondary communication maximum retries               1 reg 2 bytes
                //secondary communication retry delay (seconds)         1 reg 2 bytes

                offset = offset + 18;

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Operator presence delay";
                smartlogCurrentData.OperatorPresenceDelay = usTmp;
            }
            return "DONE";
        }

        //Aggiornato alla mappa versione 20I
        protected string Estrazione_GdFParameters1And2(IStrategyResult sr, FioObjectReport request, int offset)
        {
            string retVal = string.Empty;
            retVal = Estrazione_GdFParameters1(sr, request, offset);
            if (retVal == "DONE")
            {
                retVal = Estrazione_GdFParameters2(sr, request, offset + 180);// valore 180 aggiornato alla mappa versione 20I
            }
            return retVal;
        }


        protected string Estrazione_GdFLabels(IStrategyResult sr, FioObjectReport request, int offset)
        {
            int i;
            string strTmp;
            if (smartlogCurrentData != null)
            {
                if (!EstraiValore(request, ref offset, out strTmp, 32))
                    return "FAIL on: Pu label";
                smartlogCurrentData.PuPressureInput.PressureInputLabel = strTmp;
                //LoggerManager.Debug("Pu label: {0}", smartlogCurrentData.PuPressureInput.PressureInputLabel);

                if (!EstraiValore(request, ref offset, out strTmp, 32))
                    return "FAIL on: Pd label";
                smartlogCurrentData.PdPressureInput.PressureInputLabel = strTmp;
                //LoggerManager.Debug("Pd label: {0}", smartlogCurrentData.PdPressureInput.PressureInputLabel);

                if (!EstraiValore(request, ref offset, out strTmp, 32))
                    return "FAIL on: Pu high threshold alarm label";
                smartlogCurrentData.PuPressureInput.High.PressureInputAlarmLabel = strTmp;
                //LoggerManager.Debug("Pu high threshold alarm label: {0}", smartlogCurrentData.PuPressureInput.High.PressureInputAlarmLabel);

                if (!EstraiValore(request, ref offset, out strTmp, 32))
                    return "FAIL on: Pd high threshold alarm label";
                smartlogCurrentData.PdPressureInput.High.PressureInputAlarmLabel = strTmp;
                //LoggerManager.Debug("Pd high threshold alarm label: {0}", smartlogCurrentData.PdPressureInput.High.PressureInputAlarmLabel);

                if (!EstraiValore(request, ref offset, out strTmp, 32))
                    return "FAIL on: Pu low threshold alarm label";
                smartlogCurrentData.PuPressureInput.Low.PressureInputAlarmLabel = strTmp;
                //LoggerManager.Debug("Pu low threshold alarm label: {0}", smartlogCurrentData.PuPressureInput.Low.PressureInputAlarmLabel);

                if (!EstraiValore(request, ref offset, out strTmp, 32))
                    return "FAIL on: Pd low threshold alarm label";
                smartlogCurrentData.PdPressureInput.Low.PressureInputAlarmLabel = strTmp;
                //LoggerManager.Debug("Pd low threshold alarm label: {0}", smartlogCurrentData.PdPressureInput.Low.PressureInputAlarmLabel);


                for (i = 0; i < 8; i++)
                {
                    if (!EstraiValore(request, ref offset, out strTmp, 32))
                        return "FAIL on: Digital input " + (i + 1).ToString() + " fault status label";
                    smartlogCurrentData.DigitalInputs[i].FaultStatusLabel = strTmp;
                    //LoggerManager.Debug("Digital input {0} Falult status label: {1}", i, smartlogCurrentData.DigitalInputs[i].FaultStatusLabel);
                }

                for (i = 0; i < 8; i++)
                {
                    if (!EstraiValore(request, ref offset, out strTmp, 32))
                        return "FAIL on: Digital input " + (i + 1).ToString() + " normal status label";
                    smartlogCurrentData.DigitalInputs[i].NormalStatusLabel = strTmp;
                    //LoggerManager.Debug("Digital input {0} Normal status label: {1}", i, smartlogCurrentData.DigitalInputs[i].NormalStatusLabel);

                }
            }
            return "DONE";
        }

        protected string Estrazione_GdFLabelsAndRemainingData(IStrategyResult sr, FioObjectReport request, int offset)
        {
            string retVal = string.Empty;
            string strTmp = string.Empty;
            ushort usTmp;
            retVal = Estrazione_GdFLabels(sr, request, offset);
            if (retVal == "DONE")
            {
                offset = offset + 704; // valore 704 aggiornato alla mappa versione 20I
                if (!EstraiValore(request, ref offset, out strTmp, 64))
                    return "FAIL on: FTP address login e password";
                smartlogCurrentData.FTPAddressLoginAndPassword = strTmp;
                LoggerManager.Debug("FTP address login e password: {0}", smartlogCurrentData.FTPAddressLoginAndPassword);

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Pressure upstream mean value current period";
                smartlogCurrentData.PuMeanCurrent = usTmp;
                LoggerManager.Debug("Pressure upstream mean value current period: {0}", smartlogCurrentData.PuMeanCurrent);

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Pressure upstream min value current period";
                smartlogCurrentData.PuMinCurrent = usTmp;
                LoggerManager.Debug("Pressure upstream min value current period: {0}", smartlogCurrentData.PuMinCurrent);

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Pressure upstream max value current period";
                smartlogCurrentData.PuMaxCurrent = usTmp;
                LoggerManager.Debug("Pressure upstream max value current period: {0}", smartlogCurrentData.PuMaxCurrent);

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Pressure downstream mean value current period";
                smartlogCurrentData.PdMeanCurrent = usTmp;
                LoggerManager.Debug("Pressure downstream mean value current period: {0}", smartlogCurrentData.PdMeanCurrent);

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Pressure downstream min value current period";
                smartlogCurrentData.PdMinCurrent = usTmp;
                LoggerManager.Debug("Pressure downstream min value current period: {0}", smartlogCurrentData.PdMinCurrent);

                if (!EstraiValore(request.Report, ref offset, out usTmp))
                    return "FAIL on: Pressure downstream max value current period";
                smartlogCurrentData.PdMaxCurrent = usTmp;
                LoggerManager.Debug("Pressure downstream max value current period: {0}", smartlogCurrentData.PdMaxCurrent);
            }
            return retVal;
        }

        public void Estrazione_GdFCurrentDigitalInputStatus(ushort digitalInputStatus)
        {
            ushort mask = 0x0001;
            for (int i = 0; i < smartlogCurrentData.DigitalInputsCurrentStatus.Length; i++)
            {
                mask = (ushort)(1 << i);
                smartlogCurrentData.DigitalInputsCurrentStatus[i].CurrentStatus = ((digitalInputStatus & mask) > 0);
            }
        }

        //Per il terminale
        public bool[] Estrazione_GdFCurrentDigitalInputStatusBoolArray(ushort digitalInputStatus)
        {
            bool[] digitalInputsCurrentStatusBoolArray = new bool[8];
            ushort mask = 0x0001;
            for (int i = 0; i < digitalInputsCurrentStatusBoolArray.Length; i++)
            {
                mask = (ushort)(1 << i);
                digitalInputsCurrentStatusBoolArray[i] = ((digitalInputStatus & mask) > 0);
            }
            return digitalInputsCurrentStatusBoolArray;
        }

        public void Estrazione_GdFDigitalInputFaultStatus(ushort digitalInputStatus)
        {
            ushort mask = 0x0001;
            for (int i = 0; i < smartlogCurrentData.DigitalInputsCurrentStatus.Length; i++)
            {
                mask = (ushort)(1 << i);
                smartlogCurrentData.DigitalInputsCurrentStatus[i].FaultStatus = ((digitalInputStatus & mask) > 0);
                LoggerManager.Debug("Status of DigitalIput {0} is: {1} ", i, smartlogCurrentData.DigitalInputsCurrentStatus[i].isInNormalStatus().Value ? "normal" : "fault");
            }
        }

        public void Estrazione_GdFCurrentAlarmStatus(ushort alarmStatus)
        {
            ushort mask = 0x0001;
            for (int i = 0; i < smartlogCurrentData.AlarmsCurrentStatus.Length; i++)
            {
                mask = (ushort)(1 << i);
                if (Enum.IsDefined(typeof(GdfAlarmType), mask))
                {
                    smartlogCurrentData.AlarmsCurrentStatus[i].alarmActive = ((alarmStatus & mask) > 0);
                    smartlogCurrentData.AlarmsCurrentStatus[i].alarmType = (GdfAlarmType)mask;
                }
                else
                {
                    LoggerManager.Error("Invalid mask {0} for Gdf alarm type", mask);
                }
            }
        }

        public void Estrazione_GdFCurrentFaultStatus(ushort faultStatus)
        {
            ushort mask = 0x0001;
            for (int i = 0; i < smartlogCurrentData.FaultsCurrentStatus.Length; i++)
            {
                mask = (ushort)(1 << i);
                if (Enum.IsDefined(typeof(GdfFaultType), mask))
                {
                    smartlogCurrentData.FaultsCurrentStatus[i].faultActive = ((faultStatus & mask) > 0);
                    smartlogCurrentData.FaultsCurrentStatus[i].faultType = (GdfFaultType)mask;
                }
                else
                {
                    LoggerManager.Error("Invalid mask {0} for Gdf fault type", mask);
                }
            }
        }

        public float getIndexFromParts(uint integerPart, ushort thousandthes)
        {
            float f = integerPart + thousandthes * (float)0.001;
            return f;
        }

        protected bool EstraiValore(FioObjectReport request, ref int offset, out string stringValue, int len)
        {
            string sTmp = StringByteHelper.ExtendedAsciiGetString(request.Report, offset, len);
            offset += len;
            stringValue = sTmp.TrimEnd('\x0');
            return true;
        }

        public bool EstraiGdfDeviceLogDateTime(byte[] buffer, ref int iOffset, out DateTime dtResult)
        {
            uint unixTime;
            dtResult = DateTime.MinValue;
            if (!EstraiValore(buffer, ref iOffset, out unixTime))
                return false;
            //dtResult = CalendarHelper.unixTimeToDateTime((int)unixTime);
            dtResult = unixTime == 0xFFFFFFFF ? DateTime.MinValue : EpochLibrary.Unix.ToDateTime(unixTime);
            LoggerManager.Debug("UnixTime: 0x{0:X2} corrisponde a {1}", unixTime, dtResult.ToString());
            return true;
        }

        public class GdF_Item
        {
            public readonly DateTime Timestamp;
            public readonly UInt16 Id;
            public readonly UInt16 Tipo;

            protected GdF_Item(UInt16 id, DateTime timestamp, UInt16 tipo)
            {
                this.Id = id;
                this.Tipo = tipo;
                this.Timestamp = timestamp;
            }

            public override string ToString()
            {
                return string.Format("Timestamp: {0} - Progr. {1} - Type {2}", this.Timestamp, this.Id, this.Tipo);
            }
            public override bool Equals(object other)
            {
                // Check whether the compared object is null.
                if (Object.ReferenceEquals(other, null)) return false;

                // Check whether the compared object references the same data.
                if (Object.ReferenceEquals(this, other)) return true;

                // Check whether the objects’ properties are equal.
                //.... in questo caso:
                GdF_Item tmp = (other as GdF_Item);
                return Id == tmp.Id && Timestamp == tmp.Timestamp;
            }

            public override int GetHashCode()
            {
                return (Timestamp.ToString() + Id.ToString()).GetHashCode();
            }
        }

        public class GdF_Event : GdF_Item
        {
            public bool Active;
            public UInt32 Mask;

            public GdF_Event(UInt16 id, DateTime timestamp, UInt16 tipo, bool active, UInt32 mask) : base(id, timestamp, tipo)
            {
                this.Active = active;
                this.Mask = mask;
            }

            public override string ToString()
            {
                return string.Format("Timestamp: {0} - Progr. {1} - Type {2}, Mask 0x{3:X8}", this.Timestamp, this.Id, this.Tipo, this.Mask);
            }
        }

        //public object lockEventi = new object();
        List<GdF_Event> EventiGdF = new List<GdF_Event>();

        public void ClearEvents()
        {
            //lock (lockEventi)
            {
                EventiGdF.Clear();
            }
        }

        public List<MeterEvent> GetGdfEventsAsMeterEvents()
        {
            MeterEvent tmp;
            List<MeterEvent> meterEventsList = new List<MeterEvent>();
            //lock (lockEventi)
            {
                foreach (GdF_Event item in EventiGdF)
                {
                    tmp = ExtractMeterEventFromGdfEvent(item);
                    if (tmp != null)
                    {
                        meterEventsList.Add(tmp);
                    }
                }
            }
            return meterEventsList;
        }

        public void GdFPrepareDifferencesEvents(IStrategyResult sr)
        {
            ((SmartlogConfiguration)sr.CurrentDeviceConfiguration).HistoricalData.DifferenceEvents = GetGdfEventsAsMeterEvents();
        }

        public void GdFPrepareHistoricalEvents(IStrategyResult sr)
        {
            ((SmartlogConfiguration)sr.CurrentDeviceConfiguration).HistoricalData.HistoricalEvents = GetGdfEventsAsMeterEvents();
        }

        public void GdFPrepareHistoricalJournalEvents(IStrategyResult sr)
        {
            ((SmartlogConfiguration)sr.CurrentDeviceConfiguration).HistoricalData.HistoricalJournalEvents = GetJournalEvents();
            ((SmartlogConfiguration)sr.CurrentDeviceConfiguration).HistoricalData.HistoricalJournalEventsAsMeterEvents = GetJournalEventsAsMeterEvents();
        }

        public void GdFPrepareDifferences(IStrategyResult sr)
        {
            GdFPrepareDifferencesLogRecords(sr);
            GdFPrepareDifferencesEvents(sr);
        }

        public void GdFPrepareHistoricalData(IStrategyResult sr)
        {
            GdFPrepareHistoricalLogRecords(sr);
            GdFPrepareHistoricalEvents(sr);
            GdFPrepareHistoricalJournalEvents(sr);
        }

        public void GdFPrepareAlarms(IStrategyResult sr)
        {
            ((SmartlogConfiguration)sr.CurrentDeviceConfiguration).HistoricalData.Alarms = GetGdfEventsAsMeterEvents();
        }


        public GdF_Event EstrazioneEveGdF(byte[] buffer, ref int offset, ref bool extractionSuccess)
        {
            extractionSuccess = true;

            //Verifico che i primi 4 bytes del record non siano tutti a 0. Se sono tutti a 0 esco dalla estrazione e restituisco success perchè vuol dire che 
            //nell'area di memoria che stiamo parsando non c'è un evento. Abbiamo già letto l'ultimo. In tutti gli altri casi in cui result == null devo restituire errore.
            byte[] timestampArray = new byte[4];
            Array.Copy(buffer, offset, timestampArray, 0, timestampArray.Length);
            if (Array.TrueForAll(timestampArray, (b => b == 0)))
                return null;

            DateTime timestamp;
            if (!EstraiGdfDeviceLogDateTime(buffer, ref offset, out timestamp))
            {
                extractionSuccess = false;
                return null;
            }

            UInt16 id;
            if (!EstraiValore(buffer, ref offset, out id))
            {
                extractionSuccess = false;
                return null;
            }

            UInt16 tipo;
            if (!EstraiValore(buffer, ref offset, out tipo))
            {
                extractionSuccess = false;
                return null;
            }

            //Event TYPE semplice => insorgenza evento => metto Active a true
            //Event type + 0x80 => cessazione evento => metto Active a false
            bool active;
            active = (tipo & 0x80) != 0;

            UInt32 mask;
            if (!EstraiValore(buffer, ref offset, out mask))
            {
                extractionSuccess = false;
                return null;
            }
            GdF_Event result = new GdF_Event(id, timestamp, tipo, active, mask);
            return result;
        }


        //Event type == 0 significa tutti gli eventi
        //Anche in questo caso il valore booleano di ritorno indica solo se si deve interrompere la ricerca. Aggiungo un booleano che indica il successo della estrazione.
        public bool SelezioneEventiGdF(byte[] buffer, ref int offset, ushort eventType, Func<GdF_Event, bool> addEventCondition, Func<GdF_Event, bool> stopCondition, out bool extractionSuccess, out string errorMessage)
        {
            extractionSuccess = true;
            errorMessage = string.Empty;

            GdF_Event result = null;
            try
            {
                result = EstrazioneEveGdF(buffer, ref offset, ref extractionSuccess);
                //bool debug = false; //DEBUGGG
                //if (debug)   //DEBUGGG
                //    throw new Exception("Eccezione di prova eventi");   //DEBUGGG
            }
            catch (Exception e)
            {
                LoggerManager.Warn("Exception in event extraction: {0}", e.Message);
                extractionSuccess = false;
                errorMessage = e.Message;
                return false;
            }
            if (result == null)
            {
                //La condizione result == null e extractionSuccess == true: Avviene quando la data in testa al record è formata da tutti zeri.
                //Devo fermarmi senza segnalare un stato di errore. Si verifica quando lo slave non contiene più eventi e ancora non ho terminato la ricerca.
                if (extractionSuccess == false)
                {
                    errorMessage = "Error in event extraction";
                    LoggerManager.Warn(errorMessage);
                }
                return false;
            }

            //Ho trovato un evento che ha tipo diverso da quello che cerco. 
            //Non lo salvo e passo oltre. Restituisco true perchè se restituissi false uscirei dal ciclo.
            bool ignoreConditionOnEventType = ((eventType != 0) && (eventType != result.Tipo) && (eventType + 0x80 != result.Tipo));

            LoggerManager.Debug("Rilevato evento con timestamp {0}", result.Timestamp.ToString());
            if (addEventCondition(result) && !ignoreConditionOnEventType)
            {
                LoggerManager.Debug("Selezionato evento {0}", result);
                EventiGdF.Add(result);

                //Converto il GdF_Event in meterEvent e lancio l'event solo se qualcuno si è registrato.
                //if (grdfEventEvent != null)
                //{
                //    MeterEvent me = ExtractMeterEventFromGdfEvent(eventType, result);
                //    RaiseGrdfEventEvent(me);
                //}
            }
            return !stopCondition(result);
        }


        private MeterEvent ExtractMeterEventFromGdfEvent(GdF_Event gdfEvent)
        {
            MeterEvent me = new MeterEvent();
            switch (gdfEvent.Tipo)
            {
                case GDF_ALARM:
                case GDF_ALARM + 0x80:
                    me = ExtractMeterEventFromGdfAlarmEvent(gdfEvent);
                    break;

                case GDF_DIG_E:
                case GDF_DIG_E + 0x80:
                    me = ExtractMeterEventFromGdfDigiEvent(gdfEvent);
                    break;

                case GDF_FAULT:
                case GDF_FAULT + 0x80:
                    me = ExtractMeterEventFromGdfFaultEvent(gdfEvent);
                    break;

                case GDF_OPRTR:
                case GDF_OPRTR + 0x80:
                    me = ExtractMeterEventFromGdfOperatorEvent(gdfEvent);
                    break;

                default:
                    me = null;
                    break;
            }
            return me;
        }

        //public delegate void GrdfEventEventHandler(MeterEvent gdfEvent);
        //public event GrdfEventEventHandler grdfEventEvent;
        //protected virtual void RaiseGrdfEventEvent(MeterEvent gdfEvent)
        //{
        //    if (grdfEventEvent != null)
        //    {
        //        grdfEventEvent(gdfEvent);
        //    }
        //}


        #region gestione giornale eventi GDF

        List<GdfJournalEvent> GiornaleGdF = new List<GdfJournalEvent>();
        public void ClearJournalEvents()
        {
            GiornaleGdF.Clear();
        }

        //Aggiornato alla mappa versione 20I
        public GdfJournalEvent EstrazioneEventoGiornaleGdF(byte[] buffer, ref int offset, ref bool extractionSuccess)
        {
            GdfJournalEventData tempResult = new GdfJournalEventData();
            try
            {
                //ushort usValue = 0;
                //uint uiValue = 0;
                //DateTime dtValue = new DateTime();
                byte[] tmpByteArray = new byte[32];
                string paramDesc = string.Empty;
                //KeyValuePair<FIOObjectId, FioLogicalObject> myKvp;
                //byte[] vf;
                extractionSuccess = true;

                //Verifico che i primi 6 bytes del record non siano tutti a 0. Se sono tutti a 0 esco dalla estrazione e restituisco success perchè vuol dire che 
                //nell'area di memoria che stiamo parsando non c'è un evento. Abbiamo già letto l'ultimo. In tutti gli altri casi in cui result == null devo restituire errore.
                byte[] timestampArray = new byte[6];
                Array.Copy(buffer, offset, timestampArray, 0, timestampArray.Length);
                if (Array.TrueForAll(timestampArray, (b => b == 0)))
                    return null;

                //Se fallisce l'estrazione 
                if (!EstraiDeviceDateTime(buffer, ref offset, out tempResult.Timestamp))
                {
                    extractionSuccess = false;
                    return null;
                }

                if (!EstraiValore(buffer, ref offset, out tempResult.EventId))
                {
                    extractionSuccess = false;
                    return null;
                }

                if (!EstraiValore(buffer, ref offset, out tempResult.Type))
                {
                    extractionSuccess = false;
                    return null;
                }

                //if (result.Type >= GiornaleEventiArray.Length) // questa condizione non è più buona
                //    return null;

                switch (tempResult.Type)
                {
                    case 0:
                        extractJournalEvent_RID_0(buffer, ref offset, ref tempResult);
                        break;

                    case 6:
                    case 9:
                    case 15:
                    case 17:
                    case 33:
                    case 34:
                        extractJournalEvent_MultiType_A(buffer, ref offset, ref tempResult);
                        break;

                    case 1:
                        extractJournalEvent_TCS_TCB_1(buffer, ref offset, ref tempResult);
                        break;

                    case 2:
                    case 3:
                        extractJournalEvent_MultiType_B(buffer, ref offset, ref tempResult);
                        break;

                    case 12:
                    case 22:
                    case 41:
                    case 42:
                    case 43:
                        extractJournalEvent_MultiType_C(buffer, ref offset, ref tempResult);
                        break;

                    case 4:
                        extractJournalEvent_ECS_ECB_4(buffer, ref offset, ref tempResult);
                        break;

                    case 5:
                        extractJournalEvent_FCS_FCB_5(buffer, ref offset, ref tempResult);
                        break;

                    case 8:
                    case 16:
                    case 26:
                    case 27:
                    case 28:
                    case 29:
                    case 38:
                        extractJournalEvent_MultiType_D(buffer, ref offset, ref tempResult);
                        break;

                    case 10:
                    case 10 + 128:
                        extractJournalEvent_RPS_10(buffer, ref offset, ref tempResult);
                        break;

                    case 18: //Modification locale d’un paramètre
                    case 18 + 128: //Modification locale d’un paramètre                            
                        extractJournalEvent_MultiType_Modification(buffer, ref offset, ref tempResult);
                        break;

                    case 19: //Modification à distance d’un paramètre
                    case 19 + 128: //Modification à distance d’un paramètre
                        extractJournalEvent_MultiType_Modification(buffer, ref offset, ref tempResult);
                        break;

                    case 20: //Mise à l’heure de l’horloge interne
                        extractJournalEvent_MAH_20(buffer, ref offset, ref tempResult);
                        break;

                    case 21: //Tentative de téléchargement d'une mise-à-jour du firmware
                    case 21 + 128: //Tentative de téléchargement d'une mise-à-jour du firmware
                        extractJournalEvent_FMT_21(buffer, ref offset, ref tempResult);
                        break;

                    case 23:
                    case 30:
                    case 31:
                        extractJournalEvent_MultiType_E(buffer, ref offset, ref tempResult);
                        break;

                    case 24: //MAF Mise-à-jour du firmware
                        extractJournalEvent_MAF_24(buffer, ref offset, ref tempResult);
                        break;

                    case 45: //Réception d’un SMS invalide
                        extractJournalEvent_RSI_45(buffer, ref offset, ref tempResult);
                        break;

                    default:
                        offset += 66;
                        break;
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error(ex);
                extractionSuccess = false;
                return null;
            }
            return new GdfJournalEvent(tempResult);
        }


        #region metodi di estrazione dei tipi di evento

        //RIVEDERE: in mappa 24 campo 2 è vuoto
        private void extractJournalEvent_RID_0(byte[] buffer, ref int offset, ref GdfJournalEventData result)
        {
            offset += 2;
            result.Campo1 = StringByteHelper.ExtendedAsciiGetString(buffer, offset, 32).TrimEnd('\0');
            offset += 32;
            result.Campo2 = StringByteHelper.ExtendedAsciiGetString(buffer, offset, 32).TrimEnd('\0');
            offset += 32;
        }

        private void extractJournalEvent_MultiType_A(byte[] buffer, ref int offset, ref GdfJournalEventData result)
        {
            //Questo metodo è adatto alla estrazione dei seguenti eventi:
            //EAD 6     //ORS 9     //TCL 15    //FCL 17    //DAL 33    //RAL 34:

            //Tutti questi eventi hanno il seguente formato: 
            //ParameterID: VUOTO        Campo1: stringa        Campo2: VUOTO


            offset += 2;
            result.Campo1 = StringByteHelper.ExtendedAsciiGetString(buffer, offset, 32).TrimEnd('\0');
            offset += 64;
        }


        private void extractJournalEvent_TCS_TCB_1(byte[] buffer, ref int offset, ref GdfJournalEventData result)
        {
            uint uiValue = 0;
            offset = EstraiValore(buffer, offset, out result.ParameterID);
            result.Campo1 = result.ParameterID.ToString() + ";" + Encoding.ASCII.GetString(buffer, offset, 32).TrimEnd('\x0');
            offset += 32;
            offset = EstraiValore(buffer, offset, out uiValue);
            result.Campo2 = uiValue.ToString();
            offset += 28;
        }

        private void extractJournalEvent_MultiType_B(byte[] buffer, ref int offset, ref GdfJournalEventData result)
        {
            //Questo metodo è adatto alla estrazione dei seguenti eventi:
            //DCS DCB 2     //SCN SCS 3

            //Tutti questi eventi hanno il seguente formato: 
            //ParameterID: ushort        Campo1: VUOTO        Campo2: VUOTO

            offset = EstraiValore(buffer, offset, out result.ParameterID);
            offset += 64;
        }

        private void extractJournalEvent_MultiType_C(byte[] buffer, ref int offset, ref GdfJournalEventData result)
        {
            //Questo metodo è adatto alla estrazione dei seguenti eventi:
            //RPO 12     //FMS 22   //TOS 41    //TOM 42    //TOJ 43

            //Tutti questi eventi hanno il seguente formato: 
            //ParameterID: VUOTO        Campo1: stringa        Campo2: VUOTO

            offset = EstraiValore(buffer, offset, out result.ParameterID);
            result.Campo1 = result.ParameterID.ToString();
            offset += 64;
        }

        private void extractJournalEvent_ECS_ECB_4(byte[] buffer, ref int offset, ref GdfJournalEventData result)
        {
            ushort usValue = 0;
            offset = EstraiValore(buffer, offset, out result.ParameterID);
            //Suppongo che il motivo sia contenuto in un solo registro ed il resto è a zero
            offset = EstraiValore(buffer, offset, out usValue);
            result.Campo1 = usValue.ToString();
            offset += 30;
            offset += 32;
        }

        private void extractJournalEvent_FCS_FCB_5(byte[] buffer, ref int offset, ref GdfJournalEventData result)
        {
            uint uiValue = 0;
            offset = EstraiValore(buffer, offset, out result.ParameterID);
            //Sulla documentazione si dice che la durata è un long quindi 4 bytes, 
            offset = EstraiValore(buffer, offset, out uiValue);
            result.Campo1 = uiValue.ToString();
            offset += 28;
            //Sulla documentazione si dice che il volume di dati è un long quindi 4 bytes, 
            offset = EstraiValore(buffer, offset, out uiValue);
            result.Campo2 = uiValue.ToString();
            offset += 28;
        }

        private void extractJournalEvent_MultiType_D(byte[] buffer, ref int offset, ref GdfJournalEventData result)
        {
            //Questo metodo è adatto alla estrazione dei seguenti eventi:
            //EAS 8     //ECL 16    //EMA 26    //RAF 27    //RAC 28    //RMS 29    //RAZ 38

            //Tutti questi eventi hanno il seguente formato: 
            //ParameterID: VUOTO        Campo1: stringa        Campo2: VUOTO

            ushort usValue = 0;
            offset += 2;
            //Suppongo che il motivo sia contenuto in un solo registro ed il resto è a zero
            offset = EstraiValore(buffer, offset, out usValue);
            result.Campo1 = usValue.ToString();
            offset += 30;
            offset += 32;
        }


        //Questo metodo sarebbe uguale a extractJournalEvent_MultiType_Modification, ma nell'evento RPS argomento 1 ed argomento 2 devono essere invertiti
        private void extractJournalEvent_RPS_10(byte[] buffer, ref int offset, ref GdfJournalEventData result)
        {
            offset = EstraiValore(buffer, offset, out result.ParameterID);
            string paramDesc = string.Empty;
            //Restituisce il primo FioLogicalObject in cui il parameterID combacia ed almeno una delle stringhe non è vuota
            (FIOObjectId Key, FioLogicalObject Value) myKvp = FioInfo.GrdfEventJournal.GetGrdfModificationParameterCode(result.ParameterID);
            if (myKvp.Key != FIOObjectId.UNKNOWN)
            {
                paramDesc = myKvp.Value.grdfAdditionalInfo.SMSChangeParameterCode;
                LoggerManager.Debug("event type = {0},  paremeter id = {1}, paramDesc = {2}, myKvp.Key = {3}", result.Type, result.ParameterID, paramDesc, myKvp.Key);

                byte[] tmpByteArray = new byte[32];
                Array.Copy(buffer, offset, tmpByteArray, 0, 32);
                string valore = EstraiSimple(tmpByteArray, 0, myKvp.Value.grdfAdditionalInfo.mappingType, true); //true per estrazione dati dall'evento

                //BRUTTISSIMO. Aggiungo il descrittore di parametro solo nel caso in cui il type sia 10 perchè potrebbe esserci anche l'evento FPN con type 138.
                //L'evento FPN potrebbe avere un argomento lungo e perciò sono necessari due eventi per scrivere tutto l'argomento. Se aggiungessi sempre il 
                //descrittore di parametro, nel caso di evento doppio si vedrebbe FPNFPN anzichè FPN. Probabilmente è stato implementato in modo diverso 
                //rispetto agli eventi MLP ed MDP
                //result.Campo1 = valore + ";" + paramDesc;
                result.Campo1 = valore + ";";
                if (result.Type == 10)
                {
                    result.Campo1 += paramDesc;
                }

                offset += 32;

                Array.Copy(buffer, offset, tmpByteArray, 0, 32);
                valore = EstraiSimple(tmpByteArray, 0, myKvp.Value.grdfAdditionalInfo.mappingType, true); //true per estrazione dati dall'evento
                result.Campo2 = valore;
                offset += 32;

                if (needsCustomExtraction(myKvp.Key))
                {
                    EstraiCustom(myKvp.Key, ref result);
                }
            }
            else
            {
                //Questi eventi verranno poi rimossi nella 
                LoggerManager.Warn("Event not recognized: event type = {0},  paremeter id = {1},", result.Type, result.ParameterID);
                result.Campo1 = result.ParameterID.ToString() + ";";
                byte[] tmpByteArray = new byte[32];
                Array.Copy(buffer, offset, tmpByteArray, 0, 32);
                result.Campo1 = result.Campo1 + StringByteHelper.ByteArrayToString(tmpByteArray);
                offset += 32;
                Array.Copy(buffer, offset, tmpByteArray, 0, 32);
                result.Campo2 = StringByteHelper.ByteArrayToString(tmpByteArray);
                offset += 32;
            }
        }

        private void extractJournalEvent_MultiType_Modification(byte[] buffer, ref int offset, ref GdfJournalEventData result)
        {
            offset = EstraiValore(buffer, offset, out result.ParameterID);
            string paramDesc = string.Empty;
            //Restituisce il primo FioLogicalObject in cui il parameterID combacia ed almeno una delle stringhe non è vuota
            (FIOObjectId Key, FioLogicalObject Value) myKvp = FioInfo.GrdfEventJournal.GetGrdfModificationParameterCode(result.ParameterID);
            if (myKvp.Key != FIOObjectId.UNKNOWN)
            {
                switch (result.Type)
                {
                    //case 10:
                    //    paramDesc = myKvp.Value.grdfAdditionalInfo.SMSChangeParameterCode;
                    //    break;

                    case 18:
                    case 18 + 128:
                        paramDesc = myKvp.Value.grdfAdditionalInfo.LocalChangeParameterCode;
                        break;

                    case 19:
                    case 19 + 128:
                        paramDesc = myKvp.Value.grdfAdditionalInfo.RemoteChangeParameterCode;
                        break;
                }
            }

            if (!string.IsNullOrEmpty(paramDesc))
            {
                LoggerManager.Debug("event type = {0},  paremeter id = {1}, paramDesc = {2}, myKvp.Key = {3}", result.Type, result.ParameterID, paramDesc, myKvp.Key);

                result.Campo1 = paramDesc + ";";
                byte[] tmpByteArray = new byte[32];
                Array.Copy(buffer, offset, tmpByteArray, 0, 32);
                string valore = EstraiSimple(tmpByteArray, 0, myKvp.Value.grdfAdditionalInfo.mappingType, true); //true per estrazione dati dall'evento
                result.Campo1 = result.Campo1 + valore;
                offset += 32;
                Array.Copy(buffer, offset, tmpByteArray, 0, 32);
                valore = EstraiSimple(tmpByteArray, 0, myKvp.Value.grdfAdditionalInfo.mappingType, true); //true per estrazione dati dall'evento
                result.Campo2 = valore;
                offset += 32;

                if (needsCustomExtraction(myKvp.Key))
                {
                    EstraiCustom(myKvp.Key, ref result);
                }
            }
            else
            {
                //Questi eventi verranno poi rimossi nella 
                LoggerManager.Warn("Event not recognized: event type = {0},  paremeter id = {1},", result.Type, result.ParameterID);
                result.Campo1 = result.ParameterID.ToString() + ";";
                byte[] tmpByteArray = new byte[32];
                Array.Copy(buffer, offset, tmpByteArray, 0, 32);
                result.Campo1 += StringByteHelper.ByteArrayToString(tmpByteArray);
                offset += 32;
                Array.Copy(buffer, offset, tmpByteArray, 0, 32);
                result.Campo2 = StringByteHelper.ByteArrayToString(tmpByteArray);
                offset += 32;
            }
        }


        private void extractJournalEvent_MAH_20(byte[] buffer, ref int offset, ref GdfJournalEventData result)
        {
            DateTime dtValue;

            offset += 2;
            //Le date sono espresse su 6 bytes
            if (EstraiDeviceDateTime(buffer, ref offset, out dtValue))
            {
                result.Campo1 = dtValue.ToString("dd/MM/yyyy HH:mm:ss");
                offset += 26;
            }
            else
            {
                offset += 32;
            }

            if (EstraiDeviceDateTime(buffer, ref offset, out dtValue))
            {
                result.Campo2 = dtValue.ToString("dd/MM/yyyy HH:mm:ss");
                offset += 26;
            }
            else
            {
                offset += 32;
            }
            //LoggerManager.Debug("result.Campo1 = {0},  result.Campo2 = {1}", result.Campo1, result.Campo2);
        }

        private void extractJournalEvent_FMT_21(byte[] buffer, ref int offset, ref GdfJournalEventData result)
        {
            offset += 2; //Il parameterID non interessa ed è sempre 0.
            result.Campo1 = StringByteHelper.ExtendedAsciiGetString(buffer, offset, 32).TrimEnd('\0');
            offset += 32;
            //C'è un errore nel campo2 di alcuni di questi eventi che vengono dllo smartlog. non copio campo2 tanto non serve
            //result.Campo2 = StringByteHelper.ExtendedAsciiGetString(buffer, offset, 32).TrimEnd('\0');
            result.Campo2 = string.Empty;
            offset += 32;
        }

        private void extractJournalEvent_MultiType_E(byte[] buffer, ref int offset, ref GdfJournalEventData result)
        {
            //Questo metodo è adatto alla estrazione dei seguenti eventi:
            //FME 23     //DYI 30    //DYC 31

            //Tutti questi eventi hanno il seguente formato: 
            //ParameterID: stringa        Campo1: stringa        Campo2: VUOTO

            ushort usValue = 0;
            offset = EstraiValore(buffer, offset, out result.ParameterID);
            result.Campo1 = result.ParameterID.ToString() + ";";
            //Suppongo che il motivo sia contenuto in un solo registro ed il resto è a zero
            offset = EstraiValore(buffer, offset, out usValue);
            result.Campo1 = result.Campo1 + usValue.ToString();
            offset += 30;
            offset += 32;
        }

        private void extractJournalEvent_MAF_24(byte[] buffer, ref int offset, ref GdfJournalEventData result)
        {
            byte[] vf = new byte[2];
            offset += 2;
            //Le versioni firmware sono su un solo registro, ossia su due bytes
            vf = new byte[2];
            vf[0] = buffer[offset++];
            vf[1] = buffer[offset++];
            result.Campo1 = extractGrdfVF(vf);
            offset += 30;

            vf[0] = buffer[offset++];
            vf[1] = buffer[offset++];
            result.Campo2 = extractGrdfVF(vf);
            offset += 30;
        }


        private void extractJournalEvent_RSI_45(byte[] buffer, ref int offset, ref GdfJournalEventData result)
        {
            uint uiValue = 0;
            offset += 2;
            result.Campo1 = StringByteHelper.ExtendedAsciiGetString(buffer, offset, 32).TrimEnd('\0');
            offset += 32;

            //byte[] tmpByteArray = new byte[32];
            //Array.Copy(buffer, offset, tmpByteArray, 0, 32);
            //result.Campo1 = StringByteHelper.ByteArrayToString(tmpByteArray);
            //offset += 32;
            offset = EstraiValore(buffer, offset, out uiValue);
            result.Campo2 = uiValue.ToString();
            offset += 28;
        }

        #endregion



        //Anche in questo caso il valore booleano di ritorno indica solo se si deve interrompere la ricerca. Aggiungo un booleano che indica il successo della estrazione.
        public bool SelezioneEventiGiornaleGdF(byte[] buffer, ref int offset, Func<GdfJournalEvent, bool> addEventCondition, Func<GdfJournalEvent, bool> stopCondition, out bool extractionSuccess, out string errorMessage)
        {
            //Se nella normale ricerca degli eventi tra una data di inizio e una data di fine incontro degli eventi con data 01-01-2015 (o giorni successivi) devo 
            //includerli nella lista perchè possono essere stati generati in seguito all'interruzione della alimintazione. Non devo però interrompere la ricerca.
            //Se il device resta con il clock non settato per più di 24 ore potrebbero comparire eventi con data 02-01-2015 perciò, per sicurezza, includo nella ricerca  
            //tutti gli eventi di gennaio 2015

            extractionSuccess = true;
            errorMessage = string.Empty;

            GdfJournalEvent result = null;

            try
            {
                result = EstrazioneEventoGiornaleGdF(buffer, ref offset, ref extractionSuccess);
                //bool debug = false; //DEBUGGG
                //if (debug)   //DEBUGGG
                //    throw new Exception("Eccezione di prova eventi giornale");   //DEBUGGG
            }
            catch (Exception e)
            {
                LoggerManager.Warn("Exception in journal event extraction: {0}", e.Message);
                extractionSuccess = false;
                errorMessage = e.Message;
                return false;
            }

            if (result == null)
            {
                //La condizione result == null e extractionSuccess == true: Avviene quando la data in testa al record è formata da tutti zeri.
                //Devo fermarmi senza segnalare un stato di errore. Si verifica quando lo slave non contiene più eventi e ancora non ho terminato la ricerca.
                if (extractionSuccess == false)
                {
                    errorMessage = "Error in journal event extraction";
                    LoggerManager.Warn(errorMessage);
                }
                return false;
            }
            LoggerManager.Debug("Rilevato evento del giornale con timestamp {0}", result.Timestamp.ToString());
            if (addEventCondition(result))
            {
                LoggerManager.Debug("Selezionato evento del giornale: {0}", result);
                GiornaleGdF.Add(result);

                ////Converto il JournalEvent in meterEvent e lancio l'evento solo se qualcuno si è registrato.
                //if (journalEventEvent != null)
                //{
                //    MeterEvent me = ExtractMeterEventFromJournalEvent(result);
                //    RaiseJournalEventEvent(me);
                //}
            }
            return !(stopCondition(result));
        }

        //public delegate void JournalEventEventHandler(MeterEvent journalItem);
        //public event JournalEventEventHandler journalEventEvent;
        //protected virtual void RaiseJournalEventEvent(MeterEvent journalItem)
        //{
        //    if (journalEventEvent != null)
        //    {
        //        journalEventEvent(journalItem);
        //    }
        //}

        //Usato solo nella estrazione dei valori dei parametri negli eventi di modifica parametro (18 e 19)
        private string EstraiSimple(byte[] buffer, int offset, GrdfMappingType mappingType, bool extractFromEvent)
        {
            string retval = string.Empty;
            ushort usValue;
            uint uiValue;
            float fValue;

            //Correzione del mappingType. Negli eventi 18 e 19 tutti gli interi sono mappati su 4 bytes, quindi 
            //se il metodo viene usato per estrarre dati dagli eventi 18 e 19 devo cambiare il mappingType in modo 
            //anche gli ushort vengano estratti come uint. Se invece uso il metodo per estrarre dati che vengono 
            //dai registri allora la mappatura dei tipi è corretta.
            if (extractFromEvent)
            {
                if (mappingType == GrdfMappingType.TypeUshort)
                    mappingType = GrdfMappingType.TypeUint;
            }
            switch (mappingType)
            {
                case GrdfMappingType.TypeUshort:
                    EstraiValore(buffer, offset, out usValue);
                    retval = usValue.ToString();
                    break;

                case GrdfMappingType.TypeUint:
                    EstraiValore(buffer, offset, out uiValue);
                    retval = uiValue.ToString();
                    break;

                case GrdfMappingType.TypeFloat:
                    EstraiValore(buffer, offset, out fValue);
                    retval = fValue.ToString();
                    break;

                case GrdfMappingType.TypeString:
                    retval = StringByteHelper.ByteArrayToString(buffer);
                    break;

                case GrdfMappingType.TypeAsciiString:
                    retval = StringByteHelper.ExtendedAsciiGetString(buffer, offset, 32).Replace('\0', ' ').Trim();
                    break;
            }
            return retval;
        }


        private bool needsCustomExtraction(FIOObjectId logicalObj)
        {
            FIOObjectId[] customObjects = { FIOObjectId.GdFAlarmsEnable, FIOObjectId.GdFPowerSupplyType, FIOObjectId.GdFFaultsEnable, FIOObjectId.GdFTotalizer, FIOObjectId.GdFPulseWeight, FIOObjectId.GdFDinAlarmLevelMask,
                                            FIOObjectId.GdFCommunicationPrimaryRetriesDelay, FIOObjectId.GdFCommunicationSecondaryRetriesDelay, FIOObjectId.GdFAlarmPrimaryRetriesDelay,
                                            FIOObjectId.GdFAlarmSecondaryRetriesDelay };
            return (customObjects.Contains(logicalObj));
        }


        string[] faultCodes =  { "INIDALM", //Inhibition Défaut Alimentation valeur
                                    "INIDINT", //Inhibition Défaut Interne valeur
                                    "INIDE1", //Inhibition Défaut EANA1 valeur
                                    "INIDE2", //Inhibition Défaut EANA2 valeur
                                    "INIDCD", //Inhibition Défaut Com Driver valeur
                                    "INIDCA", //Inhibition Défaut Com Alarme valeur
                               };

        string[] alarmCodes =  { "IACEIN1", "IACEIN2", "IACEIN3", "IACEIN4", "IACEIN5", "IACEIN6", "IACEIN7", "IACEIN8", //Inibizione allarmi degli ingressi digitali
                                      "ISHEPAM", //Soglia alta pressione a monte
                                      "ISBEPAM", //Soglia bassa pressione a monte
                                      "ISHEPAV", //Soglia alta pressione a valle
                                      "ISBEPAV", //Soglia bassa pressione a valle
                               };

        private string EstraiCustom(FIOObjectId customObject, ref GdfJournalEventData result)
        {
            ushort usOldVal;
            ushort usNewVal;

            string[] campo1StrArray = result.Campo1.Split(';');
            string strCode = campo1StrArray[0];
            string oldValStr = campo1StrArray[1];
            string newValStr = result.Campo2;

            switch (customObject)
            {

                case FIOObjectId.GdFPowerSupplyType:
                    string[] strings = { "Primary_battery", "Electricity_grid", "Solar_panel", "External" };
                    usOldVal = ushort.Parse(oldValStr);
                    usNewVal = ushort.Parse(newValStr);
                    string newStringOldVal = strings[usOldVal];
                    string newStringNewVal = strings[usNewVal];
                    result.Campo1 = strCode + ";" + newStringOldVal;
                    result.Campo2 = newStringNewVal;
                    break;

                case FIOObjectId.GdFFaultsEnable:
                case FIOObjectId.GdFAlarmsEnable:
                    string[] codes = faultCodes;
                    //La logica dei FAULT e degli allarmi è inversa. Uso il booleano isFault per assegnare sempre la giusta stringa
                    bool isFault = true;
                    if (customObject == FIOObjectId.GdFAlarmsEnable)
                    {
                        codes = alarmCodes;
                        isFault = false;
                    }
                    usOldVal = ushort.Parse(oldValStr);
                    usNewVal = ushort.Parse(newValStr);
                    ushort difference = (ushort)(usOldVal ^ usNewVal);
                    ushort mask = 1;
                    string strValue = string.Empty;
                    result.Campo1 = string.Empty;
                    result.Campo2 = string.Empty;
                    for (int index = 0; index < codes.Length; index++)
                    {
                        if ((mask & difference) > 0)
                        {
                            //strValue = (usNewVal & difference) > 0 ? "Not_inhibited" : "Inhibited"; //Questa non funziona
                            //strValue = isFault ? ((usNewVal & difference) > 0 ? "Not_inhibited" : "Inhibited") : ((usNewVal & difference) > 0 ? "Inhibited" : "Not_inhibited"); //Questa funziona
                            strValue = ((usNewVal & difference) > 0) == isFault ? "Not_inhibited" : "Inhibited"; //Questa funziona
                            result.Campo1 = result.Campo1 + codes[index] + ";";
                            result.Campo1 = result.Campo1 + strValue;
                            break;
                        }
                        mask = (ushort)(mask << 1);
                    }
                    break;

                //case FIOObjectId.GdFTotalizer:
                //    double dOldVal = double.Parse(oldValStr) / 1000;
                //    double dNewVal = double.Parse(newValStr) / 1000;
                //    result.Campo1 = strCode + ";" + dOldVal.ToString();
                //    result.Campo2 = dNewVal.ToString();
                //    break;

                case FIOObjectId.GdFTotalizer:
                case FIOObjectId.GdFPulseWeight:
                    decimal decNewVal = Decimal.Parse(newValStr) / 1000;
                    decimal decOldVal = Decimal.Parse(oldValStr) / 1000;
                    result.Campo1 = strCode + ";" + decOldVal.ToString();
                    result.Campo2 = decNewVal.ToString();
                    break;

                case FIOObjectId.GdFDinAlarmLevelMask:
                    usOldVal = ushort.Parse(oldValStr);
                    usNewVal = ushort.Parse(newValStr);
                    mask = (ushort)(usOldVal ^ usNewVal);
                    usNewVal = (ushort)(usNewVal & mask);
                    result.Campo1 = strCode + ";" + getModifiedDinIndex(mask).ToString();
                    result.Campo2 = usNewVal.ToString();
                    break;

                case FIOObjectId.GdFCommunicationPrimaryRetriesDelay:
                case FIOObjectId.GdFCommunicationSecondaryRetriesDelay:
                case FIOObjectId.GdFAlarmPrimaryRetriesDelay:
                case FIOObjectId.GdFAlarmSecondaryRetriesDelay:
                    //Devo dividere per 60 per trasformare i secondi in minuti
                    usOldVal = (ushort)(ushort.Parse(oldValStr) / 60);
                    usNewVal = (ushort)(ushort.Parse(newValStr) / 60);
                    result.Campo1 = strCode + ";" + usOldVal.ToString();
                    result.Campo2 = usNewVal.ToString();
                    break;
            }

            return string.Empty;
        }

        private int getModifiedDinIndex(ushort mask)
        {
            int torNumber = 1;
            while ((mask >>= 1) != 0)
            {
                torNumber++;
            }
            return torNumber;
        }

        private bool needsCustomExtractionSMS(FIOObjectId logicalObj)
        {
            //FIOObjectId[] customObjects = { FIOObjectId.GdFPowerSupplyType, FIOObjectId.GdFFaultsEnable, FIOObjectId.GdFTotalizer };
            //return (customObjects.Contains(logicalObj));
            return false;
        }

        private string EstraiCustomSMS(FIOObjectId customObject, ref GdfJournalEvent result)
        {
            return string.Empty;
        }



        //Questo metodo è usato solo da terminale. Devo cercare di toglierlo.
        //Il problema è che il terminale usa i campi GlobalID ed InizioFine di MeterEvent.
        //Se riesco a fare in modo che il terminale non usi tali campi posso eliminare
        //Questo metodo e fare in modo che il terminale gestisca direttamente i GdfJournalEvent
        //Sarebbe meglio. 
        public List<MeterEvent> GetJournalEventsAsMeterEvents()
        {
            return GetJournalEventsAsMeterEvents(DateTime.MinValue, DateTime.MaxValue);
        }

        public List<GdfJournalEvent> GetJournalEvents()
        {
            return GetJournalEvents(DateTime.MinValue, DateTime.MaxValue);
        }


        //Questo metodo è usato solo da terminale. Devo cercare di toglierlo.
        //Il problema è che il terminale usa i campi GlobalID ed InizioFine di MeterEvent.
        //Se riesco a fare in modo che il terminale non usi tali campi posso eliminare
        //Questo metodo e fare in modo che il terminale gestisca direttamente i GdfJournalEvent
        //Sarebbe meglio.
        public List<MeterEvent> GetJournalEventsAsMeterEvents(DateTime fromDate, DateTime toDate)
        {
            List<MeterEvent> result = new List<MeterEvent>();
            List<GdfJournalEvent> listedJournalEvents = GetJournalEvents(fromDate, toDate);
            foreach (GdfJournalEvent evt in listedJournalEvents)
            {
                MeterEvent tmpMe = ExtractMeterEventFromJournalEvent(evt);
                if (!string.IsNullOrEmpty(tmpMe.Descrizione))
                {
                    result.Add(tmpMe);
                }
                else
                {
                    LoggerManager.Warn($"Received event number {tmpMe.ProgressivoEvento} at time {tmpMe.DataEvento} that is not associated to a Grdf code. The event won't be visualized.");
                }
            }
            return result;
        }

        public List<GdfJournalEvent> GetJournalEvents(DateTime fromDate, DateTime toDate)
        {
            Func<GdfJournalEvent, bool> filter;
            List<GdfJournalEvent> result = new List<GdfJournalEvent>();
            if (applyDateFilter(fromDate, toDate))
            {
                //filter = t => t.Timestamp >= fromDate && t.Timestamp <= toDate;
                filter = t => DateTime.Compare(t.Timestamp, fromDate) >= 0 && DateTime.Compare(t.Timestamp, toDate) <= 0;
            }
            else
            {
                filter = t => true;
            }
            foreach (GdfJournalEvent item in GiornaleGdF.Where(filter).Distinct())
            {
                result.Add(item);
            }
            return result;
        }

        private MeterEvent ExtractMeterEventFromJournalEvent(GdfJournalEvent item)
        {
            MeterEvent meterEvent = new MeterEvent
            {
                DataEvento = item.Timestamp,
                ProgressivoEvento = item.EventId
            };

            GDF.LookUpTableItem luti = GDF.GdfJournalEventManager.getEventInfo(item);

            if (luti != null)
            {
                meterEvent.GlobalID = luti.globalID;
                meterEvent.Descrizione = luti.grdfCode;
                meterEvent.InizioFine = luti.phase;

                //meterEvent.HexEvento = (0x80 + item.Type).ToString("X2");
                meterEvent.HexEvento = item.Type.ToString();
                meterEvent.InfoAggiuntive1 = item.Campo1;
                meterEvent.InfoAggiuntive2 = item.Campo2;
            }

            return meterEvent;
        }

        #region Accorpamento eventi doppi

        public void catCoupledEvents()
        {
            List<GdfJournalEvent> toBeAdded = new List<GdfJournalEvent>();
            List<GdfJournalEvent> toBeRemoved = new List<GdfJournalEvent>();
            //Seleziono tutti gli eventi di tipo 18+128, 19+128, 10+128 e 21+128
            List<GdfJournalEvent> additionalEvents = GiornaleGdF.Where(je => (je.Type == (ushort)(18 + 128)) || (je.Type == (ushort)(19 + 128)) || (je.Type == (ushort)(10 + 128)) || (je.Type == (ushort)(21 + 128))).ToList();

            ////Rimuovo dalla lista originale tutti gli eventi 18+128, 19+128, 10+128 e 21+128
            //GiornaleGdF.RemoveAll(je => (je.Type == (ushort)(18 + 128)) || (je.Type == (ushort)(19 + 128)) || (je.Type == (ushort)(10 + 128)) || (je.Type == (ushort)(21 + 128)));

            //Per ognuno degli eventi di tipo , 19+128 e 10+128 cerco l'evento accoppiato di tipo 18, 19, 10, 21
            GdfJournalEvent originalEvent;
            GdfJournalEvent newEvent;
            foreach (GdfJournalEvent aje in additionalEvents)
            {
                originalEvent = GiornaleGdF.Where(je => (je.Timestamp == aje.Timestamp) && (je.EventId == aje.EventId) && (aje.Type == je.Type + 128) && (je.ParameterID == aje.ParameterID)).Single();
                if (originalEvent != null)
                {
                    newEvent = journalEventCat(originalEvent, aje);
                    if (newEvent == null)
                    {
                        throw new Exception(string.Format("Failure in combining events {0} and {1}", originalEvent.ToString(), aje.ToString()));
                    }
                    else
                    {
                        toBeAdded.Add(newEvent);
                        toBeRemoved.Add(aje);
                        toBeRemoved.Add(originalEvent);
                    }
                }
                else
                {
                    throw new Exception(string.Format("Missing original evento for extension event {0}", aje.ToString()));
                }
            }
            if (toBeRemoved.Count > 0)
                GiornaleGdF.RemoveAll(e => toBeRemoved.Contains(e));
            if (toBeAdded.Count > 0)
                GiornaleGdF.AddRange(toBeAdded);
        }

        private GdfJournalEvent journalEventCat(GdfJournalEvent original, GdfJournalEvent extension)
        {
            GdfJournalEventData tempEvent = new GdfJournalEventData(original);
            if (!string.IsNullOrEmpty(extension.Campo1))
            {
                tempEvent.Campo1 = original.Campo1 + extension.Campo1.Substring(extension.Campo1.IndexOf(';') + 1);
            }

            if (!string.IsNullOrEmpty(extension.Campo2))
            {
                tempEvent.Campo2 = original.Campo2 + extension.Campo2;
            }

            if (!string.IsNullOrEmpty(extension.Campo3))
            {
                tempEvent.Campo3 = original.Campo3 + extension.Campo3;
            }

            return new GdfJournalEvent(tempEvent);
        }

        #endregion

        #region rimozione eventi di modifica paremetro non richiesti da GRDF

        public void deleteUnmappedModificationEvent()
        {
            ushort registerAddr;

            //Devo rimuovere tutti gli eventi di tipi 10, 18, 19, 18+128 e 19+128 per cui GdfJournalEvent.Campo1 è una stringa che contiene un ';' e in cui la prima parte è un numero.
            //Devo anche rimuovere gli eventi di tipo 18 con per cui GdfJournalEvent.Campo1 inizia per "LFTPSADD:IP" o "LFTPSADD:FP"

            #region rimozione eventi che non hanno una etichetta

            //Rimuovo tutti gli eventi di tipo 10, 18 e 19 per cui GdfJournalEvent.Campo1 è una stringa che contiene un ';' e in cui la prima parte è un numero.
            List<GdfJournalEvent> unmappedEventsList = new List<GdfJournalEvent>();
            unmappedEventsList = GiornaleGdF.Where(je => ((je.Type == (ushort)(10)) || (je.Type == (ushort)(18)) || (je.Type == (ushort)(19))) &&
                ushort.TryParse(je.Campo1.Substring(0, je.Campo1.IndexOf(';')), out registerAddr)).ToList();

            GiornaleGdF.RemoveAll(je => ((je.Type == (ushort)(10)) || (je.Type == (ushort)(18)) || (je.Type == (ushort)(19))) &&
                ushort.TryParse(je.Campo1.Substring(0, je.Campo1.IndexOf(';')), out registerAddr));

            #endregion


            #region rimozione eventi modifica locale indirizzo ftp e protocollo ftp

            //Rimuovo anche tutti gli eventi di modifica locale FTP per i patrametri IP ed FP. Vengono generati da Fiorentini ma non voluti da GRDF. Almeno per adesso.
            unmappedEventsList.AddRange(GiornaleGdF.Where((je => je.Type == (ushort)(18) && ((je.Campo1.StartsWith("LFTPSADD;IP")) || (je.Campo1.StartsWith("LFTPSADD;FP"))))));

            GiornaleGdF.RemoveAll(je => je.Type == (ushort)(18) && ((je.Campo1.StartsWith("LFTPSADD;IP")) || (je.Campo1.StartsWith("LFTPSADD;FP"))));

            #endregion


            #region rimozione eventi modifica locale indirizzo ftp vecchia maniera

            //Rimuovo anche tutti gli eventi di modifica locale FTP che hanno lo stesso formato degli eventi MLP.
            //Questo è necessario per retrocompatibilità: gli eventi di modifica locale dei parametri FTP sono 
            //quelli descritti nel Fiche I o non devono esserci affatto.
            unmappedEventsList.AddRange(GiornaleGdF.Where((je => je.Type == (ushort)(18) && (je.Campo1.StartsWith("LFTPSADD;7FPN")))));

            GiornaleGdF.RemoveAll(je => je.Type == (ushort)(18) && (je.Campo1.StartsWith("LFTPSADD;7FPN")));

            #endregion


            #region rimozione eventi accoppiati (18+128 e 19+128)

            //Rimuovo anche anche tutti gli eventi di yipo 18+128 e 19+128 che hanno lo stesso timestamp degli eventi 18 e 19 da rimuovere
            List<GdfJournalEvent> additionaUnmappedEventsList = new List<GdfJournalEvent>();
            foreach (GdfJournalEvent unmappedBaseEvent in unmappedEventsList)
            {
                GiornaleGdF.RemoveAll(je => (je.Timestamp == unmappedBaseEvent.Timestamp) && (je.EventId == unmappedBaseEvent.EventId) && (je.Type == unmappedBaseEvent.Type + 128) && (je.ParameterID == unmappedBaseEvent.ParameterID));
            }

            #endregion

        }

        #endregion

        #endregion


        const UInt16 GDF_ALARM = 30;
        const UInt16 GDF_DIG_E = 31;
        const UInt16 GDF_FAULT = 32;
        const UInt16 GDF_OPRTR = 33;

        #region digital inputs

        public List<MeterEvent> GetDigiEvents()
        {
            return GetDigiEvents(DateTime.MinValue, DateTime.MaxValue);
        }


        protected static EgId.EInfo[] DINChangeStateEventiArray = new EgId.EInfo[]
        {
            new EgId.EInfo("DIN 1 state change", EventStartEnd.Inizio, EgId.CambioStatoIngressoDigitale1),
            new EgId.EInfo("DIN 1 state change", EventStartEnd.Fine, EgId.CambioStatoIngressoDigitale1),
            new EgId.EInfo("DIN 2 state change", EventStartEnd.Inizio, EgId.CambioStatoIngressoDigitale2),
            new EgId.EInfo("DIN 2 state change", EventStartEnd.Fine, EgId.CambioStatoIngressoDigitale2),
            new EgId.EInfo("DIN 3 state change", EventStartEnd.Inizio, EgId.CambioStatoIngressoDigitale3),
            new EgId.EInfo("DIN 3 state change", EventStartEnd.Fine, EgId.CambioStatoIngressoDigitale3),
            new EgId.EInfo("DIN 4 state change", EventStartEnd.Inizio, EgId.CambioStatoIngressoDigitale4),
            new EgId.EInfo("DIN 4 state change", EventStartEnd.Fine, EgId.CambioStatoIngressoDigitale4),
            new EgId.EInfo("DIN 5 state change", EventStartEnd.Inizio, EgId.CambioStatoIngressoDigitale5),
            new EgId.EInfo("DIN 5 state change", EventStartEnd.Fine, EgId.CambioStatoIngressoDigitale5),
            new EgId.EInfo("DIN 6 state change", EventStartEnd.Inizio, EgId.CambioStatoIngressoDigitale6),
            new EgId.EInfo("DIN 6 state change", EventStartEnd.Fine, EgId.CambioStatoIngressoDigitale6),
            new EgId.EInfo("DIN 7 state change", EventStartEnd.Inizio, EgId.CambioStatoIngressoDigitale7),
            new EgId.EInfo("DIN 7 state change", EventStartEnd.Fine, EgId.CambioStatoIngressoDigitale7),
            new EgId.EInfo("DIN 8 state change", EventStartEnd.Inizio, EgId.CambioStatoIngressoDigitale8),
            new EgId.EInfo("DIN 8 state change", EventStartEnd.Fine, EgId.CambioStatoIngressoDigitale8)
        };

        public List<MeterEvent> GetDigiEvents(DateTime fromDate, DateTime toDate)
        {
            Func<GdF_Event, bool> filter;
            List<MeterEvent> result = new List<MeterEvent>();

            //Ho già filtrato per data e tipo nella richiesta degli eventi. qui il filtraggio dovrebbe essere inutile.
            if (applyDateFilter(fromDate, toDate))
            {
                filter = t => (t.Tipo == GDF_DIG_E || t.Tipo == GDF_DIG_E + 0x80) && TORBit(t.Mask) && t.Timestamp >= fromDate && t.Timestamp <= toDate;
            }
            else
            {
                filter = t => (t.Tipo == GDF_DIG_E || t.Tipo == GDF_DIG_E + 0x80) && TORBit(t.Mask);
            }
            //foreach (GdF_Event item in EventiGdF.Where(filter).Distinct(new GdF_Event.Comparer()))
            foreach (GdF_Event item in EventiGdF.Where(filter).Distinct())
            {
                result.Add(ExtractMeterEventFromGdfDigiEvent(item));
            }
            return result;
        }

        private MeterEvent ExtractMeterEventFromGdfDigiEvent(GdF_Event item)
        {
            MeterEvent tmp = new MeterEvent();
            tmp.DataEvento = item.Timestamp;
            tmp.ProgressivoEvento = item.Id;
            tmp.SourceQueue = 1;    //Questo aiuta o crea problemi?
            tmp.InizioFine = item.Active ? EventStartEnd.Inizio : EventStartEnd.Fine;
            int torN = 1;
            uint mask = item.Mask;
            while ((mask >>= 1) != 0)
                torN++;

            int index = (torN - 1) * 2 + (item.Active ? 0 : 1);
            EgId.EInfo currEInfo = DINChangeStateEventiArray[index];
            tmp.GlobalID = currEInfo.globalID;
            tmp.Descrizione = currEInfo.description; //Provvisorio
            tmp.InizioFine = currEInfo.fase;

            tmp.HexEvento = (0x30 + torN + (item.Active ? 0x10 : 0)).ToString("X2");
            return tmp;
        }

        private bool TORBit(UInt32 mask)
        {
            //return (mask & 0xFF0) != 0;
            return (mask & 0x000000FF) != 0;

        }

        #endregion

        #region operator presence

        public List<MeterEvent> GetOperEvents()
        {
            return GetOperEvents(DateTime.MinValue, DateTime.MaxValue);
        }

        protected static EgId.EInfo[] OperatorPresenceEventiArray = new EgId.EInfo[]
        {
            new EgId.EInfo("Operator presence", EventStartEnd.Inizio, EgId.PresenzaOperatore),
            new EgId.EInfo("Operator presence", EventStartEnd.Fine, EgId.PresenzaOperatore),
        };

        public List<MeterEvent> GetOperEvents(DateTime fromDate, DateTime toDate)
        {
            Func<GdF_Event, bool> filter;
            //Ho già filtrato per data e tipo nella richiesta degli eventi. qui il filtraggio dovrebbe essere inutile.

            if (applyDateFilter(fromDate, toDate))
            {
                filter = t => (t.Tipo == GDF_OPRTR || t.Tipo == GDF_OPRTR + 0x80) && t.Timestamp >= fromDate && t.Timestamp <= toDate;
            }
            else
            {
                //non applico il filtro su data inizio e data di fine
                filter = t => (t.Tipo == GDF_OPRTR || t.Tipo == GDF_OPRTR + 0x80);
            }
            List<MeterEvent> result = new List<MeterEvent>();
            //foreach (GdF_Event item in EventiGdF.Where(filter).Distinct(new GdF_Event.Comparer()))
            foreach (GdF_Event item in EventiGdF.Where(filter).Distinct())
            {
                result.Add(ExtractMeterEventFromGdfOperatorEvent(item));
            }
            return result;
        }

        private MeterEvent ExtractMeterEventFromGdfOperatorEvent(GdF_Event item)
        {
            MeterEvent tmp = new MeterEvent();
            tmp.DataEvento = item.Timestamp;
            tmp.ProgressivoEvento = item.Id;
            tmp.SourceQueue = 1;    //Questo aiuta o crea problemi?

            int index = item.Active ? 0 : 1;
            EgId.EInfo currEInfo = OperatorPresenceEventiArray[index];
            tmp.GlobalID = currEInfo.globalID;
            tmp.Descrizione = currEInfo.description; //Provvisorio
            tmp.InizioFine = currEInfo.fase;

            tmp.HexEvento = item.Active ? "52" : "51";
            return tmp;
        }

        #endregion

        #region alarms

        public List<MeterEvent> GetGdFAlarms()
        {
            return GetGdFAlarms(DateTime.MinValue, DateTime.MaxValue);
        }

        public List<MeterEvent> GetGdFAlarms(DateTime fromDate, DateTime toDate)
        {
            Func<GdF_Event, bool> alarmFilter;
            List<MeterEvent> result = new List<MeterEvent>();

            //Ho già filtrato per data e tipo nella richiesta degli eventi. qui il filtraggio dovrebbe essere inutile.
            if (applyDateFilter(fromDate, toDate))
            {
                //applico il filtro per data di inizio e data di fine
                alarmFilter = t => (t.Tipo == GDF_ALARM || t.Tipo == GDF_ALARM + 0x80) && t.Timestamp >= fromDate && t.Timestamp <= toDate;
            }
            else
            {
                //li prendo tutti senza applicare il filtro per data di inizio e data di fine
                alarmFilter = t => (t.Tipo == GDF_ALARM || t.Tipo == GDF_ALARM + 0x80);
            }

            //Tutti gli allarmi
            //foreach (GdF_Event item in EventiGdF.Where(alarmFilter).Distinct(new GdF_Event.Comparer()))
            foreach (GdF_Event item in EventiGdF.Where(alarmFilter).Distinct())
            {
                AddGdfAlarm(item, result);
            }

            return result;
        }



        private bool applyDateFilter(DateTime fromDate, DateTime toDate)
        {
            if (fromDate == DateTime.MinValue || fromDate == DateTime.MaxValue)
                return false;
            if (toDate == DateTime.MinValue || toDate == DateTime.MaxValue)
                return false;
            if (fromDate > toDate)
                return false;
            return true;
        }

        protected static EgId.EInfo[] GdfAlarmEventiArray = new EgId.EInfo[]
        {
            new EgId.EInfo("DIN 1 alarm", EventStartEnd.Inizio, EgId.AllarmeIngressoDigitale1),
            new EgId.EInfo("DIN 1 alarm", EventStartEnd.Fine, EgId.AllarmeIngressoDigitale1),
            new EgId.EInfo("DIN 2 alarm", EventStartEnd.Inizio, EgId.AllarmeIngressoDigitale2),
            new EgId.EInfo("DIN 2 alarm", EventStartEnd.Fine, EgId.AllarmeIngressoDigitale2),
            new EgId.EInfo("DIN 3 alarm", EventStartEnd.Inizio, EgId.AllarmeIngressoDigitale3),
            new EgId.EInfo("DIN 3 alarm", EventStartEnd.Fine, EgId.AllarmeIngressoDigitale3),
            new EgId.EInfo("DIN 4 alarm", EventStartEnd.Inizio, EgId.AllarmeIngressoDigitale4),
            new EgId.EInfo("DIN 4 alarm", EventStartEnd.Fine, EgId.AllarmeIngressoDigitale4),
            new EgId.EInfo("DIN 5 alarm", EventStartEnd.Inizio, EgId.AllarmeIngressoDigitale5),
            new EgId.EInfo("DIN 5 alarm", EventStartEnd.Fine, EgId.AllarmeIngressoDigitale5),
            new EgId.EInfo("DIN 6 alarm", EventStartEnd.Inizio, EgId.AllarmeIngressoDigitale6),
            new EgId.EInfo("DIN 6 alarm", EventStartEnd.Fine, EgId.AllarmeIngressoDigitale6),
            new EgId.EInfo("DIN 7 alarm", EventStartEnd.Inizio, EgId.AllarmeIngressoDigitale7),
            new EgId.EInfo("DIN 7 alarm", EventStartEnd.Fine, EgId.AllarmeIngressoDigitale7),
            new EgId.EInfo("DIN 8 alarm", EventStartEnd.Inizio, EgId.AllarmeIngressoDigitale8),
            new EgId.EInfo("DIN 8 alarm", EventStartEnd.Fine, EgId.AllarmeIngressoDigitale8),

            new EgId.EInfo("Pu threshold high", EventStartEnd.Inizio, EgId.SuperamentoSogliaPressioneMonteAlta),
            new EgId.EInfo("Pu threshold high", EventStartEnd.Fine, EgId.SuperamentoSogliaPressioneMonteAlta),
            new EgId.EInfo("Pu threshold low", EventStartEnd.Inizio, EgId.SuperamentoSogliaPressioneMonteBassa),
            new EgId.EInfo("Pu threshold low", EventStartEnd.Fine, EgId.SuperamentoSogliaPressioneMonteBassa),
            new EgId.EInfo("Pd threshold high", EventStartEnd.Inizio, EgId.SuperamentoSogliaPressioneValleAlta),
            new EgId.EInfo("Pd threshold high", EventStartEnd.Fine, EgId.SuperamentoSogliaPressioneValleAlta),
            new EgId.EInfo("Pd threshold low", EventStartEnd.Inizio, EgId.SuperamentoSogliaPressioneValleBassa),
            new EgId.EInfo("Pd threshold low", EventStartEnd.Fine, EgId.SuperamentoSogliaPressioneValleBassa),

            new EgId.EInfo("Operator presence timeout", EventStartEnd.Inizio, EgId.TimeoutPresenzaOperatore),
            new EgId.EInfo("Operator presence timeout", EventStartEnd.Fine, EgId.TimeoutPresenzaOperatore),

            new EgId.EInfo("Operator presence", EventStartEnd.Inizio, EgId.PresenzaOperatore),
            new EgId.EInfo("Operator presence", EventStartEnd.Fine, EgId.PresenzaOperatore)
        };

        private void AddGdfAlarm(GdF_Event item, List<MeterEvent> result)
        {
            MeterEvent tmp = ExtractMeterEventFromGdfAlarmEvent(item);
            if (tmp != null)
            {
                result.Add(tmp);
            }
        }

        private MeterEvent ExtractMeterEventFromGdfAlarmEvent(GdF_Event item)
        {
            MeterEvent tmp = new MeterEvent();
            tmp.DataEvento = item.Timestamp;
            tmp.ProgressivoEvento = item.Id;
            tmp.InizioFine = item.Active ? EventStartEnd.Inizio : EventStartEnd.Fine;
            tmp.SourceQueue = 2;    //Questo aiuta o crea problemi?

            if (item.Mask < 0x4000)
            {
                string[] codeIText = new string[] { "01", "02", "03", "04" }; //Codici da fiche I
                string[] codeFText = new string[] { "01", "02", "03", "04" }; //Codici da fiche I
                int bit = 0;
                //uint mask = item.Mask >> 8;
                uint mask = item.Mask;
                while ((mask >>= 1) != 0)
                    bit++;


                int index = bit * 2 + (item.Active ? 0 : 1);
                EgId.EInfo currEInfo = GdfAlarmEventiArray[index];
                tmp.GlobalID = currEInfo.globalID;
                tmp.Descrizione = currEInfo.description; //Provvisorio
                tmp.InizioFine = currEInfo.fase;

                if (bit < 8)
                {
                    //int code = (item.Active ? 0x20 : 0x70) + bit + 1;
                    //tmp.HexEvento = code.ToString("X2");
                    tmp.HexEvento = (bit + 5).ToString();  //Codici da fiche I
                }
                else if ((bit >= 8) && (bit < 12))
                {
                    tmp.HexEvento = (item.Active ? codeIText : codeFText)[bit - 8];
                }
                else if (bit == 12)
                {
                    //tmp.HexEvento = item.Active ? "53" : "153";
                    tmp.HexEvento = "13"; //Codici da fiche I
                }
                else if (bit == 13)
                {
                    //Questo allarme è stato inserito da Fiorentini per fare in modo che quando si preme il pulsante di presenza operatore partano
                    //le chiamate verso i quattro driver, ma non è tra gli allarmi richiesti da GRDF. Per questo motivo faccio in modo che non venga 
                    //inserito nella lista.

                    //Se restituisco null il MeterEvent non viene inserito nella lista e non viene mostrato nella history del terminale e del driver.
                    //Avrei potuto fare il filtraggio nel terminale ma ho scelto di farlo qui per fare si che l'allarme non venga mostrato nemmeno 
                    //nella history richiesta dal driver. Se un giorno GRDF lo richiedesse mi basterà unserire qui un codice e l'allarme verrà gestito
                    tmp = null;
                }
            }
            else
            {
                //tmp.Descrizione = string.Format("Unknown type alarm");
                //tmp.HexEvento = "FF";
                tmp = null;
            }
            return tmp;
        }

        #endregion

        #region faults

        protected static EgId.EInfo[] GdfFaultsEventiArray = new EgId.EInfo[]
        {
            new EgId.EInfo("External power supply missing", EventStartEnd.Inizio, EgId.MancanzaAlimentazioneEsterna),
            new EgId.EInfo("External power supply missing", EventStartEnd.Fine, EgId.MancanzaAlimentazioneEsterna),
            new EgId.EInfo("Internal fault", EventStartEnd.Inizio, EgId.MalfunzionamentoComponenteInterno),
            new EgId.EInfo("Internal fault", EventStartEnd.Fine, EgId.MalfunzionamentoComponenteInterno),
            new EgId.EInfo("Pu fault", EventStartEnd.Inizio, EgId.ErroreSensorePressioneMonte),
            new EgId.EInfo("Pu fault", EventStartEnd.Fine, EgId.ErroreSensorePressioneMonte),
            new EgId.EInfo("Pd fault", EventStartEnd.Inizio, EgId.ErroreSensorePressioneValle),
            new EgId.EInfo("Pd fault", EventStartEnd.Fine, EgId.ErroreSensorePressioneValle),
            new EgId.EInfo("Remote communication with communication driver failed", EventStartEnd.Inizio, EgId.FallimentoComunicazioneDriverDiComunicazione),
            new EgId.EInfo("Remote communication with communication driver failed", EventStartEnd.Fine, EgId.FallimentoComunicazioneDriverDiComunicazione),
            new EgId.EInfo("Remote communication with alarm driver failed", EventStartEnd.Inizio, EgId.FallimentoComunicazioneDriverDiAllarme),
            new EgId.EInfo("Remote communication with alarm driver failed", EventStartEnd.Fine, EgId.FallimentoComunicazioneDriverDiAllarme)
        };


        private MeterEvent ExtractMeterEventFromGdfFaultEvent(GdF_Event item)
        {
            MeterEvent tmp = new MeterEvent();
            tmp.DataEvento = item.Timestamp;
            tmp.ProgressivoEvento = item.Id;
            tmp.InizioFine = item.Active ? EventStartEnd.Inizio : EventStartEnd.Fine;
            tmp.SourceQueue = 3;    //Questo aiuta o crea problemi?
            //string[] codeIText = new string[] { "01", "02", "03", "04", "05", "06" };//Codici secondo il Fiche I
            //string[] codeFText = new string[] { "01", "02", "03", "04", "05", "06" };//Codici secondo il Fiche I 
            int bit = 0;
            //Filtro con 0x3F perchè nella FAULT_TAB si usano i bit da 0 a 5. In realtà il filtro è inutile. 
            uint mask = item.Mask & 0x3F;
            while ((mask >>= 1) != 0)
                bit++;
            int index = -1;
            if (bit <= 5)
            {
                index = bit * 2 + (item.Active ? 0 : 1);
            }

            EgId.EInfo currEInfo = GdfFaultsEventiArray[index];
            tmp.GlobalID = currEInfo.globalID;
            tmp.Descrizione = currEInfo.description; //Provvisorio
            tmp.InizioFine = currEInfo.fase;

            //tmp.HexEvento = (item.Active ? codeIText : codeFText)[bit]; //Codici secondo il Fiche I
            //Potrei anche commentare i due array di codici ed usare la seguente riga: 
            tmp.HexEvento = (bit + 1).ToString(); //Codici secondo il Fiche I

            return tmp;
        }

        private void AddGdfFaultEvent(GdF_Event item, List<MeterEvent> result)
        {
            result.Add(ExtractMeterEventFromGdfFaultEvent(item));
        }


        public List<MeterEvent> getGdFFaultAlarms()
        {
            return getGdFFaultAlarms(DateTime.MinValue, DateTime.MaxValue);
        }

        public List<MeterEvent> getGdFFaultAlarms(DateTime fromDate, DateTime toDate)
        {
            Func<GdF_Event, bool> faultsFilter;
            List<MeterEvent> result = new List<MeterEvent>();

            //Ho già filtrato per data e tipo nella richiesta degli eventi. qui il filtraggio dovrebbe essere inutile.
            if (applyDateFilter(fromDate, toDate))
            {
                //applico il filtro per data di inizio oe data di fine
                faultsFilter = t => (t.Tipo == GDF_FAULT || t.Tipo == GDF_FAULT + 0x80) && t.Timestamp >= fromDate && t.Timestamp <= toDate;
            }
            else
            {
                //li prendo tutti senza applicare il filtro per data di inizio e data di fine
                faultsFilter = t => (t.Tipo == GDF_FAULT || t.Tipo == GDF_FAULT + 0x80);
            }

            //foreach (GdF_Event item in EventiGdF.Where(faultsFilter).Distinct(new GdF_Event.Comparer()))
            foreach (GdF_Event item in EventiGdF.Where(faultsFilter).Distinct())
            {
                AddGdfFaultEvent(item, result);
            }
            return result;
        }

        #endregion

        #region estrazione log

        //Estrazione dei valori dal buffer ricevuto ed inserimento nel MeasuresContainer
        public bool SelezioneLogGdF(int nLog, byte[] buffer, ref int offset, Func<MeasureDescriptor, bool> addLogCondition, Func<MeasureDescriptor, bool> stopCondition, out bool extractionSuccess, out string errorMessage)
        {
            extractionSuccess = true;
            errorMessage = string.Empty;
            List<MeasureDescriptor> record = null;

            try
            {
                extractionSuccess = ExtractLogRecord(nLog, buffer, ref offset, ref record);
                //bool debug = false; //DEBUGGG
                //if (debug)   //DEBUGGG
                //    throw new Exception("Eccezione di prova logs");   //DEBUGGG
            }
            catch (Exception e)
            {
                LoggerManager.Warn("Exception in log extraction: {0}", e.Message);
                extractionSuccess = false;
                errorMessage = e.Message;
                return false;
            }
            if (!extractionSuccess)
            {
                //L'estrazione delle informazioni loggate non è riuscita, il record non è completo. La lettura deve essere abortita perchè si è perso l'allinemaneto dei record
                errorMessage = "Error in log extraction";
                LoggerManager.Warn(errorMessage);
                return false;
            }

            //Avviene quando la data in testa al record è formata da tutti zeri.
            //In analogia agli eventi ed agli allarmi devo fermarmi senza segnalare un stato di errore.
            //Si verifica quando lo slave non contiene più log e ancora non ho terminato la ricerca.
            if (record == null)
            {
                return false;
            }

            LoggerManager.Debug("Rilevato log record con timestamp {0}", record[0].Timestamp_R.ToString());
            if (addLogCondition(record[0]))
            {
                LoggerManager.Debug("Selezionato log con timestamp {0}", record[0].Timestamp_R.ToString());
                MeasuresContainer.AddRange(record);
            }
            return !(stopCondition(record[0]));
        }

        private bool ExtractLogRecord(int nLog, byte[] buffer, ref int offset, ref List<MeasureDescriptor> record)
        {

            DateTime dtDateTimeStamp;

            //Verifico che i primi 4 bytes del record non siano tutti a 0. Se sono tutti a 0 esco dalla estrazione 
            //e restituisco success perchè vuol dire che nell'area di memoria che stiamo parsando non c'è un record di log. 
            //Abbiamo già letto l'ultimo.
            byte[] timestampArray = new byte[4];
            Array.Copy(buffer, offset, timestampArray, 0, timestampArray.Length);
            if (Array.TrueForAll(timestampArray, (b => b == 0)))
            {
                record = null;
                return true;
            }

            if (!EstraiGdfDeviceLogDateTime(buffer, ref offset, out dtDateTimeStamp))
            {
                LoggerManager.Debug("Read error");
                return false;
            }

            //Occorre in ogni caso estrarre l'intero record per non perdere l'offset nel caso si desideri proseguire 
            //con le estrazioni (caso del terminale che deve scorrere più record)
            //List<MeasureDescriptor> record = null;
            LoggerManager.Debug("Reading log {0} for {1}", nLog, dtDateTimeStamp);
            bool bEstrazioneRiuscita;
            switch (nLog)
            {
                case 1:
                    bEstrazioneRiuscita = ExtractPressureRecord(buffer, ref record, ref offset, dtDateTimeStamp);
                    break;
                case 2:
                    bEstrazioneRiuscita = ExtractVolumeRecord(buffer, ref record, ref offset, dtDateTimeStamp);
                    break;
                case 3:
                    bEstrazioneRiuscita = ExtractPressureStatisticsRecord(buffer, ref record, ref offset, dtDateTimeStamp);
                    break;
                //case 4:
                //    bEstrazioneRiuscita = ExtractLog4Record(buffer, ref record, ref offset, dtDateTimeStamp);
                //    break;
                default:
                    LoggerManager.Error("Unknown log to extract");
                    return false;
            }
            return true;
        }

        private bool ExtractPressureRecord(byte[] buffer, ref List<MeasureDescriptor> record, ref int offset, DateTime dtTimestamp)
        {
            ushort usValore;
            record = new List<MeasureDescriptor>(2); //Utilizzo un record temporaneo per evitare di inserire dati parziali
            if (!EstraiValore(buffer, ref offset, out usValore))
                return false;
            record.Add(new MeasureDescriptor() { Grandezza = OutType.Pu, Timestamp_R = dtTimestamp, Check = ValidityCheck.Ok, Valore = usValore });
            if (!EstraiValore(buffer, ref offset, out usValore))
                return false;
            record.Add(new MeasureDescriptor() { Grandezza = OutType.P, Timestamp_R = dtTimestamp, Check = ValidityCheck.Ok, Valore = usValore });
            return true;
        }

        //Aggiornato alla mappa versione 20I. Il valore è su 4 bytes
        private bool ExtractVolumeRecord(byte[] buffer, ref List<MeasureDescriptor> record, ref int offset, DateTime dtTimestamp)
        {
            uint uiValore;
            ushort usValore;
            record = new List<MeasureDescriptor>(2);
            if (!EstraiValore(buffer, ref offset, out uiValore))
                return false;
            record.Add(new MeasureDescriptor() { Grandezza = OutType.Qb, Timestamp_R = dtTimestamp, Check = ValidityCheck.Ok, Valore = uiValore });
            if (!EstraiValore(buffer, ref offset, out usValore))
                return false;
            record.Add(new MeasureDescriptor() { Grandezza = OutType.GSM1, Timestamp_R = dtTimestamp, Check = ValidityCheck.Ok, Valore = (short)usValore });
            return true;
        }

        private bool ExtractPressureStatisticsRecord(byte[] buffer, ref List<MeasureDescriptor> record, ref int iOffset, DateTime dtTimestamp)
        {
            ushort usValore;
            ushort deltaT;
            record = new List<MeasureDescriptor>(6); //Utilizzo un record temporaneo per evitare di inserire dati parziali

            //Pu media
            if (!EstraiValore(buffer, ref iOffset, out usValore))
                return false;
            record.Add(new MeasureDescriptor() { Grandezza = OutType.Pu_mean, Timestamp_R = dtTimestamp, Check = ValidityCheck.Ok, Valore = usValore });

            //Pd media
            if (!EstraiValore(buffer, ref iOffset, out usValore))
                return false;
            record.Add(new MeasureDescriptor() { Grandezza = OutType.P_mean, Timestamp_R = dtTimestamp, Check = ValidityCheck.Ok, Valore = usValore });

            //Delta t Pu min
            if (!EstraiValore(buffer, ref iOffset, out deltaT))
                return false;
            //Pu min
            if (!EstraiValore(buffer, ref iOffset, out usValore))
                return false;
            record.Add(new MeasureDescriptor() { Grandezza = OutType.Pu_min, Timestamp_R = dtTimestamp.AddSeconds(deltaT), Check = ValidityCheck.Ok, Valore = usValore });

            //Delta t Pu max
            if (!EstraiValore(buffer, ref iOffset, out deltaT))
                return false;
            //Pu max
            if (!EstraiValore(buffer, ref iOffset, out usValore))
                return false;
            record.Add(new MeasureDescriptor() { Grandezza = OutType.Pu_max, Timestamp_R = dtTimestamp.AddSeconds(deltaT), Check = ValidityCheck.Ok, Valore = usValore });

            //Delta t Pd min
            if (!EstraiValore(buffer, ref iOffset, out deltaT))
                return false;
            //Pd min
            if (!EstraiValore(buffer, ref iOffset, out usValore))
                return false;
            record.Add(new MeasureDescriptor() { Grandezza = OutType.P_min, Timestamp_R = dtTimestamp.AddSeconds(deltaT), Check = ValidityCheck.Ok, Valore = usValore });

            //Delta t Pd max
            if (!EstraiValore(buffer, ref iOffset, out deltaT))
                return false;
            //Pd max
            if (!EstraiValore(buffer, ref iOffset, out usValore))
                return false;
            record.Add(new MeasureDescriptor() { Grandezza = OutType.P_max, Timestamp_R = dtTimestamp.AddSeconds(deltaT), Check = ValidityCheck.Ok, Valore = usValore });
            return true;
        }

        #endregion

        #region estrazione archivio differenze

        public bool EstrazioneDifferenceArchiveGdF(byte[] buffer, ref int offset)
        {
            List<MeasureDescriptor> measures = new List<MeasureDescriptor>();
            int newOffset = 0;
            bool extracted = false;

            //Prima di tutto devo leggere il tipo di record
            ushort recordType = 0;
            newOffset = EstraiValore(buffer, offset, out recordType);
            if (newOffset == offset)
            {
                return false;
            }
            LoggerManager.Debug("recordType: {0}", recordType);
            offset = newOffset;

            //Devo esaminare un buffer di 12 registri che può contenere 1, 2, o 3 record a secondo del tipo di record.
            switch (recordType)
            {
                case 1:
                    //Buffer di log statistico (Contiene al massimo 1 record)            
                    extracted = ExtractDifferencesArchiveBuffer_PressureStatistics(buffer, ref measures, ref offset);
                    break;

                case 2:
                    //Buffer di log pressioni (Contiene al massimo 3 record)
                    extracted = ExtractDifferencesArchiveBuffer_Pressure(buffer, ref measures, ref offset);
                    break;

                case 3:
                    //Buffer di log volumi (Contiene al massimo 2 record)
                    extracted = ExtractDifferencesArchiveBuffer_Volume(buffer, ref measures, ref offset);
                    break;

                case 4:
                    //Buffer di eventi (Contiene al massimo 2 record)
                    extracted = ExtractDifferencesArchiveBuffer_Events(buffer, ref offset);
                    break;
            }
            if ((extracted) && (recordType >= 1) && (recordType <= 3))
            {
                MeasuresContainer.AddRange(measures);
            }
            return extracted;
        }

        //Il buffer di statistica di pressione è lungo 12 registri (24 bytes)
        //Contiene un unico record lungo anch'esso 12 registri.
        //Non ci sono record vuoti.
        //Non prevedo la possibilità di saltare il record. Se il primo byte è 0 vuol dire che il record è malformato.
        private bool ExtractDifferencesArchiveBuffer_PressureStatistics(byte[] buffer, ref List<MeasureDescriptor> measures, ref int offset)
        {
            List<MeasureDescriptor> record = null;
            DateTime dtDateTimeStamp = new DateTime();
            if (!EstraiGdfDeviceLogDateTime(buffer, ref offset, out dtDateTimeStamp))
            {
                return false;
            }
            if (!ExtractPressureStatisticsRecord(buffer, ref record, ref offset, dtDateTimeStamp))
            {
                return false;
            }
            measures.AddRange(record);
            return true;
        }

        //Il buffer di pressione è lungo 12 registri (24 bytes).
        //Contiene tre record di pressione di 4 registri (8 bytes) ciascuno.
        //Dopo i tre record popolati non ci sono registri vuoti.
        //Se il primo byte di un record vale 0x00 lo salto e passo al successivo.
        //In realtà il primo record del buffer dovrebbe esserci sempre, e se il primo byte del record vale 0 dovrei 
        //passare direttamente al buffer successivo, e non al record successivo. 
        //In questo modo però il codice è piu semplice, e, se lo smartlog mette il primo record a 0 ma valorizza il
        //secondo, facendo in questo modo non me lo perdo.
        private bool ExtractDifferencesArchiveBuffer_Pressure(byte[] buffer, ref List<MeasureDescriptor> measures, ref int offset)
        {
            List<MeasureDescriptor> record = null;
            DateTime dtDateTimeStamp = new DateTime();
            for (int i = 0; i < 3; i++)
            {
                if (buffer[offset] != 0)
                {
                    if (!EstraiGdfDeviceLogDateTime(buffer, ref offset, out dtDateTimeStamp))
                    {
                        return false;
                    }
                    if (!ExtractPressureRecord(buffer, ref record, ref offset, dtDateTimeStamp))
                    {
                        return false;
                    }
                    measures.AddRange(record);
                }
                else
                {
                    offset = offset + 8;
                }
            }
            return true;
        }

        //Il buffer di volume è lungo 12 registri (24 bytes).
        //Contiene due record di volume di 5 registri (10 bytes) ciascuno.
        //Dopo i due record popolati ci sono 2 registri (4 bytes) vuoti.
        //Se il primo byte di un record vale 0x00 lo salto e passo al successivo.
        //In realtà il primo record del buffer dovrebbe esserci sempre, e se il primo byte del record vale 0 dovrei 
        //passare direttamente al buffer successivo, e non al record successivo. 
        //In questo modo però il codice è piu semplice, e, se lo smartlog mette il primo record a 0 ma valorizza il
        //secondo, facendo in questo modo non me lo perdo.
        //Dopo aver letto o saltato i due record avanzo ancora di 2 registri (4 bytes) per passare al buffer successivo.
        private bool ExtractDifferencesArchiveBuffer_Volume(byte[] buffer, ref List<MeasureDescriptor> measures, ref int offset)
        {
            List<MeasureDescriptor> record = null;
            DateTime dtDateTimeStamp = new DateTime();
            //Sarebbe auspicabile calcolare il massimo numero di record di Log 
            //contenuti in un record differenze in base alle lunghezze dei record stessi 
            for (int i = 0; i < 2; i++)
            {
                if (buffer[offset] != 0)
                {
                    if (!EstraiGdfDeviceLogDateTime(buffer, ref offset, out dtDateTimeStamp))
                    {
                        return false;
                    }
                    if (!ExtractVolumeRecord(buffer, ref record, ref offset, dtDateTimeStamp))
                    {
                        return false;
                    }
                    measures.AddRange(record);
                }
                else
                {
                    //Sarebbe auspicabile sostituire la riga seguente con 
                    //offset = offset + (2 * LOG_WINDOW_RECORD_CAPACITY[2]);
                    //o qualcosa di simile.
                    offset = offset + 8;
                }
            }
            //Dopo aver estratto o saltato i due record mi porto alla fine del buffer
            offset = offset + 4;
            return true;
        }


        //Il buffer di eventi è lungo 12 registri (24 bytes).
        //Contiene due record di eventi di 6 registri (12 bytes) ciascuno.
        //Dopo i due record popolati non ci sono registri vuoti.
        //Se il primo byte di un record vale 0x00 lo salto e passo al successivo.
        //In realtà il primo record del buffer dovrebbe esserci sempre, e se il primo byte del record vale 0 dovrei 
        //passare direttamente al buffer successivo, e non al record successivo. 
        //In questo modo però il codice è piu semplice, e, se lo smartlog mette il primo record a 0 ma valorizza il
        //secondo, facendo in questo modo non me lo perdo.
        private bool ExtractDifferencesArchiveBuffer_Events(byte[] buffer, ref int offset)
        {
            bool extractionSuccess = true;
            string errorMessage = string.Empty;
            DateTime dateToExclude = new DateTime(2015, 1, 1);
            Func<GdF_Event, bool> addEventCondition = t => t.Timestamp.Year != dateToExclude.Year && (t.Timestamp.Month != dateToExclude.Month);
            Func<GdF_Event, bool> stopCondition = t => false;
            for (int i = 0; i < 2; i++)
            {
                if (buffer[offset] != 0)
                {
                    //Anche in questo caso il valore booleano di ritorno indica solo se si deve interrompere la ricerca. 
                    //Aggiungo un booleano che indica il successo della estrazione.
                    //Ritorno false solo se c'è un errore nella estrazione.
                    if (!SelezioneEventiGdF(buffer, ref offset, 0, addEventCondition, stopCondition, out extractionSuccess, out errorMessage))
                        //return false;
                        return extractionSuccess;
                }
                else
                {
                    offset = offset + 12;
                }
            }
            return true;
        }

        #endregion

        public readonly string EMPTY_NETWORK_NAME = "---";
        public bool SelezionaNetworkRecord(byte[] buffer, ref int offset, ref List<KeyValuePair<string, short>> networkList)
        {
            int newOffset;
            bool extracted = false;
            string networkName;
            ushort dbmValue;
            newOffset = EstraiValore(buffer, offset, 16, out networkName);
            if (newOffset == offset)
            {
                return false;
            }
            offset = newOffset;

            newOffset = EstraiValore(buffer, offset, out dbmValue);
            if (newOffset == offset)
            {
                return false;
            }
            offset = newOffset;

            short shortDbmValue = (short)dbmValue;
            LoggerManager.Debug("networkName: {0},  GsmValue as int :{1}", networkName, shortDbmValue);
            if ((!string.IsNullOrEmpty(networkName)) && (shortDbmValue != 0) && (networkName != EMPTY_NETWORK_NAME))
            {
                extracted = true;
                networkList.Add(new KeyValuePair<string, short>(networkName, shortDbmValue));
            }
            return extracted;
        }

        #region preparazione della SmartlogCurrentData

        private SmartlogCurrentData smartlogCurrentData = new SmartlogCurrentData();
        FIO2_RealTimeReading GdFReadings = new FIO2_RealTimeReading();

        public void ResetSmartlogCurrentData()
        {
            smartlogCurrentData = new SmartlogCurrentData();
        }

        public SmartlogCurrentData GetSmartlogCurrentData()
        {
            return smartlogCurrentData;
        }

        public void GdFPrepareDifferencesLogRecords(IStrategyResult sr)
        {
            ((SmartlogConfiguration)sr.CurrentDeviceConfiguration).HistoricalData.DifferenceReadings.AddRange(ExtractRecordLOG());
        }

        public void GdFPrepareHistoricalLogRecords(IStrategyResult sr)
        {
            ((SmartlogConfiguration)sr.CurrentDeviceConfiguration).HistoricalData.HistoricalReadings.AddRange(ExtractRecordLOG());
        }

        //Gestione LOGs: aggregazione in record e cambio di formato
        private List<RecordLOG> ExtractRecordLOG()
        {
            List<RecordLOG> lista = new List<RecordLOG>();

            foreach (var item1 in MeasuresContainer.Distinct().GroupBy(t => t.Grandezza))
            {
                //int canale = item1.Key;
                foreach (var item2 in item1.GroupBy(t => t.Timestamp_R))
                {
                    RecordLOG nuovoRecord = new RecordLOG();
                    //nuovoRecord.Channel = canale;
                    nuovoRecord.Timestamp = item2.Key;
                    foreach (MeasureDescriptor item3 in item2)
                    {
                        nuovoRecord.Measure.Add(new RecordMeasure() { Grandezza = item3.Grandezza, Valore = item3.Valore });
                    }
                    lista.Add(nuovoRecord);
                }
            }
            MeasuresContainer.Clear();
            return lista;
        }

        #endregion

        #region esportazione delle letture verso il terminale GDF

        public List<MeasureDescriptor> getPMeasures()
        {
            return getMeasuresByOutTypes(new OutType[] { OutType.Pu, OutType.P });
        }

        public List<MeasureDescriptor> getVolumeMeasures()
        {
            return getMeasuresByOutTypes(new OutType[] { OutType.Qb });
        }

        public List<MeasureDescriptor> getSignal2G3GSamples()
        {
            return getMeasuresByOutTypes(new OutType[] { OutType.GSM1 });
        }

        public List<MeasureDescriptor> getPStatMeasures()
        {
            return getMeasuresByOutTypes(new OutType[] { OutType.Pu_min, OutType.Pu_mean, OutType.Pu_max, OutType.P_min, OutType.P_mean, OutType.P_max });
        }

        public List<MeasureDescriptor> getMeasureContainer()
        {
            return MeasuresContainer;
        }

        //lo si potrebbe mettere in MeasureStorageDataManager
        protected List<MeasureDescriptor> getMeasuresByOutTypes(OutType[] ots)
        {
            List<MeasureDescriptor> measuresList = new List<MeasureDescriptor>();
            foreach (MeasureDescriptor md in MeasuresContainer)
            {
                if (ots.Contains(md.Grandezza))
                {
                    measuresList.Add(md);
                }
            }
            return measuresList;
        }

        #endregion

        public void ClearMeasures()
        {
            MeasuresContainer.Clear();
        }
    }
}
