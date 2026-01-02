using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.FastLoggerInfo;

namespace SACObjects.Communications.Strategies
{
    public class FastLoggerStrategy : BaseStrategy
    {
        enum ConfigAreaId : ushort
        {
            UNKNOWN = 0,
            HRPSW = 1,          //Identificativi della rtu e dei riferimenti di autenticazione
            HRIO = 2,           //Lista delle televariabili di I/O
            HRCOMM = 3,         //Gestione della comunicazione modem
            HREXP = 4,          //Gestione del modulo di espansioni
            HRALM = 5,          //Configurazione teleallarmi
            HRHIST = 6,         //Configurazione archivi trend storici
            HRPARAMHR = 8,      //Parametri numerici di attributo
            HRPARAMCO = 9,      //Parametri bit di attributo
            HRPARAMDEST = 10
        }

        private bool fileOpen = false;
        private FastDeviceType deviceType = FastDeviceType.UNKNOWN;
        private readonly bool smartGridExtraction = true;

        private FastLoggerSocketProtocol fastLoggerProtocol
        {
            get
            {
                return (FastLoggerSocketProtocol)baseProtocol;
            }
        }

        public FastLoggerStrategy(FastLoggerSocketProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            TimeZoneHelper.Zone remoteZoneCode = (TimeZoneHelper.Zone)anagrafica.TMZ;
            //Nel documento "ModBus per RTU Fast (MWS, Starbox, Aqualog)" si dice che: 
            //"L’ora sulla RTU è allineate all’ora solare ECT ma con timezone impostata su GMT."
            TimeZoneHelper.Zone deviceZoneCode = (TimeZoneHelper.Zone.UTC);
            BaseDataMan = new FastLoggerDataManager(anagrafica.OFGC, remoteZoneCode, deviceZoneCode);
            ((FastLoggerDataManager)BaseDataMan).SetAnagrafica(anagrafica);
            ((FastLoggerDataManager)BaseDataMan).SmartGridExtraction = smartGridExtraction;
        }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.FastLogger);
            sr.IDTLT = anagrafica.IDTLT;
            sr.CommMode = communicationMode;

            sr.InternalInfo = new FastLoggerExtraInfo();

            //Se sono apparati posati in Uzbekistan imposto le unità di misura a Bar
            if (anagrafica.TMZ == 35)
            {
                ((FastLoggerConfiguration)sr.CurrentDeviceConfiguration).fastConfig.PuMeterUnit = "bar";
                ((FastLoggerConfiguration)sr.CurrentDeviceConfiguration).fastConfig.PdMeterUnit = "bar";
            }

            try
            {
                //Lettura del tipo di apparato
                deviceType = ReadDeviceType();
                if (deviceType == FastDeviceType.UNKNOWN)
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} Unknown device type. Assuming it is a GLOG");
                    deviceType = FastDeviceType.GLOG;
                    ClearModbusProtocolError();
                }
                ((FastLoggerDataManager)BaseDataMan).deviceType = deviceType;

                //Aggiornamento del tipo di configurazione. Da anagrafica o direttamente dall'apparato.
                //Se il valore ritornato è false non sono riuscito ad ottenere la configurazione nè da anagrafica nè dall'apparato
                bool updated = UpdateFastConfiguration(sr);

                //Lettura degli storici
                if (updated)
                    ReaHistoryFiles(sr);
                else
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} Missing configuration. Can't read History files");

                //Lettura eventi
                ReadEvents(sr);

                //Lettura dello storico degli allarmi
                ReadAlarmsHistoryFile(sr);

                //Aggiornamento clock
                UpdateClock(sr);

                //Invio dei comandi
                SendCommands(sr);
            }
            catch (Exception e)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Error during communication {e.Message}");
                throw;
            }
            //finally
            //{
            //    Terminate();
            //}
            return sr;
        }

        private void ClearModbusProtocolError()
        {
            fastLoggerProtocol.ClearError();
        }

        private bool UpdateFastConfiguration(IStrategyResult sr)
        {
            bool updated = false;
            if (deviceType == FastDeviceType.EPLOG)
            {
                updated = UpdateFastEplogConfiguration(sr);
            }

            if (deviceType == FastDeviceType.GLOG)
            {
                updated = UpdateFastGlogConfiguration(sr);
            }

            return updated;
        }

        #region Update configurazione FAST EPLOG

        private bool UpdateFastEplogConfiguration(IStrategyResult sr)
        {
            if (!string.IsNullOrEmpty(anagrafica.Parameters.parameters.AUX))
            {
                FastConfig tmpFastConfig = FastConfig.JsonRead(anagrafica.Parameters.parameters.AUX);
                if (tmpFastConfig != null)
                {
                    if ((tmpFastConfig.eplogConfig != EplogConfig.Unknown) && (tmpFastConfig.glogConfig == GlogConfig.Unknown))
                    {
                        ((FastLoggerConfiguration)sr.CurrentDeviceConfiguration).fastConfig = tmpFastConfig;
                        LoggerManager.Info($"ID {anagrafica.IDTLT} read from anagrafica JSON EPLOG configuration: {((FastLoggerConfiguration)sr.CurrentDeviceConfiguration).fastConfig}");
                        //Nel campo AUX ho trovato il Json e non deve essere modificato. Non c'è bisogno di salvarlo nuovamente
                        //nel campo AUX della anagrafica in memoria.
                    }
                    else
                    {
                        LoggerManager.Warn($"ID {anagrafica.IDTLT} Error! Found Wrong Json for EPLOG");
                    }
                }
                else
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} Failure in reading JSON EPLOG from anagrafica");
                }
            }


            if (((FastLoggerConfiguration)sr.CurrentDeviceConfiguration).fastConfig.eplogConfig != EplogConfig.Unknown)
                return true;

            bool gotHrHistConfig = ScanHrHistConfigArea(sr);
            if (gotHrHistConfig)
            {
                //Dentro il metodo updateEpLogConfigurationFromDevice aggiorno anche il campo AUX della anagrafica in memoria.
                bool updatedFromDevice = UpdateEpLogConfigurationFromDevice(sr);
                if (updatedFromDevice)
                    LoggerManager.Info($"ID {anagrafica.IDTLT} read from device EPLOG configuration type {((FastLoggerConfiguration)sr.CurrentDeviceConfiguration).fastConfig.eplogConfig}");
                else
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} can't read EPLOG configuration from anagrafica nor from device. Current configuration type is:{((FastLoggerConfiguration)sr.CurrentDeviceConfiguration).fastConfig.eplogConfig}");
                return updatedFromDevice;
            }

            LoggerManager.Info($"ID {anagrafica.IDTLT} can't read EPLOG configuration from anagrafica nor from device. Current configuration type is:{((FastLoggerConfiguration)sr.CurrentDeviceConfiguration).fastConfig.eplogConfig}");
            return false;
        }

        private bool UpdateEpLogConfigurationFromDevice(IStrategyResult sr)
        {
            if (sr.InternalInfo is not FastLoggerExtraInfo)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Invalid internal info. Can't update EPLOG configuration");
                return false;
            }

            FastLoggerExtraInfo internalInfo = (FastLoggerExtraInfo)sr.InternalInfo;

            if (internalInfo.NumbOfHrHistoricalConfigVariables != 2)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Invalid number of configuration variables {internalInfo.NumbOfHrHistoricalConfigVariables}. Can't update EPLOG configuration");
                return false;
            }

            if (internalInfo.HrHistVariableConfigurations.Length != 2)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Invalid number of configuration variables {internalInfo.HrHistVariableConfigurations.Length}. Can't update EPLOG configuration");
                return false;
            }


            if (!internalInfo.HrHistVariableConfigurations.All(hrhvc => hrhvc.SamplingPeriod == internalInfo.HrHistVariableConfigurations[0].SamplingPeriod))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Mismatching configurations. Sampling period are not the same for all variables. Can't update EPLOG configuration");
                return false;
            }

            switch (internalInfo.HrHistVariableConfigurations[0].SamplingPeriod)
            {
                case 900:
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} Sampling period is 900 sec. Using configuration at 900 sec.");
                    //Aggiorno ((FastLoggerConfiguration)sr.CurrentDeviceConfiguration).eplogConfig solo quando lo leggo da device
                    //Questo valore lo ritroverò in anagrafica (nella DTM) la volta successiva e non avrò più bisogno di chiederlo
                    ((FastLoggerConfiguration)sr.CurrentDeviceConfiguration).fastConfig.eplogConfig = EplogConfig.E_PT_900;
                    //Aggiorno anche il camp AUX della anagrafica in memoria. Se il meter dovesse richiamare prima che il nuovo
                    //valore della configurazione sia scritto su DB e le anagrafice vengano ricaricati troverà già il valore 
                    //aggiornato
                    sr.AUX = ((FastLoggerConfiguration)sr.CurrentDeviceConfiguration).GetAuxString();
                    anagrafica.Parameters.parameters.AUX = sr.AUX;
                    return true;

                case 300:
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} Sampling period is 300 sec. Using configuration at 300 sec.");
                    //Aggiorno ((FastLoggerConfiguration)sr.CurrentDeviceConfiguration).eplogConfig solo quando lo leggo da device
                    //Questo valore lo ritroverò in anagrafica (nella DTM) la volta successiva e non avrò più bisogno di chiederlo
                    ((FastLoggerConfiguration)sr.CurrentDeviceConfiguration).fastConfig.eplogConfig = EplogConfig.E_PT_300;
                    //Aggiorno anche il camp AUX della anagrafica in memoria. Se il meter dovesse richiamare prima che il nuovo
                    //valore della configurazione sia scritto su DB e le anagrafice vengano ricaricati troverà già il valore 
                    //aggiornato
                    sr.AUX = ((FastLoggerConfiguration)sr.CurrentDeviceConfiguration).GetAuxString();
                    anagrafica.Parameters.parameters.AUX = sr.AUX;
                    return true;

                default:
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} Sampling period is {internalInfo.HrHistVariableConfigurations[0].SamplingPeriod} sec. Can't update EPLOG configuration.");
                    ((FastLoggerConfiguration)sr.CurrentDeviceConfiguration).fastConfig.eplogConfig = EplogConfig.Unknown;
                    return false;
            }
        }

        #endregion Update configurazione FAST EPLOG


        #region Update configurazione FAST MLOG GLOG

        private bool UpdateFastGlogConfiguration(IStrategyResult sr)
        {
            if (!string.IsNullOrEmpty(anagrafica.Parameters.parameters.AUX))
            {
                FastConfig tmpFastConfig = FastConfig.JsonRead(anagrafica.Parameters.parameters.AUX);
                if (tmpFastConfig != null)
                {
                    if ((tmpFastConfig.eplogConfig == EplogConfig.Unknown) && (tmpFastConfig.glogConfig != GlogConfig.Unknown))
                    {
                        ((FastLoggerConfiguration)sr.CurrentDeviceConfiguration).fastConfig = tmpFastConfig;
                        LoggerManager.Info($"ID {anagrafica.IDTLT} read from anagrafica JSON MLOG/GLOG configuration: {((FastLoggerConfiguration)sr.CurrentDeviceConfiguration).fastConfig}");
                        //Nel campo AUX ho trovato il Json e non deve essere modificato. Non c'è bisogno di salvarlo nuovamente
                        //nel campo AUX della anagrafica in memoria.
                    }
                    else
                    {
                        LoggerManager.Warn($"ID {anagrafica.IDTLT} Error! Found Wrong Json for MLOG/GLOG");
                    }
                }
                else
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} Failure in reading JSON MLOG/GLOG from anagrafica");
                }
            }

            if (((FastLoggerConfiguration)sr.CurrentDeviceConfiguration).fastConfig.glogConfig != GlogConfig.Unknown)
                return true;

            bool gotHrHistConfig = ScanHrHistConfigArea(sr);
            if (gotHrHistConfig)
            {
                //Dentro il metodo updateGlogConfigurationFromDevice aggiorno anche il campo AUX della anagrafica in memoria.
                bool updatedFromDevice = updateGlogConfigurationFromDevice(sr);
                if (updatedFromDevice)
                    LoggerManager.Info($"ID {anagrafica.IDTLT} read from device MLOG/GLOG configuration type {((FastLoggerConfiguration)sr.CurrentDeviceConfiguration).fastConfig.glogConfig}");
                else
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} can't read MLOG/GLOG configuration from anagrafica nor from device. Current configuration type is:{((FastLoggerConfiguration)sr.CurrentDeviceConfiguration).fastConfig.glogConfig}");
                return updatedFromDevice;
            }

            LoggerManager.Info($"ID {anagrafica.IDTLT} can't read MLOG/GLOG configuration from anagrafica nor from device. Current configuration type is:{((FastLoggerConfiguration)sr.CurrentDeviceConfiguration).fastConfig.glogConfig}");
            return false;
        }

        private bool updateGlogConfigurationFromDevice(IStrategyResult sr)
        {
            if (!(sr.InternalInfo is FastLoggerExtraInfo))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Invalid internal info. Can't update MLOG/GLOG configuration");
                return false;
            }

            FastLoggerExtraInfo internalInfo = (FastLoggerExtraInfo)sr.InternalInfo;

            if (internalInfo.NumbOfHrHistoricalConfigVariables == 9)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Using configuration with 9 variables.");
                //Aggiorno ((FastLoggerConfiguration)sr.CurrentDeviceConfiguration).glogConfig solo quando lo leggo da device
                //Questo valore lo ritroverò in anagrafica (nella DTM) la volta successiva e non avrò più bisogno di chiederlo
                ((FastLoggerConfiguration)sr.CurrentDeviceConfiguration).fastConfig.glogConfig = GlogConfig.G_PuPT_300;
                //Aggiorno anche il camp AUX della anagrafica in memoria. Se il meter dovesse richiamare prima che il nuovo
                //valore della configurazione sia scritto su DB e le anagrafice vengano ricaricati troverà già il valore 
                //aggiornato
                sr.AUX = ((FastLoggerConfiguration)sr.CurrentDeviceConfiguration).GetAuxString();
                anagrafica.Parameters.parameters.AUX = sr.AUX;
                return true;
            }

            if (internalInfo.NumbOfHrHistoricalConfigVariables == 10)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Using configuration with 10 variables.");
                //Aggiorno ((FastLoggerConfiguration)sr.CurrentDeviceConfiguration).glogConfig solo quando lo leggo da device
                //Questo valore lo ritroverò in anagrafica (nella DTM) la volta successiva e non avrò più bisogno di chiederlo
                ((FastLoggerConfiguration)sr.CurrentDeviceConfiguration).fastConfig.glogConfig = GlogConfig.G_PuPTQ_300;
                //Aggiorno anche il camp AUX della anagrafica in memoria. Se il meter dovesse richiamare prima che il nuovo
                //valore della configurazione sia scritto su DB e le anagrafice vengano ricaricati troverà già il valore 
                //aggiornato
                sr.AUX = ((FastLoggerConfiguration)sr.CurrentDeviceConfiguration).GetAuxString();
                anagrafica.Parameters.parameters.AUX = sr.AUX;
                return true;
            }

            LoggerManager.Warn($"ID {anagrafica.IDTLT} Invalid number of configuration variables {internalInfo.NumbOfHrHistoricalConfigVariables}. Can't update MLOG/GLOG configuration");
            return false;
        }

        #endregion Update configurazione FAST MLOG GLOG



        #region lettura files storici

        private void ReaHistoryFiles(IStrategyResult sr)
        {
            Dictionary<OutType, HistoricalFileParameters> historicalFiles = null;
            historicalFiles = FastLoggerObjectInfo.GetHistoricalFilesForDevice(deviceType, ((FastLoggerConfiguration)sr.CurrentDeviceConfiguration).fastConfig.eplogConfig, ((FastLoggerConfiguration)sr.CurrentDeviceConfiguration).fastConfig.glogConfig);
            DateTime endDate = DateTime.Now.AddMinutes(-5);

            if (historicalFiles == null)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Can't get historical file address for device {deviceType}");
                //aggiungere qui  un errore nella communicationResult
            }
            else
            {
                try
                {
                    //Lettura dei files storici
                    foreach (KeyValuePair<OutType, HistoricalFileParameters> kvp in historicalFiles)
                    {
                        ReadHistoryFile(sr, kvp.Value, endDate);
                    }
                }
                catch (Exception e)
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} Exception {e.Message} in reading historical files");
                }
                finally
                {
                    CloseHistoryFile();

                    //Nella lettura dei files non ho controllato l'esito delle risposte.
                    //Ripulisco eventuali errori di protocollo che si potrebbero essere verificati.
                    ClearModbusProtocolError();
                }
            }
        }

        private bool ReadHistoryFile(IStrategyResult sr, HistoricalFileParameters fileParams, DateTime endDate)
        {
            //Apro il file storico
            LoggerManager.Info($"ID {anagrafica.IDTLT} Opening history file {fileParams.FileNumber} for {fileParams.FileOutType}");
            if (!fastLoggerProtocol.WriteSingleRegistrObject(FastLoggerObjectID.HistoricalFileOpen, fileParams.FileNumber))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Can't open history file {fileParams.FileNumber} for {fileParams.FileOutType}");
                return false;
            }
            fileOpen = true;

            //Leggo l'header del file storico
            FastLoggerAnswer headerAnswer = fastLoggerProtocol.ReadObject(FastLoggerObjectID.HistoricalFileHeader);
            if (headerAnswer == null)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Can't get header of history file {fileParams.FileNumber} for {fileParams.FileOutType}");
                return false;
            }



            HistoricalFileHeader historicalFileHeader = FastLoggerDataManager.GetHistoricalFileHeader(headerAnswer);
            if (historicalFileHeader == null)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Can't get header of history file {fileParams.FileNumber} for {fileParams.FileOutType}");
                return false;
            }

            LoggerManager.Info($"ID {anagrafica.IDTLT} Got file header for file {fileParams.FileNumber} for {fileParams.FileOutType} {historicalFileHeader}");


            DateTime lowerLimit = new DateTime(2020, 1, 1);
            DateTime upperLimit = DateTime.Now.AddYears(1);
            if ((historicalFileHeader.lastSampleTimeStamp < lowerLimit) || (historicalFileHeader.lastSampleTimeStamp > upperLimit))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Invalid time stamp {historicalFileHeader.lastSampleTimeStamp} for last sample of history file {fileParams.FileNumber} for {fileParams.FileOutType}");
                return false;
            }

            //Calcolo gli indirizzi di inizio lettura e di fine lettura sulla base delle date dei campioni che devo leggere
            //Sulla traceMeasure ho il timestamp dell'ultimo campione letto
            //dall'header ricavo il timestamp dell'ultimo campione inserito
            //La dimensione del buffer la ricavo dal file excel insieme al numero di file da aprire

            DateTime startDate = GetTimestampToBeginLogRequest(fileParams.FileOutType);

            //In un test c'era la data del server sbagliata, per cui EndDate era antecedente a StartDate.
            //Non dovrebbe capitare mai, ma se capita fermo tutto e restituisco false.
            if (startDate > endDate)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Error in time limits for log reading: start date {startDate} is higher then end date {endDate}.");
                return false;
            }

            //Se endDate e startDate coincidono non faccio niente e restituisco true.
            if (startDate == endDate)
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} Time limits for log reading: start date and end date are the same: {startDate}. No sample will be read");
                return true;
            }

            //I timestamp dei campioni nel file sono la trasformazione in DateTime dello Unixtime che viene dall'apparato.
            //Pertanto sono espressi in UTC, per poter confrontare le date di inizio e fine dell'intervallo di richiesta
            //con i timestamp dei campioni devo convertire tali date da timezone locale ad UTC. Ma la Timezone del device è 
            //Stata impostata in UTC, pertanto converto le date di inizio e fine dell'intervallo di lettura da timeZone locale
            //a TimeZone del device.
            LoggerManager.Info($"ID {anagrafica.IDTLT} Before convertion to Device TimeZone (UTC): startDate: {startDate} endDate: {endDate}");
            startDate = ((FastLoggerDataManager)BaseDataMan).ConvertRemoteToDeviceTime(startDate);
            endDate = ((FastLoggerDataManager)BaseDataMan).ConvertRemoteToDeviceTime(endDate);
            LoggerManager.Info($"ID {anagrafica.IDTLT} After convertion Device TimeZone (UTC): startDate: {startDate} endDate: {endDate}");

            //Creo un oggetto di utilità per gestire il file
            HistoricalFileUtils historicalFileUtils = new HistoricalFileUtils(fileParams, historicalFileHeader);

            //calcolo il timestamp del campione più vecchio
            //Il timestamp del campione più vecchio è dato dal timestamp del campione più recente a cui sottraggo 
            //(N-1) * T dove N è la campacità del file in campioni e T è l'intervallo di campionamento
            int minutes = (int)((fileParams.FileRecordsCapacity - 1) * fileParams.SampleInterval);
            TimeSpan ts = new TimeSpan(0, minutes, 0);

            //lastSampleTimeStamp è espressa in UTC, ne deriva che anche oldestSampleTimeStamp è espressa in UTC.
            DateTime oldestSampleTimeStamp = historicalFileHeader.lastSampleTimeStamp - ts;

            //oldestSampleTimeStamp è espressa in UTC, quindi per fare correttamente il confronto, anche startDate deve essere espressa un UTC.
            if (startDate < oldestSampleTimeStamp)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Window start date {startDate} is too old. New start date is {oldestSampleTimeStamp}");
                startDate = oldestSampleTimeStamp; //Il timestamp del campione piu vecchio.
            }

            //lastSampleTimeStamp è espressa in UTC, quindi per fare correttamente il confronto, anche endDate deve essere espressa un UTC.
            if (endDate > historicalFileHeader.lastSampleTimeStamp)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Window end date {endDate} is too recent. New end date is {historicalFileHeader.lastSampleTimeStamp}");
                endDate = historicalFileHeader.lastSampleTimeStamp; //L'istante di chiusura del campione piu recente. Così lo chiedo.
            }

            if (startDate == endDate)
                return true;

            LoggerManager.Info($"ID {anagrafica.IDTLT} Reading history file {fileParams.FileNumber} for {fileParams.FileOutType} from {startDate} to {endDate}");

            //StartDate ed EndDate devono essere in UTC
            return ReadFileRecords(sr, startDate, endDate, historicalFileUtils);
        }

        /// <summary>
        /// Legge i record di un file che hanno istanti di chiusura compresi tra due date. Dal momenti che nei files
        /// il timestamp dei dati è espresso in UTC, anche le date di inizio e fine intervallo devono essere espresse in UTC.
        /// </summary>
        /// <param name="sr">La strategyResult in cui inserire i dati</param>
        /// <param name="startDate">La data di inizio dell'intervallo di lettura</param>
        /// <param name="endDate">La data di fine dell'intervallo di lettura</param>
        /// <param name="historicalFileUtils">Informazioni sul file che si sta leggendo</param>
        /// <returns>Restituisce un booleano che indica se la lettura è andata a buon fine</returns>
        /// <remarks>Dal momenti che nei files il timestamp dei dati è espresso in UTC, anche le date di 
        /// inizio e fine intervallo devono essere espresse in UTC.</remarks>
        private bool ReadFileRecords(IStrategyResult sr, DateTime startDate, DateTime endDate, HistoricalFileUtils historicalFileUtils)
        {
            //StartDate ed EndDate devono essere in UTC
            ushort startAddr = historicalFileUtils.DateTimeToAddr(startDate, true);
            ushort endAddr = historicalFileUtils.DateTimeToAddr(endDate, false);

            //Attenzione se usassi endAddr come estremo dell'intervallo leggerei tutti i campioni che hanno indirizzo inferiore ad endAddr
            //ma non leggerei il campione che ha indirizzo endAddr che, per come ho fatto i conti fino ad ora, deve essere incluso.
            endAddr += historicalFileUtils.fileParams.RecordSize;

            if (startAddr < endAddr)
                return ReadFileRecords(sr, startAddr, endAddr, historicalFileUtils);

            ushort maxAddr = historicalFileUtils.GetMaxAddr();
            LoggerManager.Info($"ID {anagrafica.IDTLT} Reading history file {historicalFileUtils.fileParams.FileNumber} for {historicalFileUtils.fileParams.FileOutType} split in two intervals: [{startAddr},{maxAddr}) and [6,{endAddr})");

            bool firstIntervalRead = ReadFileRecords(sr, startAddr, maxAddr, historicalFileUtils);
            bool secondIntervalRead = ReadFileRecords(sr, 6, endAddr, historicalFileUtils);

            return firstIntervalRead && secondIntervalRead;
        }


        /// <summary>
        /// Legge i registri da startAddr a endAddr. Pertanto il campione che ha inizio all'indirizzo endAddr 
        /// non viene incluso nella lettura.
        /// </summary>
        /// <param name="startAddr">Indirizzo del primo registro letto</param>
        /// <param name="endAddr">Indirizzo del primo registro non letto</param>
        /// <param name="startRegister">Registro di partenza della lettura</param>
        /// <param name="historicalFileUtils">Oggetto contenente le informazioni sul file da leggere</param>
        /// <param name="iMsTimeOut">Timeout (ms) di attesa prima del fallimento</param>
        /// <returns>Un booleano che indica il buon fine della lettura</returns>
        /// <remarks>Il campione che ha inizio all'indirizzo endAddr non viene incluso nella lettura.</remarks>
        private bool ReadFileRecords(IStrategyResult sr, ushort startAddr, ushort endAddr, HistoricalFileUtils historicalFileUtils)
        {
            ushort startWindow = startAddr;
            ushort registries = 0;
            //Non mi fermo mai. Se ho errori di estrazione o di lettura vado comunque avanti 
            string outTypeString = historicalFileUtils.fileParams.FileOutType == OutType.None ? "Alarm" : historicalFileUtils.fileParams.FileOutType.ToString();
            LoggerManager.Info($"ID {anagrafica.IDTLT} Reading history file {historicalFileUtils.fileParams.FileNumber} for {outTypeString} from address {startAddr} to address {endAddr}");

            bool stopReading = false;
            while ((startWindow < endAddr) && (!stopReading))
            {
                try
                {
                    registries = (ushort)(endAddr - startWindow);
                    registries = (ushort)Math.Min((int)registries, FastLoggerSocketProtocol.MAX_NUM_REG_PER_BLOCK);
                    LoggerManager.Info($"ID {anagrafica.IDTLT} Reading from address {startWindow} for {registries} registries in history file {historicalFileUtils.fileParams.FileNumber} for {outTypeString}");
                    if (registries % historicalFileUtils.fileParams.RecordSize != 0)
                        LoggerManager.Warn($"ID {anagrafica.IDTLT} Reading {registries} registries that don't contain an integer number of records. Record size in file {historicalFileUtils.fileParams.FileNumber} is {historicalFileUtils.fileParams.RecordSize}");

                    byte[] answer = fastLoggerProtocol.ReadHoldingRegisters(startWindow, registries);
                    if (answer == null)
                    {
                        LoggerManager.Warn($"ID {anagrafica.IDTLT} Error in reading {registries} registries from address {startWindow} in file {historicalFileUtils.fileParams.FileNumber}");
                    }
                    else
                    {
                        //Estrazione del blocco. Se ci sono errori emetto una stampa di log 
                        if (!((FastLoggerDataManager)BaseDataMan).ExtractFileWindow(sr, answer, startWindow, registries, historicalFileUtils, ref stopReading))
                            LoggerManager.Warn($"ID {anagrafica.IDTLT} Error in extracting {registries} from address {startWindow} in file {historicalFileUtils.fileParams.FileNumber}");
                    }

                    startWindow = (ushort)(startWindow + registries);
                }
                catch (Exception e)
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} Exception in reading {registries} from address {startWindow} in file {historicalFileUtils.fileParams.FileNumber} {e.Message}");
                    //return false;
                }
            }
            return true;
        }

        private DateTime GetTimestampToBeginLogRequest(OutType physicalQuantity)
        {
            OutType physicalQuantityToSearch = smartGridExtraction ? FastLoggerDataManager.GetOutTypeForSingleSample(deviceType, physicalQuantity) : physicalQuantity;

            DateTime DataInizioLog = anagrafica.Parameters.GetLastTimestampReadFromLog(physicalQuantityToSearch);

            if (DataInizioLog < anagrafica.DTI)
                return anagrafica.DTI;

            return DataInizioLog;
        }

        private bool CloseHistoryFile()
        {
            if (!fileOpen)
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} All files are closed");
                return true;
            }

            LoggerManager.Info($"ID {anagrafica.IDTLT} Closing history file");
            if (!fastLoggerProtocol.WriteSingleRegistrObject(FastLoggerObjectID.HistoricalFileOpen, 0x0000))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Can't close history file");
                return false;
            }

            fileOpen = false;
            return true;
        }

        #endregion lettura files storici

        #region lettura strorico degli allarmi
        private void ReadAlarmsHistoryFile(IStrategyResult sr)
        {
            HistoricalFileParameters fileParams = null;
            fileParams = FastLoggerObjectInfo.GetAlarmsFileParametersForEplogAndGlog();

            if (fileParams == null)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Can't get historical alarm file address for device {deviceType}");
                //aggiungere qui  un errore nella communicationResult
            }
            else
            {
                try
                {
                    ReadAlarmsFile(sr, fileParams);
                }
                catch (Exception e)
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} Exception {e.Message} in reading historical alarm file");
                }
                finally
                {
                    CloseHistoryFile();

                    //Nella lettura dei files non ho controllato l'esito delle risposte.
                    //Ripulisco eventuali errori di protocollo che si potrebbero essere verificati.
                    ClearModbusProtocolError();
                }
            }
        }

        private bool ReadAlarmsFile(IStrategyResult sr, HistoricalFileParameters fileParams)
        {
            //Apro il file storico
            LoggerManager.Info($"ID {anagrafica.IDTLT} Opening Alarms history file {fileParams.FileNumber}");
            if (!fastLoggerProtocol.WriteSingleRegistrObject(FastLoggerObjectID.HistoricalFileOpen, fileParams.FileNumber))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Can't open Alarms history file {fileParams.FileNumber}");
                return false;
            }
            fileOpen = true;

            //Leggo l'header del file storico
            FastLoggerAnswer headerAnswer = fastLoggerProtocol.ReadObject(FastLoggerObjectID.HistoricalFileHeader);
            if (headerAnswer == null)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Can't get header of Alarms history file {fileParams.FileNumber}");
                return false;
            }


            HistoricalFileHeader historicalFileHeader = FastLoggerDataManager.GetHistoricalFileHeader(headerAnswer);
            if (historicalFileHeader == null)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Can't get header of Alarms history file {fileParams.FileNumber}");
                return false;
            }

            LoggerManager.Info($"ID {anagrafica.IDTLT} Got file header for Alarms history file {fileParams.FileNumber} {historicalFileHeader}");

            if ((historicalFileHeader.olderSampleIndex == 0) || (historicalFileHeader.lastSampleTimeStamp.Year == 1970))
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} Empty Alarms header file. Skip asking for alarms");
                return true;
            }

            //Per adesso leggo tutto il file. Vedi poi se riesci a raffinare.
            ushort startAddr = 6;
            ushort maxAddr = (ushort)(fileParams.FileRecordsCapacity * fileParams.RecordSize + 6);

            HistoricalFileUtils historicalFileUtils = new HistoricalFileUtils(fileParams, historicalFileHeader);
            bool firstIntervalRead = ReadFileRecords(sr, startAddr, maxAddr, historicalFileUtils);
            return firstIntervalRead;
        }
        #endregion lettura strorico degli allarmi

        #region clock management

        //Nella email di Giorgio Bresciani del martedì 04/05/2021 14:09
        //Si dice che la versione giusta è con 4 registri e l'ultimo registro deve contenere 
        //0x0100 per indicare che l'ora è rimessa dal centro
        public bool SetClock(DateTime deviceNow)
        {
            byte[] clockBuffer = new byte[8];
            //Secondo l'esempio riportato in documentazione questo è l'ordine:
            //0-mese 1-anno 2-ora 3-giorno 4-secondi 5-minuti
            clockBuffer[0] = (byte)deviceNow.Month;
            clockBuffer[1] = (byte)(deviceNow.Year - 2000);
            clockBuffer[2] = (byte)deviceNow.Hour;
            clockBuffer[3] = (byte)deviceNow.Day;
            clockBuffer[4] = (byte)deviceNow.Second;
            clockBuffer[5] = (byte)deviceNow.Minute;
            clockBuffer[6] = 0x01;
            clockBuffer[7] = 0x00;

            bool written = fastLoggerProtocol.WriteObject(FastLoggerObjectID.SetClock, clockBuffer);
            if (!written)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Clock not set");
            }
            return written;
        }

        //Provata su EPLOG non funziona. L'apparato risponde con tre registri ad 0xFFFF
        public bool ReadClock(out DateTime currentDeviceClock)
        {
            currentDeviceClock = DateTime.MinValue;
            FastLoggerAnswer clockAnswer = fastLoggerProtocol.ReadObject(FastLoggerObjectID.GetClock);
            if (clockAnswer == null)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Can't get clock");
                return false;
            }

            currentDeviceClock = FastLoggerDataManager.GetClock(clockAnswer);
            LoggerManager.Info($"ID {anagrafica.IDTLT} Current clock on device: {currentDeviceClock}");
            return currentDeviceClock != DateTime.MinValue;
        }

        private void UpdateClock(IStrategyResult sr)
        {

            //Area diagnostica ------|                             |--------------------
            //AREA SET CLOCK -------------------|       |----------|                    
            //-----------------------|----------|---|---|----------|--------------------> time difference
            //                    -upper     -lower 0  lower     upper

            DateTime currentDeviceClock = DateTime.MinValue;
            bool read = ReadClock(out currentDeviceClock);

            if (!read)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Error in reading clock: can't update clock on device");
                return;
            }

            LoggerManager.Debug($"ID {anagrafica.IDTLT} Current clock on device is: {currentDeviceClock}");

            DateTime deviceNow = ((FastLoggerDataManager)BaseDataMan).BaseTime.ConvertLocalToDeviceTime(DateTime.Now);
            LoggerManager.Debug($"ID {anagrafica.IDTLT} Current time translated to device time is: {deviceNow}");


            TimeSpan tsDifference = currentDeviceClock.Subtract(deviceNow);
            LoggerManager.Debug($"ID {anagrafica.IDTLT} time difference (devTime - now Translated To DevTime) is: {tsDifference.TotalSeconds}");

            //Verifico se devo aggiornare la diagnostica
            //Se la differenza è al di fuori dell'intervallo delle due ore inserisco l'informazione in diagnostica
            if ((tsDifference < -TimeLimitToSkipSetClock.Upper) || (tsDifference > TimeLimitToSkipSetClock.Upper))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Time difference is very high. Adding in diagnostic");
                sr.DiagnosticInformation.Add(MeterDiag.Disallineamento_clock);
            }


            //Se la differenza è entro il minuto non faccio la sincronizzazione
            if ((tsDifference >= -TimeLimitToSkipSetClock.Lower) && (tsDifference <= TimeLimitToSkipSetClock.Lower))
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} Time difference is low. No need to set clock");
                return;
            }


            //Se la diffenerza è positiva (il clock del meter va avanti, ossia segna un'ora nel futuro) ed al di sopra
            //del limite superiore non devo fare la sincronizzazione 
            if (tsDifference > TimeLimitToSkipSetClock.Upper)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Time difference is positive and very high. Don't update clock on device");
                return;
            }

            //In tutti gli altri casi faccio il set del clock
            SetClock(deviceNow);
        }

        #endregion clock management

        #region device type
        private FastDeviceType ReadDeviceType()
        {
            FastDeviceType retVal = FastDeviceType.UNKNOWN;
            FastLoggerAnswer answer = fastLoggerProtocol.ReadObject(FastLoggerObjectID.DeviceType);
            if (answer == null)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Can't get deviceType");
                return retVal;
            }

            retVal = FastLoggerDataManager.GetDeviceType(answer);
            LoggerManager.Info($"ID {anagrafica.IDTLT} Device type is: {retVal}");
            return retVal;
        }
        #endregion device type

        #region store objects (lettura ed estrazione)
        private bool StoreLogicalObject(IStrategyResult sr, FastLoggerObjectID objectId)
        {
            try
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} Reading {objectId}");
                FastLoggerAnswer answer = fastLoggerProtocol.ReadObject(objectId);

                bool stored = ((FastLoggerDataManager)BaseDataMan).EstraiDati(answer, sr);
                if (!stored)
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} Error in extracting {objectId}");
                return stored;
            }
            catch (Exception e)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Error {e.Message} in reading {objectId}");
            }
            return false;
        }

        private bool StoreLogicalObject(IStrategyResult sr, FastLoggerLogicalObject logicalObject)
        {
            try
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} Reading variable logical object {logicalObject.objectId} for length {logicalObject.fieldRegisterLength}");
                FastLoggerAnswer answer = fastLoggerProtocol.ReadObject(logicalObject);

                bool stored = ((FastLoggerDataManager)BaseDataMan).EstraiDati(answer, sr);
                if (!stored)
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} Error in extracting variable logical object {logicalObject.objectId} for length {logicalObject.fieldRegisterLength}");
                return stored;
            }
            catch (Exception e)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Error {e.Message} in reading variable logical object {logicalObject.objectId} for length {logicalObject.fieldRegisterLength}");
            }
            return false;
        }
        #endregion store objects (lettura ed estrazione)

        #region lettura eventi
        private void ReadEvents(IStrategyResult sr)
        {
            StoreLogicalObject(sr, FastLoggerObjectID.EventBuffer);
        }
        #endregion lettura eventi

        #region lettura e scrittura delle aree di configurazione
        //private bool readConfigArea(StrategyResult sr, ConfigAreaId configAreaId, FastLoggerObjectID configAreaObjectId)
        //{
        //    LoggerManager.Info($"ID {anagrafica.IDTLT} Opening config area {configAreaId} ({(ushort)configAreaId})");

        //    byte[] areaIdBuffer = BitConverter.GetBytes((ushort)configAreaId);
        //    if (!fastLoggerProtocol.writeObject(FastLoggerObjectID.ConfigAreaOpen, areaIdBuffer))
        //    {
        //        LoggerManager.Warn($"ID {anagrafica.IDTLT} Can't open config area {configAreaId} ({(ushort)configAreaId})");
        //        return false;
        //    }

        //    return storeLogicalObject(sr, configAreaObjectId);
        //}

        //private bool writeConfigArea(ConfigAreaId configAreaId, FastLoggerObjectID configAreaObjectId, byte[] buffer)
        //{
        //    LoggerManager.Info($"ID {anagrafica.IDTLT} Opening config area {configAreaId} ({(ushort)configAreaId})");

        //    byte[] areaIdBuffer = BitConverter.GetBytes((ushort)configAreaId);
        //    if (!fastLoggerProtocol.writeObject(FastLoggerObjectID.ConfigAreaOpen, areaIdBuffer))
        //    {
        //        LoggerManager.Warn($"ID {anagrafica.IDTLT} Can't open config area {configAreaId} ({(ushort)configAreaId})");
        //        return false;
        //    }

        //    return fastLoggerProtocol.writeObject(configAreaObjectId, buffer);
        //}

        private bool ScanHrHistConfigArea(IStrategyResult sr)
        {
            ConfigAreaId configAreaId = ConfigAreaId.HRHIST;
            FastLoggerObjectID configAreaObjectId = FastLoggerObjectID.HrHistConfigArea;
            try
            {
                if (!OpenConfigArea(configAreaId))
                    return false;

                //Scelgo il numero iniziale di registri da leggere sulla base del tipo di apparato
                //Se è un EPLOG di default ci sono due variabili, quindi leggo 1 + 2*11 = 23 registri
                //Se è in MLOGPLUS di default ci sono nove variabili, ma ce ne potrebbero essere 10,
                //perchè alcuni MLOGPLUS possono avere il quantometro, quindi leggo 10 variabili,
                //ossia 1 + 10*11 = 111 registri.
                ushort numbOfConfigVariablesToRead = 2;
                if (deviceType == FastDeviceType.GLOG)
                    numbOfConfigVariablesToRead = 10;


                //Attenzione!!! In realtà la lunghezza della configurazione potrebbe dipendere dal tipo di variabile.
                //Ho visto che per le variabili di tipo 1, 2, 3 e 254 sono presenti anche i campi
                // * HRHIST+8 DWORD: Periodo della misura (StoricoHF)
                // * HRHIST+10 DWORD: Indirizzo S.M con il valore corrente...
                ushort numbOfRegistries = (ushort)(1 + numbOfConfigVariablesToRead * FastLoggerObjectInfo.HRHIST_SINGLE_VAR_MAX_CONF_LEN);
                FastLoggerLogicalObject memoryObject = FastLoggerObjectInfo.GetVariableLengthLogicalObject(configAreaObjectId, numbOfRegistries);
                if (memoryObject == null)
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} Can't read config area {configAreaId} ({(ushort)configAreaId})");
                    //closeConfigArea(configAreaId);  spostato nel finally
                    return false;
                }

                bool stored = StoreLogicalObject(sr, memoryObject);
                if (!stored)
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} Can't read config area {configAreaId} ({(ushort)configAreaId})");
                    //closeConfigArea(configAreaId);  spostato nel finally
                    return false;
                }

                //Adesso so quante variabili sono effettivamente presenti in configurazione.
                //Posso sapere se ho già letto tutti i registri necessari o se devo fare delle letture aggiuntive.
                FastLoggerExtraInfo internalInfo = ((FastLoggerExtraInfo)sr.InternalInfo);

                //Aggiorno il numero di variabili con quello letto dal device
                ushort numbOfConfigVariables = internalInfo.NumbOfHrHistoricalConfigVariables;
                LoggerManager.Debug($"ID {anagrafica.IDTLT} Numb of variables in HRHIST: {numbOfConfigVariables}");

                if (numbOfConfigVariables == 0)
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} No historical variable configured on device");
                    //closeConfigArea(configAreaId);  spostato nel finally
                    return false;
                }

                //Ho già letto le configurazioni delle prime N variabili.
                //Se sono più di N leggo le configurazioni mancanti.
                //Per semplicità rileggo tutto.
                //Attenzione!!! In realtà la lunghezza della configurazione potrebbe dipendere dal tipo di variabile.
                //Ho visto che per le variabili di tipo 1, 2, 3 e 254 sono presenti anche i campi
                // * HRHIST+8 DWORD: Periodo della misura (StoricoHF)
                // * HRHIST+10 DWORD: Indirizzo S.M con il valore corrente...
                if (numbOfConfigVariables > numbOfConfigVariablesToRead)
                {
                    numbOfRegistries = (ushort)(1 + numbOfConfigVariables * FastLoggerObjectInfo.HRHIST_SINGLE_VAR_MAX_CONF_LEN);
                    memoryObject = FastLoggerObjectInfo.GetVariableLengthLogicalObject(configAreaObjectId, numbOfRegistries);
                    if (memoryObject == null)
                    {
                        LoggerManager.Warn($"ID {anagrafica.IDTLT} Can't read config area {configAreaId} ({(ushort)configAreaId})");
                        //closeConfigArea(configAreaId);  spostato nel finally
                        return false;
                    }

                    stored = StoreLogicalObject(sr, memoryObject);
                    if (!stored)
                    {
                        LoggerManager.Warn($"ID {anagrafica.IDTLT} Can't read config area {configAreaId} ({(ushort)configAreaId})");
                        //closeConfigArea(configAreaId);  spostato nel finally
                        return false;
                    }
                }



                for (int i = 0; i < numbOfConfigVariables; i++)
                {
                    LoggerManager.Info($"\nID {anagrafica.IDTLT} Variable config[{i}] \n{internalInfo.HrHistVariableConfigurations[i]}");
                }
            }
            catch (Exception e)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Exception while scanning HRHIST config area: {e}");
            }
            finally
            {
                CloseConfigArea(configAreaId);
            }
            return true;
        }

        private bool OpenConfigArea(ConfigAreaId configAreaId)
        {
            LoggerManager.Info($"ID {anagrafica.IDTLT} Opening config area {configAreaId} ({(ushort)configAreaId})");

            byte[] areaIdBuffer = BitConverter.GetBytes((ushort)configAreaId);
            if (!fastLoggerProtocol.WriteObject(FastLoggerObjectID.ConfigAreaOpen, areaIdBuffer))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Can't open config area {configAreaId} ({(ushort)configAreaId})");
                return false;
            }

            return true;
        }

        private bool CloseConfigArea(ConfigAreaId configAreaId)
        {
            //Ho fatto tutte le letture: chiudo la configurazione
            LoggerManager.Info($"ID {anagrafica.IDTLT} Closing config area {configAreaId} ({(ushort)configAreaId})");
            byte[] areaIdBuffer = BitConverter.GetBytes((ushort)0);
            if (!fastLoggerProtocol.WriteObject(FastLoggerObjectID.ConfigAreaOpen, areaIdBuffer))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Can't close config area {configAreaId} ({(ushort)configAreaId})");
                return false;
            }
            return true;
        }
        #endregion lettura e scrittura delle aree di configurazione

        #region esecuzione offline

        public override void OffLineExecute(IStrategyResult sr)
        {
            //Questo chiama il post process in cui vengono riempite tutte le CTV
            base.OffLineExecute(sr);

            //Raggruppo i SingleSamples per Outtype e, per ciascun Outtype rimuovo
            //tutti i SingleSamples con data antecedente all'ultima data conosciuta 
            StrategyHelper.RemoveAlreadyKnownSamples(anagrafica, sr);

            //Aggiorno il dizionario delle TmLastTime della anagrafica in cache con le date dei SingleSamples rimasti
            StrategyHelper.UpdateTmLastTimeWithSamples(anagrafica, sr, true);

            StrategyHelper.RemoveAlreadyKnownEvents(anagrafica.Parameters.parameters, sr.Events, LogSource.standard, LogSource.metrological_alarm);

            StrategyHelper.UpdateDinChangeCodeve(anagrafica, sr);

            Codeves codeves = new Codeves(anagrafica.Parameters.parameters);
            codeves.UpdateAnagrafica(sr.Events, sr.DinStatusInfos);
        }

        #endregion esecuzione offline


        public override void Terminate()
        {
            fastLoggerProtocol.EndSession(true);
        }

        public override void End()
        {
            fastLoggerProtocol.EndSession(true);
        }

        #region comandi
        protected bool SendCommands(IStrategyResult sr)
        {
            if (fastLoggerProtocol.EsitoComunicazione != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - Send commands phase skipped for {fastLoggerProtocol.EsitoComunicazione}");
                return false;
            }

            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - Send commands phase skipped for {executeResult}");
                return false;
            }

            bool bAllDone = false;
            bAllDone = true;
            try
            {
                List<TicketStrategyCommandsCouple> commandsGroups = TicketStrategyCommandsCouple.GroupByTickets(commands); //Mantiene l'ordine dei comandi? Per alcune scitture l'ultimo comando deve essere quello di esecuzione
                foreach (TicketStrategyCommandsCouple commandsGroup in commandsGroups)
                {
                    LoggerManager.Debug($"ID {sr.IDTLT} - Gruppo di comandi con ticket {commandsGroup.Ticket}");

                    MeterCommandResult mcr = new MeterCommandResult();
                    mcr.DataExe = DateTime.Now;
                    mcr.DataExe = ((FastLoggerDataManager)BaseDataMan).BaseTime.ConvertUTCToRemoteTime(DateTime.UtcNow);

                    mcr.Ticket = commandsGroup.Ticket;
                    mcr.Esito = StatoComando.Ok;

                    foreach (StrategyCommand sc in commandsGroup.Commands)
                    {
                        if (!SendSingleCommand(sr, sc))
                        {
                            executeResult = ((ModbusProtocol)baseProtocol).EsitoComunicazione;
                            mcr.Esito = executeResult == MeterCommunicationResult.NOK_HostNotResponding ? StatoComando.Timeout : StatoComando.Ko;
                            break;
                        }
                    }

                    //Dopo aver modificato l'area di memoria della configurazione  
                    //devo fare la commit in modo che l'apparato attui e modifiche
                    //Faccio la commit solo se i comandi sono andati a buon fine. 
                    if ((mcr.Esito == StatoComando.Ok) && (executeResult == MeterCommunicationResult.OK_OK))
                    {
                        if (!CommitOnDevice())
                        {
                            executeResult = ((ModbusProtocol)baseProtocol).EsitoComunicazione;
                            mcr.Esito = executeResult == MeterCommunicationResult.NOK_HostNotResponding ? StatoComando.Timeout : StatoComando.Ko;
                        }
                    }

                    sr.CommandResults.Add(mcr);
                    //Se fallisce anche un solo comando fallisce tutta la sessione
                    if (mcr.Esito == StatoComando.Ok)
                    {
                        LoggerManager.Debug($"ID {sr.IDTLT} - Commit all...");
                    }
                    else
                    {
                        bAllDone = false;
                        LoggerManager.Warn($"ID {sr.IDTLT} - Reject all...");
                    }
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {sr.IDTLT} - Exception executing SAC commands: {ex.Message}");
            }
            if (sr.CommandResults.Count > 0) //if (commit)
                availableCommands.SetResult(sr.CommandResults);
            return bAllDone;
        }


        private bool SendSingleCommand(IStrategyResult sr, StrategyCommand stratComm)
        {
            MdmCommand commandCode;
            if (!Enum.TryParse(stratComm.Key, out commandCode))
            {
                LoggerManager.Warn($"ID {sr.IDTLT} Invalid command name {stratComm.Key}");
                return false;
            }
            try
            {
                string[] values = stratComm.Value.Split(';');

                switch (commandCode)
                {
                    case MdmCommand.RIFTEL10:
                    case MdmCommand.RIFTEL20:
                    case MdmCommand.RIFTEL30:
                    case MdmCommand.RIFTEL40:
                    case MdmCommand.RIFTEL50:
                        return ExecuteRiftel(sr, commandCode, values);

                    case MdmCommand.GPRSAPN:
                        return ExecuteApnCmd(sr, commandCode, values);

                    case MdmCommand.AUTOCONNECT:
                        return ExecuteAutoconnectCmd(sr, stratComm.Value);
                }
            }
            catch (Exception e)
            {
                LoggerManager.Warn($"Error in processing command {stratComm.Ticket} ({stratComm.Key}) Error: {e.Message}");
                return false;
            }
            return true;
        }

        #region Comandi RIFTEL

        //private bool ExecuteRiftel(StrategyResult sr, MdmCommand commandCode, string[] values)
        //{
        //    if ((values.Length != 3) && (values.Length != 2))
        //    {
        //        LoggerManager.Warn($"ID {anagrafica.IDTLT} Wrong number of arguments {values.Length}");
        //        return false;
        //    }

        //    RiftelParameters riftelParams = null;
        //    string type = values[0].ToUpper();

        //    if ((type != "GPRS") && (type != "SMS"))
        //    {
        //        LoggerManager.Warn($"ID {anagrafica.IDTLT} Invalid address type {type}");
        //        return false;
        //    }

        //    //Attenzione: fino a che non avremo capito bene cosa fa il FAST quando invia un SMS
        //    //Ne impedisco la configurazione
        //    if (type == "SMS")
        //    {
        //        LoggerManager.Warn($"ID {anagrafica.IDTLT} Invalid address type {type}");
        //        return false;
        //    }

        //    if (((type == "GPRS") && (values.Length != 3)) || ((type == "SMS") && (values.Length != 2)))
        //    {
        //        LoggerManager.Warn($"ID {anagrafica.IDTLT} Wrong number of arguments {values.Length} for address type {type}");
        //        return false;
        //    }

        //    riftelParams = GetRiftelParams(commandCode, values);
        //    return ExecuteRiftel(sr, riftelParams);
        //}

        //private RiftelParameters GetRiftelParams(MdmCommand commandCode, string[] values)
        //{
        //    RiftelParameters retVal = null;

        //    string type = values[0].ToUpper();
        //    if (type == "GPRS")
        //    {
        //        retVal = new RiftelParameters();
        //        string strIPAddr = values[1];
        //        IPAddress ipAddress;
        //        if (!IPAddress.TryParse(strIPAddr, out ipAddress))
        //        {
        //            LoggerManager.Warn($"ID {anagrafica.IDTLT} Invalid IP address {strIPAddr}");
        //            return null;
        //        }

        //        string strPort = values[2];
        //        ushort port;
        //        if (!UInt16.TryParse(values[2], out port))
        //        {
        //            LoggerManager.Warn($"ID {anagrafica.IDTLT} Invalid port {strPort}");
        //            return null;
        //        }

        //        retVal.commandCode = commandCode;
        //        retVal.addressType = type;
        //        retVal.ipAddress = ipAddress;
        //        retVal.port = port;
        //        retVal.telNum = string.Empty;
        //        //return retVal;
        //    }
        //    else if (type == "SMS")
        //    {
        //        retVal = new RiftelParameters();
        //        retVal.commandCode = commandCode;
        //        retVal.addressType = type;
        //        retVal.ipAddress = null;
        //        retVal.port = 0;
        //        retVal.telNum = values[1];
        //    }
        //    else
        //    {
        //        LoggerManager.Warn($"ID {anagrafica.IDTLT} Wrong address type {type.ToUpper()}");
        //    }

        //    return retVal;
        //}

        private bool ExecuteRiftel(IStrategyResult sr, MdmCommand commandCode, string[] values)
        {
            if (!CommonCommandsDecoder.CheckRiftel(anagrafica.IDTLT, values))
                return false;

            RiftelParameters riftelParams = CommonCommandsDecoder.GetRiftelParams(anagrafica.IDTLT, commandCode, values);

            //Attenzione: fino a che non avremo capito bene cosa fa il FAST quando invia un SMS
            //Ne impedisco la configurazione
            if (riftelParams.addressType == "SMS")
                return false;

            return ExecuteRiftel(sr, riftelParams);
        }

        private bool ExecuteRiftel(IStrategyResult sr, RiftelParameters riftelParams)
        {
            if ((riftelParams.addressType != "GPRS") && (riftelParams.addressType != "SMS"))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Invalid address type {riftelParams.addressType}");
                return false;
            }

            ConfigAreaId configAreaId = ConfigAreaId.HRCOMM;
            try
            {
                if (!OpenConfigArea(configAreaId))
                    return false;

                bool ok = StoreLogicalObject(sr, FastLoggerObjectID.HrCommRiftelTable);
                if (!ok)
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} Can't read addresses table");
                    //closeConfigArea(configAreaId);  spostato nel finally
                    return false;
                }

                if (((FastLoggerExtraInfo)sr.InternalInfo).HrCommRiftelTable == null)
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} Can't read adresses table");
                    //closeConfigArea(configAreaId);  spostato nel finally
                    return false;
                }

                byte addressTableType = ((FastLoggerExtraInfo)sr.InternalInfo).HrCommRiftelTable[0];
                if ((addressTableType != 2) && (addressTableType != 3))
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} Addresses table type {addressTableType} not managed yet");
                    //closeConfigArea(configAreaId);  spostato nel finally
                    return false;
                }

                LoggerManager.Info($"ID {anagrafica.IDTLT}: Addr table before change:\n {StringByteHelper.ByteArrayToString(((FastLoggerExtraInfo)sr.InternalInfo).HrCommRiftelTable)}");

                if (!ChangeAddressTable(sr, riftelParams))
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} Can't modify addresses table");
                    //closeConfigArea(configAreaId);  spostato nel finally
                    return false;
                }

                LoggerManager.Info($"ID {anagrafica.IDTLT}: Addr table after change:\n {StringByteHelper.ByteArrayToString(((FastLoggerExtraInfo)sr.InternalInfo).HrCommRiftelTable)}");


                LoggerManager.Info($"ID {anagrafica.IDTLT}: Updating address table");
                ok = fastLoggerProtocol.WriteObject(FastLoggerObjectID.HrCommRiftelTable, ((FastLoggerExtraInfo)sr.InternalInfo).HrCommRiftelTable);
                if (!ok)
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} Can't write addresses table");
                    //closeConfigArea(configAreaId);  spostato nel finally
                    return false;
                }
            }
            catch (Exception e)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Exception while executing Riftel Command: {e}");
            }
            finally
            {
                CloseConfigArea(configAreaId);
            }
            return true;
        }

        private bool ChangeAddressTable(IStrategyResult sr, RiftelParameters riftelParams)
        {
            byte addressTableType = ((FastLoggerExtraInfo)sr.InternalInfo).HrCommRiftelTable[0];
            byte[] newAddr = new byte[16]; // 1 byte per il tipo di indirizzo e 15 bytes per l'indirizzo
            if (riftelParams.addressType == "SMS")
            {
                newAddr[0] = 2; //Indicativo per indirizzo SMS
                byte[] bytesTelNum = Encoding.ASCII.GetBytes(riftelParams.telNum);
                Array.Copy(bytesTelNum, 0, newAddr, 1, bytesTelNum.Length);
            }
            else if (riftelParams.addressType == "GPRS")
            {
                newAddr[0] = 3; //Indicativo per indirizzo GPRS
                byte[] ipAddrBytes = riftelParams.ipAddress.GetAddressBytes();
                byte[] portBytes = BitConverter.GetBytes(riftelParams.port).Reverse().ToArray();
                Array.Copy(ipAddrBytes, 0, newAddr, 1, ipAddrBytes.Length);
                Array.Copy(portBytes, 0, newAddr, ipAddrBytes.Length + 1, portBytes.Length);
            }
            else
            {
                return false;
            }
            int offset = (riftelParams.commandCode - MdmCommand.RIFTEL10) * 16;
            LoggerManager.Info($"ID {anagrafica.IDTLT} command code: {riftelParams.commandCode} offset: {offset}");

            //Devo aggiornare la tabella.
            Array.Copy(newAddr, 0, ((FastLoggerExtraInfo)sr.InternalInfo).HrCommRiftelTable, offset, newAddr.Length);
            return true;
        }

        #endregion Comandi RIFTEL

        #region Comando APN
        private bool ExecuteApnCmd(IStrategyResult sr, MdmCommand commandCode, string[] values)
        {
            if (values.Length != 3)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Wrong number of arguments {values.Length}");
                return false;
            }

            if (string.IsNullOrEmpty(values[0]))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} missing apn string");
                return false;
            }

            if (values[0].Length > 50)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} apn too long. Exceeding 50 characters");
                return false;
            }

            if (values[1].Length > 50)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} user name too long. Exceeding 50 characters");
                return false;
            }

            if (values[2].Length > 44)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} password too long. Exceeding 44 characters");
                return false;
            }

            byte[] buffer = new byte[144];

            //Trasformo in bytes l'APN
            byte[] cmdApnBytes = Encoding.ASCII.GetBytes(values[0]);
            Array.Copy(cmdApnBytes, buffer, cmdApnBytes.Length);

            //Trasformo in bytes lo username
            if (!string.IsNullOrEmpty(values[1]))
            {
                byte[] cmdUserBytes = Encoding.ASCII.GetBytes(values[1]);
                Array.Copy(cmdUserBytes, 0, buffer, 50, cmdUserBytes.Length);
            }

            //Trasformo in bytes la password
            if (!string.IsNullOrEmpty(values[2]))
            {
                byte[] cmdPwdBytes = Encoding.ASCII.GetBytes(values[2]);
                Array.Copy(cmdPwdBytes, 0, buffer, 100, cmdPwdBytes.Length);
            }

            ConfigAreaId configAreaId = ConfigAreaId.HRCOMM;
            try
            {
                if (!OpenConfigArea(configAreaId))
                    return false;

                LoggerManager.Info($"ID {anagrafica.IDTLT}: Updating apn, username and passsword");
                bool ok = fastLoggerProtocol.WriteObject(FastLoggerObjectID.HrCommApnUserPwd, buffer);
                if (!ok)
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} Can't write apn, username and passsword");
                    //closeConfigArea(configAreaId);  spostato nel finally
                    return false;
                }
            }
            catch (Exception e)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Exception while executing APN Command: {e}");
            }
            finally
            {
                CloseConfigArea(configAreaId);
            }
            return true;
        }
        #endregion Comando APN

        #region comando AUTOCONNECT

        private bool ExecuteAutoconnectCmd(IStrategyResult sr, string commandString)
        {
            CallingWindow[] cwArray = CommonCommandsDecoder.ExtractCallingWindowArray(commandString);
            return ExecuteAutoconnectCmd(sr, cwArray);
        }

        private bool ExecuteAutoconnectCmd(IStrategyResult sr, CallingWindow[] cwArray)
        {
            byte[] buffer = BuildInboundPacketData(cwArray);

            if ((buffer == null) || (buffer.Length != 3))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT}: Error in creating data to be sent for command Autoconnect");
                return false;
            }


            //Leggo le finestre di wake up
            ConfigAreaId configAreaId = ConfigAreaId.HRCOMM;

            try
            {
                if (!OpenConfigArea(configAreaId))
                    return false;

                bool ok = StoreLogicalObject(sr, FastLoggerObjectID.HrCommWakeUpWindows);
                if (!ok)
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} Can't read addresses table");
                    //closeConfigArea(configAreaId);  spostato nel finally
                    return false;
                }

                //Modifico le wakeup windows lette con i dati che vengono dal comando
                if ((((FastLoggerExtraInfo)sr.InternalInfo).HrCommWakeUpWindows == null) ||
                    (((FastLoggerExtraInfo)sr.InternalInfo).HrCommWakeUpWindows.Length != 12))
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} Corrupted wake up windows");
                    //closeConfigArea(configAreaId);  spostato nel finally
                    return false;
                }

                Array.Copy(buffer, 0, ((FastLoggerExtraInfo)sr.InternalInfo).HrCommWakeUpWindows, 9, buffer.Length);

                //Invio all'apparato la wakeup window modificata
                LoggerManager.Info($"ID {anagrafica.IDTLT}: Updating inbound time");
                ok = fastLoggerProtocol.WriteObject(FastLoggerObjectID.HrCommWakeUpWindows, ((FastLoggerExtraInfo)sr.InternalInfo).HrCommWakeUpWindows);
                if (!ok)
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} Can't write wake up windows");
                    //closeConfigArea(configAreaId);  spostato nel finally
                    return false;
                }
            }
            catch (Exception e)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Exception while executing Autoconnect Command: {e}");
            }
            finally
            {
                CloseConfigArea(configAreaId);
            }
            return true;
        }

        protected virtual byte[] BuildInboundPacketData(CallingWindow[] cwArray)
        {
            byte[] bytes = null;
            //Nei FAST posso dare una sola finestra di chiamata, quindi dovrei scartare tutti i comandi che hanno più di una finestra.
            //In realtà accetto anche comandi che abbiano più di una finestra di chiamata (2 o 3), il significato di questi comandi 
            //non sarà quello di impostare più finestre, ma sarà quello di leggere l'intervallo tra le due finestre ed impostarlo come 
            //periodicità della finestra all'interno del mese.
            if ((cwArray == null) || (cwArray.Length == 0))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Wrong command format");
                return bytes;
            }

            if (cwArray.Length == 1)
            {
                bytes = BuildEveryDayInboundPacketData(cwArray[0]);
            }
            else
            {
                bytes = BuildPeriodicInboundPacketData(cwArray);
            }

            return bytes;
        }

        protected virtual byte[] BuildEveryDayInboundPacketData(CallingWindow cw)
        {
            //In questo caso anno, mese, giorno e giorno della settimana devono avere tutti la wildcard. 
            if ((cw.start_year != 0xFFFF) || (cw.start_month != 0xFF) || (cw.start_day != 0xFF) || (cw.start_weekDay != 0xFF))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Wrong command format: year, month, day and day of week must be wildcards");
                return new byte[0];
            }
            return BuildInboundPacketDataBytes(cw, 1);
        }

        protected virtual byte[] BuildPeriodicInboundPacketData(CallingWindow[] cwArray)
        {
            int i = 0;
            //Curiosità Ho fatto delle prove facendo i test sulle wildcard con due cicli (come adesso) o con un ciclo solo.
            //Ho visto che con due cicli è più veloce.

            //In questo caso anno e mese devono avere la wildcard. 
            //Prendo in considerazione solo le prime due finestre per calcolare la periodicità
            for (i = 0; i < 2; i++)
            {
                if ((cwArray[i].start_year != 0xFFFF) || (cwArray[i].start_month != 0xFF))
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} Wrong command format: year and month must be wildcards");
                    return null;
                }
            }

            //Ma il giorno non deve avere una wildcard
            //Prendo in considerazione solo le prime due finestre per calcolare la periodicità
            for (i = 0; i < 2; i++)
            {
                if (cwArray[i].start_day == 0xFF)
                {
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} Wrong command format: day can't be a wildcard");
                    return null;
                }
            }

            //Prendo il modulo in modo da avere un valore positivo anche se le finestre non sono in ordine.
            int period = Math.Abs(cwArray[1].start_day - cwArray[0].start_day);

            //Per calcolare il period uso solo le prime due finestre.
            //I restanti dati li prendo dalla prima finestra

            //Attenzione!! l'invio del comando con period == 0 fa si che il meter chiami solo il primo del mese.
            //Potrebbe essere fatto a posta ma ne dubito, quindi se period è 0 metto period = 1 in modo che il misuratore
            //chiami tutti i giorni.
            if (period == 0)
                period = 1;
            return BuildInboundPacketDataBytes(cwArray[0], (byte)period);
        }

        protected virtual byte[] BuildInboundPacketDataBytes(CallingWindow cw, byte period)
        {
            byte[] bytes = new byte[3];

            //Faccio la richiesta ogni "period" giorni
            bytes[0] = (byte)(40 + period);

            if (cw.type == 'R' || cw.type == 'r')
            {
                //Non considero la cw.start_day perchè so già che deve essere un wildcard
                TimeSpan windowStart = new TimeSpan(cw.start_hour, cw.start_minute, cw.start_second);
                TimeSpan windowEndStart = new TimeSpan(cw.end_hour, cw.end_minute, cw.end_second);

                if (windowEndStart < windowStart)          //se l'ora di fine è inferiore all'ora di inizio vuol  dire che è il giorno dopo
                    windowEndStart += TimeSpan.FromDays(1);

                int offset = RandomGenerator.Next((int)(windowEndStart - windowStart).TotalSeconds);
                windowStart += TimeSpan.FromSeconds(offset);
                DateTime timeOfStart = DateTime.Today.Add(windowStart);
                bytes[1] = (byte)timeOfStart.Hour;
                bytes[2] = (byte)timeOfStart.Minute;
            }
            else if (cw.type == 'F' || cw.type == 'f')
            {
                bytes[1] = cw.start_hour;
                bytes[2] = cw.start_minute;
            }
            else
            {
                LoggerManager.Error("Wrong command format: only \'F\' or \'R\' are admitted values");
                return null;
            }

            return bytes;
        }

        #endregion comando AUTOCONNECT

        #region Commit delle modifiche alla configurazione
        //Nelle email di Giorgio Bresciani di venerdì 4 giugno 2021 11:56 e venerdì 04/06/2021 17:31 si dice che per 
        //Fare in modo che le modifiche apportate alla mappa modbus di configurazione vengano applicate bisogna mettere
        //ad 1 logico il coil di indirizzo 57407, quindi bisogna usare la funzione ForceSingleCoil (05) per scrivere
        //il valore 0xFF00 al registro di indirizzo 57407.
        private bool CommitOnDevice()
        {
            ushort coilValue = 0xFF00;
            byte[] buffer = BitConverter.GetBytes(coilValue).Reverse().ToArray();

            //bool written = fastLoggerProtocol.forceSingleCoilObject(FastLoggerObjectID.ConfigCommit, coilValue);
            //if (!written)
            //{
            //    LoggerManager.Warn($"ID {anagrafica.IDTLT} Failure in committing configuration on device");
            //}

            LoggerManager.Debug($"ID {anagrafica.IDTLT} Committing configuration on device");
            if (!fastLoggerProtocol.WriteObject(FastLoggerObjectID.ConfigCommit, buffer))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Failure in committing configuration on device");
                return false;
            }
            return true;
        }

        #endregion Commit delle modifiche alla configurazione

        #endregion comandi
    }

    //public class RiftelParameters
    //{
    //    public MdmCommand commandCode;
    //    public string addressType;
    //    public IPAddress ipAddress;
    //    public ushort port;
    //    public string telNum;
    //}
}
