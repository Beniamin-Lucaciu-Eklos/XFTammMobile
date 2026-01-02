using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class Dlms_Metersit_Strategy : DlmsBaseStrategy
    {
        private readonly bool isLLS;
        public Dlms_Metersit_Strategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} anagrafica.VF = {anagrafica.VF}");
            DeviceFirmwareVersion = new MetersitFirmwareVersion(anagrafica.VF);
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Assuming VF is {DeviceFirmwareVersion}");
            //Nota: la scelta se HLS o LLS incide sul Load profile che verrà chiesto e va fatta in base al protocollo che si sta usando.
            //Nel caso di DlmsSocketLN_LegacyProtocol il profilo sarà LLS indipendentemente dal costruttore (potrebbe essere anche un METERSIT_GSM_HLS)
            isLLS = (protocol is DlmsSocketLN_LegacyProtocol);

            //TMBL [SHARING ConfigurationManager]

            var appOptions = SacApplication.Current.Options;

            bool hourlyProfile = appOptions.MetersitHourlyProfile;
            BaseDataMan = new Dlms_Metersit_DataManager(DeviceFirmwareVersion, isLLS, hourlyProfile, TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)(anagrafica.TMZ), anagrafica.DST != DSTValue.Disabled);
            available_valve_scheduler = !isLLS && DeviceFirmwareVersion.IsAtLeast('O', 4, 0, 0);
            ManSecLvl = ManagementSecurityLevel.Custom;    //Ha un profilo custom ed ha bisogno di rilasciare la pubblica (cosa che la Std non fa)

            //Metersit ci ha detto in un primo momento che il meter accetta richieste di solo 3 giorni max
            //Però poi ci hanno chiesto di riportarlo a 7 per agevolare la lettura dei dati storici quando si presenta un errore che non hanno saputo risolvere
            //Per mantenere più flessibilità si è deciso di mettere il valore in config
            //TMBL [SHARING ConfigurationManager]
            MAX_DAYS_NUMBER_PER_REQUEST_OF_DAY = appOptions.MetersitMaxDaysNumberPerRequest ?? 3;
            CreateDlmsBlockRequestHelper(BaseDataMan as Dlms_DataManager);
            ForceAskStatusValve = true;
        }

        /// <summary>
        /// Recupera informazioni sull'oggetto DLMS cercando prima tra le proprietà specifiche del Metersit e poi, se non trovate, tra quelle di default
        /// </summary>
        /// <param name="oId">Identificatore dell'oggetto DLMS</param>
        /// <returns>Oggetto che contiene le proprietà dell'OBIS code richiesto</returns>
        protected DlmsFullObject GetDlmsFullObject_Metersit(DlmsObjectId oId)
        {
            DlmsObjectProperties objProp = DlmsObjectInfo_Metersit.GetInfo(oId);
            if (objProp != null)
            {
                return new DlmsFullObject(oId, objProp);
            }
            return base.GetDlmsFullObject_Default(oId);
        }

        protected override MeterCommunicationResult ManagementAssociation_Custom()
        {
            _Protocol.RequestRelease();                 //Per rilasciare la associazione senza password usata per identificare
            ushort ProfileProprietaryMETERSIT = 0x11;
            return _Protocol.AssociationWithSecurityLevelLow(anagrafica, ProfileProprietaryMETERSIT);
        }

        public override IStrategyResult Execute(CommunicationMode communicationMode)
        {
            GetDlmsFullObjectForActualDevice = GetDlmsFullObject_Metersit;
            IStrategyResult sr = SacApplication.Current.CreateStrategyResult(DeviceConfiguration.tExtension.GasMeter);
            try
            {
                if (!PrepareStartingInfo(communicationMode, sr))
                {
                    return sr;
                }

                sr.Bookmark = BookMarks.Login;

                if ((sr.CommunicationResult = AssociateForManagement()) != MeterCommunicationResult.OK_OK)
                    return sr;

                bool someDataCollected = false;

                if (AskDiagnostic(sr))
                {
                    AskForPeriodicData(sr, ref someDataCollected);

                    //Se la AskForMeterInformation non è stata eseguita dalla AskForPeriodicData perchè non è il momento giusto 
                    //ma non conosco la VF ne forzo l'esecuzione (contiene solo la richiesta della VF perché il livello batteria non è attendibile ed il GSM non sempre presente)
                    if (DeviceFirmwareVersion.IsUnknown)
                        AskForMeterInformation(sr, ref someDataCollected);

                    someDataCollected |= AskDbases(sr);

                    AskTot_Vme(sr);

                    #region Adjust Clock and TMZ

                    //if (DeviceFirmwareVersion.IsConformTo('O', 2, 0, 0))
                    //{
                    //    ClockHandlerMetersit clock_handler = new ClockHandlerMetersit(this);
                    //    clock_handler.AdjustClock(sr, ClockHandler.AdjustPolicy.IfNeededLimited, false);
                    //}
                    //else
                    //    AdjustClock(sr);

                    ClockHandler clock_handler = (DeviceFirmwareVersion.IsConformTo('O', 2, 0, 0)) ? new ClockHandlerMetersit(this) : new ClockHandlerDateTime(this);
                    clock_handler.AdjustClock(sr, ClockHandler.AdjustPolicy.IfNeededLimited, false);

                    #endregion

                    AskErrorObjects(sr);

                    someDataCollected |= SendCommands(sr, available_valve_scheduler ? new Metersit_UNITS_DLMSCommandsFromMDM(this) : new Metersit_DLMSCommandsFromMDM(this));

                    if ((!someDataCollected) && (sr.CommunicationResult == MeterCommunicationResult.OK_OK))
                    {
                        LoggerManager.Info($"ID {anagrafica.IDTLT} - No new data acquired");
                        sr.CommunicationResult = MeterCommunicationResult.OK_OK;
                    }
                }
                else
                {
                    //Entro qui solo se non è stato possibile leggere la risposta per problemi ad esempio di cifratura
                    executeResult = MeterCommunicationResult.KO_MalformedPacket;
                }
            }
            catch (System.Threading.ThreadInterruptedException ex)
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - Terminating strategy: {ex.Message}");
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - {ex.Message}");
                if (sr.CommunicationResult == MeterCommunicationResult.OK_OK && executeResult == MeterCommunicationResult.OK_OK)
                    executeResult = MeterCommunicationResult.NOK_HostNotResponding; //quale altro result assegnare?
            }
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - Strategy terminated for {executeResult}");
                sr.CommunicationResult = executeResult;
            }
            return sr;
        }



        /// <summary>
        /// Lettura del totalizzatore istantaneo in errore per device LLS o HLS con versione < O400 o A400
        /// </summary>
        /// <param name="sr"></param>
        protected void AskTot_Vme(IStrategyResult sr)
        {
            if (isLLS || DeviceFirmwareVersion.IsAtMax('A', 3, 15, 15) || DeviceFirmwareVersion.IsAtMax('O', 3, 15, 15)) //Le cifre della VF sono considerate esadecimali quindi la versione precedente a O400 è O3FF
            {
                //La lettura deve essere autorizzata
                if (ModulesCache.IsAuthorized(anagrafica.DISCO, ModulesCache.MODULOREVERSEFLOW))
                {
                    LoadValue(sr, DlmsObjectId.MetersitVtotErrCondCurrVal, DlmsAttributeId.Attr2);
                }
                else
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} - Volume in error condition not acquired");
                }
            }
        }

        protected override int AskWithSelection(DlmsObjectId obis, DateTime dtStartTime, DateTime dtEndTime, out XmlDocument docResponse)
        {
            //Nel caso si stia chiedendo Dbase_Day (7-0:99.99.3.255) occorre utilizzare il selettore in Unix, poi per sicurezza 
            //meglio riportarlo a Clock che dovrebbe essere il default. I controlli sulla versione firmware sono stati fatti 
            //al momento della scelta del Dbase_Day
            if (obis == DlmsObjectId.Dbase_Day)
            {
                _Protocol.ChangeTimeSelectorBuilder(TimeRangeSelectorType.Unix);
                //Siccome i timestamp ricevuti sono in ora locale o UTC a seconda della versione firmware le richieste 
                //vanno fatte anch'esse in base alla VF 

                if (Dlms_Metersit_DataManager.IsUnixButLocal(DeviceFirmwareVersion))
                {
                    //Le date sono già in ora locale, le lascio così
                }
                else
                {   //Le trasformo in UTC
                    dtStartTime = ThisDataManager.BaseTime.ConvertRemoteToUTC(dtStartTime);
                    dtEndTime = ThisDataManager.BaseTime.ConvertRemoteToUTC(dtEndTime);
                }
            }

            int result = AskTimedSelectiveAccess(obis, dtStartTime, dtEndTime, out docResponse);
            if (obis == DlmsObjectId.Dbase_Day)
                _Protocol.ChangeTimeSelectorBuilder(TimeRangeSelectorType.Clock); //Non sono sicuro che serva riportarlo a Clock
            return result;
        }

        protected virtual bool AskDiagnostic(IStrategyResult sr)
        {
            //Load Device Status (diagnostic)
            LoadValue(sr, DlmsObjectId.AbstractDeviceStatus, DlmsAttributeId.Attr2);
            //Per le versioni LLS si è deciso di mantenere il comportamento attuale per cui un errore permette comunque di continuare la strategia
            return true;
        }

        #region Periodiche

        //lo uso per richiedere lo stato della valvola
        protected override void AskForMeterConfigurationParameters(IStrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.Debug($"ID {sr.IDTLT}: Start method");
            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                List<(DlmsObjectId id, DlmsAttributeId attr)> Requests = new List<(DlmsObjectId id, DlmsAttributeId attr)>();
                //Richiesta dell'AutoConect
                Requests.Add((DlmsObjectId.AutoConnect, DlmsAttributeId.Attr2));
                if (DeviceFirmwareVersion.IsAtLeast('A', 1, 9, 0) ||
                    DeviceFirmwareVersion.IsAtLeast('O', 1, 9, 0) ||
                    DeviceFirmwareVersion.IsAtLeast('L', 1, 9, 0))
                {
                    Requests.Add((DlmsObjectId.DisconnectControlObject, DlmsAttributeId.Attr2));
                    Requests.Add((DlmsObjectId.DisconnectControlObject, DlmsAttributeId.Attr3));
                    Requests.Add((DlmsObjectId.Pdr, DlmsAttributeId.Attr2));
                }
                MultipleRequestLoad(Requests, sr);

                Dlms_Metersit_DataManager.Store_ClientServerData(AskForClientServerData(), sr);
            }
            else
            {
                LoggerManager.Debug($"ID {sr.IDTLT}: Method not executed for previous error {executeResult}");
            }
        }

        protected override void AskForMeterInformation(IStrategyResult sr, ref bool bResultFilled)
        {
            if (executeResult == MeterCommunicationResult.OK_OK)
            {
                LoadValue(sr, DlmsObjectId.Firmware_version, DlmsAttributeId.Attr2);
                //La versione FW non metrologica è memorizzata in due OBIS diversi a seconda della VF
                //dalla O401 (?) deve essere usato l'OBIS di UNI/TS
                if (DeviceFirmwareVersion.IsUnknown)
                {
                    LoadValue(sr, DlmsObjectId.FirmwareVersionNonMetrological, DlmsAttributeId.Attr2);
                    LoadValue(sr, DlmsObjectId.CommunicationSoftwareVersion, DlmsAttributeId.Attr2);
                }
                else if (DeviceFirmwareVersion.IsAtLeast('O', 4, 0, 1))
                {
                    LoadValue(sr, DlmsObjectId.FirmwareVersionNonMetrological, DlmsAttributeId.Attr2);
                }
                else
                {
                    LoadValue(sr, DlmsObjectId.CommunicationSoftwareVersion, DlmsAttributeId.Attr2);
                }
                //È opportuno aggiornare la versione corrente al valore appena letto
                DeviceFirmwareVersion = new MetersitFirmwareVersion(sr.MeterInfo.VF);
                //Il valore di durata residua delle batterie per i meter Metersit non è attendibile.
                //Su loro consiglio ci dobbiamo affidare ad un bit di diagnostica per sapere semplicemente che la batteria è quasi esaurita (stima residua molto approssimativa 1 mese).
                //if (CurrentVersion.IsAtLeast(1, 8, 2))
                //LoadValue(sr, DlmsObjectId.BatteryChargeDisplay, DlmsAttributeId.Attr2);
                LoadValue(sr, DlmsObjectId.MetersitProprietaryEvents, DlmsAttributeId.Attr7);
                if (DeviceFirmwareVersion.IsAtLeast('O', 4, 1, 0) || DeviceFirmwareVersion.IsConformTo('O', 4, 0, 2))
                {
                    LoadValue(sr, DlmsObjectId.GSM_Diagnostic, DlmsAttributeId.Attr6);
                }

                LoadValue(sr, DlmsObjectId.DisconnectControlObject, DlmsAttributeId.Attr2);
                LoadValue(sr, DlmsObjectId.DisconnectControlObject, DlmsAttributeId.Attr3);
            }
            else
            {
                LoggerManager.Warn($"ID {sr.IDTLT} - Per un errore di tipo {executeResult} non eseguo il metodo.");
            }
        }

        #endregion

        /// <summary>
        /// Il Metersit implementa una versione limitata del ProfileGeneric usato per il DBaseBilling: l'uso dell'accesso selettivo non è consentito.
        /// Ogni volta viene letto l'intero buffer (sono solo 3 records)
        /// </summary>
        /// <returns></returns>
        private XmlDocument AskForBilling()
        {
            DlmsFullObject dlmsFO = GetDlmsFullObjectForActualDevice(DlmsObjectId.Dbase_Billing_Period_Schema1);
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Asking {DlmsObjectId.Dbase_Billing_Period_Schema1}");
            string sRequest = ((DlmsProtocol)baseProtocol).BuildXmlNormalRequest(dlmsFO, DlmsAttributeId.Attr2);

            XmlDocument docResponse = _Protocol.RequestXmlResponse(sRequest, anagrafica.IDTLT, ref executeResult);
            if (docResponse == null)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Answer error");
                return null;
            }

            int iArrayElements = Dlms_DataManager.CheckXmlArrayDataRequest(docResponse);
            if (iArrayElements < 0)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Answer error");
                return null;
            }
            return docResponse;
        }


        private bool AskForErrorTotalizers(bool[] monthPresences, ref XmlDocument[] docResponses)
        {
            try
            {
                DlmsFullObject dlmsFO;
                DlmsObjectId obis;
                DlmsObjectId[] errorTotalizers = new DlmsObjectId[3] { DlmsObjectId.MetersitVtotErrCondBillPer0, DlmsObjectId.MetersitVtotErrCondBillPer1, DlmsObjectId.MetersitVtotErrCondBillPer2 };
                for (int i = 0; i < 3; i++)
                {
                    if (!monthPresences[i])
                    {
                        obis = errorTotalizers[i];
                        dlmsFO = GetDlmsFullObjectForActualDevice(obis);
                        LoggerManager.Debug($"ID {anagrafica.IDTLT} - Asking {obis}");
                        string sRequest = ((DlmsProtocol)baseProtocol).BuildXmlNormalRequest(dlmsFO, DlmsAttributeId.Attr2);

                        XmlDocument docResponse = ((DlmsProtocol)baseProtocol).RequestXmlResponse(sRequest, anagrafica.IDTLT, ref executeResult);
                        //Ignoro l'errore. Quando esaminerò i risultati dovrò capire se il null c'è per un errore o perchè non l'ho chiesto.
                        docResponses[i + 1] = docResponse;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                LoggerManager.Error("Errore: " + ex.Message + Environment.NewLine + ex.StackTrace, ex);
                return false;
            }
        }

        #region Gestione Clock - Classi virtuali per consentire l'override da parte delle strategie dei dispositivi non conformi

        ///// <summary>
        ///// calcolo dello sfasamento dell'orologio del dispositivo
        ///// </summary>
        ///// <param name="cvDeviceTime">Orario del dispositivo</param>
        ///// <returns></returns>
        //protected override TimeSpan GetClockOffset(ClockValue cvDeviceTime)
        //{
        //    LoggerManager.Debug("ID {0} - Metersit devices are always considered in the same time zone of the SAC", anagrafica.IDTLT);
        //    return DateTimeOffset.Now - cvDeviceTime.When;
        //}

        //protected override void CheckTMZ(ClockValue cvDeviceTime)
        //{
        //    if (cvDeviceTime.Gmt == Dlms_DataManager.NOT_SPECIFIED_GMT_DEVIATION)
        //    {
        //        LoggerManager.Debug("ID {0} - Device clock deviation undefined: assuming the anagrafica value", anagrafica.IDTLT);
        //        LoggerManager.Debug("ID {0} - Metersit devices are always considered in the same time zone of the SAC", anagrafica.IDTLT);
        //        cvDeviceTime.Gmt = 1;
        //    }
        //    else
        //    {
        //        if (cvDeviceTime.Gmt != _DataManager.BaseTime.TMZ)
        //        {
        //            LoggerManager.Info("ID {0} - Incorrect device timezone found: {1}. Setting the anagrafica value: {2}", anagrafica.IDTLT, cvDeviceTime.Gmt, _DataManager.BaseTime.TMZ);
        //            LoggerManager.Debug("ID {0} - Metersit devices are always considered in the same time zone of the SAC", anagrafica.IDTLT);
        //            cvDeviceTime.Gmt = 1;
        //            SetTMZ(cvDeviceTime);
        //        }
        //    }
        //}

        //protected override ClockValue GetTimeForSync(TimeSpan offset)
        //{
        //    LoggerManager.Debug("ID {0} - Metersit devices are always considered in the same time zone of the SAC", anagrafica.IDTLT);
        //    ClockValue ResultTime = new ClockValue();
        //    ResultTime.When = DateTime.Now + offset;
        //    ResultTime.Gmt = 1;
        //    ResultTime.IsLegal = ResultTime.When.IsDaylightSavingTime();
        //    return ResultTime;
        //}

        #endregion

        public int AskErrorObjects(IStrategyResult sr)
        {
            sr.Bookmark = BookMarks.Events;
            if (executeResult != MeterCommunicationResult.OK_OK)
            {
                LoggerManager.Debug($"ID {sr.IDTLT}: Method not executed for previous error {executeResult}");
                return 0;
            }
            DateTime LastEvent = EpochLibrary.Millenniumm.ToDateTime(codeves.GetLastKnown(LogSource.standard));
            DateTime dtSelectiveaccessStart = (anagrafica.DTI.Date > LastEvent) ? anagrafica.DTI.Date : LastEvent + TimeSpan.FromMilliseconds(1);

            //LoggerManager.Debug("ID {0} - Date of last known event: {1:G} - Installation date: {2:d} - Starting date: {3:G}", sr.IDTLT, LastEvent, anagrafica.DTI.Date, dtSelectiveaccessStart);
            LoggerManager.Debug($"ID {sr.IDTLT} - Date of last known event: {LastEvent:G} - Installation date: {anagrafica.DTI.Date:d} - Starting date: {dtSelectiveaccessStart:G}");
            object oResult;
            if (!AskValue(DlmsObjectId.ErrorObjectsNumber, DlmsAttributeId.Attr2, out oResult))
            {
                LoggerManager.Debug($"ID {sr.IDTLT} - ErrorObjectsNumber reading failed");
                return 0;
            }
            UInt32 numbOfErrors = (UInt32)oResult;
            if (numbOfErrors > 180)
                numbOfErrors = 180;
            /**/
            LoggerManager.Debug($"ID {sr.IDTLT} - Buffer contains {numbOfErrors} errors");

            //Procedo all'indietro nella lista degli eventi fino a scoprire l'indice dell'ultimo eento noto, nel frattempo metto da parte le date degli eventi.
            //A partire dall'indice mancante procedo quindi in avanti con la lettura delle descrizioni che posso associare alle rispettive date prima recuperate.
            //Se avessi proceduto semplicemente andando all'indietro nel tempo avrei potuto avere problemi in caso di timeout (cosa fare dgli eventi recenti già letti?)
            //in questo modo invece arrivo il prima possibile a leggere l'evento più vecchio senza perdere tempo e senza sprecare letture
            Stack<DateTime> dtUltimiEventi = GetNewEventsDates(numbOfErrors, dtSelectiveaccessStart, sr.IDTLT);
            if (dtUltimiEventi != null)
            {
                if (dtUltimiEventi.Count > 0)
                {
                    GetNewEventsDescription(dtUltimiEventi, numbOfErrors, sr);
                }
            }
            if (!((sr.Events == null) || (sr.Events.Count == 0)))
            {
                codeves.SetLastKnown(LogSource.standard, sr.Events.Max(t => t.ProgressivoEvento));  //TODO (Simone) Dovrebbe essere rsuperfluo per effetto dell'update in PP
            }
            return 0;
        }

        #region prosegue l'aggiornamento di Simone

        /// <summary>
        /// Lettura della descrizione degli eventi preparati.
        /// </summary>
        /// <param name="elenco">Coda di eventi, sul fondo il più recente</param>
        /// <param name="NumErrors">Numero di errori presenti sul dispositivo</param>
        /// <param name="sr">Struttura di supporto per i rislultati</param>
        void GetNewEventsDescription(Stack<DateTime> elenco, uint NumErrors, IStrategyResult sr)
        {
            List<MeterEvent> lmeResult = new List<MeterEvent>();
            while (elenco.Count > 0)
            {
                DateTime eventDate = elenco.Pop();
                uint index = (uint)(NumErrors - elenco.Count);

                if (eventDate == DateTime.MinValue) //MinValue è l'indicazione per saltare la lettura della descrizione
                    continue;

                object oResult;
                if (!AskValue(DlmsObjectId.ErrorObject + index - 1, DlmsAttributeId.Attr2, out oResult))
                {
                    if (executeResult == MeterCommunicationResult.NOK_HostNotResponding)
                    {
                        //Ormai è scaduto il timeout. esco dal ciclo.
                        LoggerManager.Info($"ID {sr.IDTLT} - Timeout reading event description. Abort remaining {index} events requests");
                        return;
                    }
                    else
                    {
                        LoggerManager.Warn($"ID {sr.IDTLT} - Error reading description of event dated {eventDate}");
                        continue;
                    }
                }

                MeterEvent meterEvent = new MeterEvent
                {
                    DataEvento = eventDate,
                    HexEvento = ((UInt64)oResult).ToString("X16"),
                    InfoAggiuntive1 = string.Empty,
                    InfoAggiuntive2 = string.Empty,
                    SourceQueue = (int)LogSource.standard,  //Tutti gli eventi provengono dalla stessa sorgente
                    ProgressivoEvento = EpochLibrary.Millenniumm.FromDateTime(eventDate)
                };

                sr.Events.Add(meterEvent);
            }
        }

        /// <summary>
        /// Crezione di uno stack di eventi, sul fondo il più recente. Sono privi di descrizione se la data è stata letta correttamente
        /// </summary>
        /// <param name="numbOfErrors">Numero di errori presenti sul dispositivo</param>
        /// <param name="dtSelectiveaccessStart">Data dell'ultimo evento/errore noto</param>
        /// <param name="sLog">Stringa per Log</param>
        /// <returns></returns>
        Stack<DateTime> GetNewEventsDates(uint numbOfErrors, DateTime dtSelectiveaccessStart, string sLog)
        {
            Stack<DateTime> dtUltimiEventi = new Stack<DateTime>();
            DateTime eventDate;
            //string sResult;
            for (uint i = numbOfErrors; i > 0; i--)
            {
                object oResult;
                if (!AskValue(DlmsObjectId.ErrorObject + i - 1, DlmsAttributeId.Attr5, out oResult))
                {
                    if (executeResult == MeterCommunicationResult.NOK_HostNotResponding)
                    {
                        //Ormai è scaduto il timeout. Esco.
                        LoggerManager.Info($"ID {sLog} - Ormai è scaduto il timeout. Esco.");
                        return null;
                    }
                    else
                    {
                        //Se non è ok, ma non è nemmeno un timeout allora ho un errore nella richiesta della data dell'evento.
                        //è inutile che chieda l'evento se non posso dargli una data.
                        LoggerManager.Warn($"ID {sLog} - C'è un errore nella richiesta della data dell'evento n. {i}");
                        dtUltimiEventi.Push(DateTime.MinValue); //MinValue è l'indicazione per evitare successivamente la lettura della descrizione
                        continue;
                    }
                }
                ClockValue cv = Dlms_DataManager.CosemOctetStringToClockValue((byte[])oResult);
                if (cv != null)
                    eventDate = cv.When;
                else
                {
                    //Anche questa è una possibilità di errore: questo valore viene inserito da CosemOctetStringToDateTime in caso di data mal formattata.
                    //Anche in questo caso non chiedo l'evento.
                    LoggerManager.Debug($"ID {sLog} - C'è un errore nel formato della data dell'evento n. {i} ({StringByteHelper.ByteArrayToString((byte[])oResult)})");
                    dtUltimiEventi.Push(DateTime.MinValue); //MinValue è l'indicazione per evitare successivamente la lettura della descrizione
                    continue;
                }

                /**/

                LoggerManager.Debug($"ID {sLog} - eventDate = {eventDate}");

                //Infine gestire il confronto con la data dell'ultimo evento presente nella strategyInfo
                if (eventDate <= dtSelectiveaccessStart)
                {
                    //La data dell'evento indica un evento già noto
                    LoggerManager.Debug($"ID {sLog} - La data dell'evento è uguale o precedente a quella dell'ultimo evento noto. Fine ciclo");
                    break;
                }

                dtUltimiEventi.Push(eventDate);
            }
            return dtUltimiEventi;
        }

        #endregion


        public MetersitClientServerData AskForClientServerData()
        {
            DlmsFullObject dlmsFO = GetDlmsFullObjectForActualDevice(DlmsObjectId.GSM_Diagnostic);
            string sRequest = ((DlmsProtocol)baseProtocol).BuildXmlNormalRequest(dlmsFO, DlmsAttributeId.Attr2);

            MeterCommunicationResult dummyRes = MeterCommunicationResult.OK_OK;

            XmlDocument docResponse = ((DlmsProtocol)baseProtocol).RequestXmlResponse(sRequest, "Metersit", ref dummyRes);
            if (docResponse == null)
            {
                return null;
            }
            return Dlms_Metersit_DataManager.ExtractClientServerData(docResponse);
        }


        public override StatoComando DownloadFirmware(string sIDTLT, string firmwareFileName, string firmwareSignature, DateTime ActivationDate, string RealSize)
        {
            uint imageBlockSize = 112;
            uint firmwareFileLength = 0;
            byte[] checksum = { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
            byte[] tmpChunk;
            byte[] chunkToSend;
            DlmsResult chunkSent;
            uint firmwareFileChunks = 0;
            uint firmwareFileChecksumChunks = 0;
            uint currBlockID = 0;
            uint nextBlockID = 0;
            int i = 0;
            uint currBlockSize = 0;

            try
            {
                LoggerManager.Debug($"ID {sIDTLT} - Start downloading firmware!");

                //Leggo la lunghezza del file
                //firmwareFileLength = (uint)FirmwareFileHandler.GetSize(firmwareFileName);
                firmwareFileLength = (uint)availableCommands.FirmwareCache.GetSize(firmwareFileName);
                if (firmwareFileLength == 0)
                {
                    LoggerManager.Error($"ID {sIDTLT} - Image file {firmwareFileName} not found. Transfer aborted");
                    return StatoComando.Ko;
                }

                tmpChunk = new byte[imageBlockSize];
                chunkToSend = new byte[imageBlockSize + 4];

                firmwareFileChunks = (uint)Math.Ceiling((double)firmwareFileLength / imageBlockSize);
                LoggerManager.Debug($"ID {sIDTLT} - firmwareFileChunks = {firmwareFileChunks}, anagrafica.DLWFST = {anagrafica.DLWFST}");

                //Controllo su redis dello stato del download.

                ISacRedis redis = SacApplication.Current.GetRedis();
                string DownloadState = redis.GetDownloadStatusForDevice(sIDTLT);

                // legge da redis non dalla anagrafica
                if (!string.IsNullOrWhiteSpace(DownloadState))
                    uint.TryParse(DownloadState.Substring(0, DownloadState.IndexOf('/')), out nextBlockID);

                for (currBlockID = nextBlockID; currBlockID < firmwareFileChunks; currBlockID++)
                {
                    currBlockSize = Math.Min(imageBlockSize, firmwareFileLength - currBlockID * imageBlockSize);
                    if (currBlockSize < imageBlockSize)
                    {
                        Array.Clear(tmpChunk, 0, tmpChunk.Length);
                        Array.Clear(chunkToSend, 0, chunkToSend.Length);
                    }
                    //chunkLoaded = FirmwareFileHandler.Read(firmwareFileName, currBlockID * imageBlockSize, currBlockSize, out tmpChunk);
                    int readResult = availableCommands.FirmwareCache.Read(firmwareFileName, currBlockID * imageBlockSize, currBlockSize, out tmpChunk);
                    if (readResult == 0)
                    {
                        for (i = 0; i < 4; i++)
                        {
                            chunkToSend[3 - i] = (byte)((currBlockID & (0x000000FF << 8 * i)) >> 8 * i);
                        }
                        Array.Copy(tmpChunk, 0, chunkToSend, 4, currBlockSize);

                        LoggerManager.Debug($"ID {sIDTLT} Sending id: {currBlockID}/{firmwareFileChunks} chunk: {StringByteHelper.ByteArrayToString(chunkToSend)}");

                        chunkSent = SendValue(DlmsObjectId.CustomImageTransfer, DlmsAttributeId.Attr2, chunkToSend);
                        if (chunkSent == DlmsResult.Success)
                        {
                            //Prima creavo l' ImageTransferProgress ad ogni pacchetto, ma non è necessario.
                            //_Protocol.StrategyInfo.ImageTransferProgress = new DlmsProtocol.DownloadProgress(currBlockID + 1, firmwareFileChunks); //memorizzo il primo blocco da scaricare                      
                            if (ImageTransferProgress == null)
                                ImageTransferProgress = new DownloadProgress(currBlockID + 1, firmwareFileChunks); //memorizzo il primo blocco da scaricare
                            else
                            {
                                ////L'incremento col ++ non funzionava perchè non lo inizializzavo. Tanto vale usare l'assegnazione?
                                //_Protocol.StrategyInfo.ImageTransferProgress.nTransmittedBlocks = currBlockID + 1;
                                //_Protocol.StrategyInfo.ImageTransferProgress.nTotalBlocks = firmwareFileChunks;
                                ImageTransferProgress++;
                            }
                        }
                        else
                        {
                            if ((chunkSent == DlmsResult.NoAnswer) || (executeResult == MeterCommunicationResult.NOK_HostNotResponding))
                                return HostNotRisponding(sIDTLT, firmwareFileChunks, currBlockID); //Il download si è interrotto per timeout devo restituire true
                            else
                            {
                                LoggerManager.Debug($"ID {sIDTLT} - Chunk transfer error {firmwareFileName}. Transfer aborted");
                                return StatoComando.Ko;
                            }
                        }
                    }
                    else
                    {
                        LoggerManager.Warn($"ID {anagrafica.IDTLT} - Segment reading error {firmwareFileName} [error code {readResult}] Transfer aborted");
                        return StatoComando.Ko;
                    }
                }

                //Calcolo il checksum
                //Visto che lo scaricamento puo' avvenire in più sessioni devo calcolare il checksum solo alla fine. Non posso calcolarlo durante lo scaricamento
                //altrimenti dovrei salvarmi il checksum parziale così come salvo il punto di arrivo del download
                LoggerManager.Debug($"ID {sIDTLT} - Inizio calcolo il checksum");
                imageBlockSize = 128; //Non ho problemi di codifiche uso i 128 che oltre ad essere multiplo di 16 è anche sottomultiplo della lunghezza del file
                firmwareFileChecksumChunks = (uint)Math.Ceiling((double)firmwareFileLength / imageBlockSize);
                LoggerManager.Debug($"ID {sIDTLT} - firmwareFileChecksumChunks = {firmwareFileChecksumChunks} ");
                for (currBlockID = 0; currBlockID < firmwareFileChecksumChunks; currBlockID++)
                {
                    currBlockSize = Math.Min(imageBlockSize, firmwareFileLength - currBlockID * imageBlockSize);
                    if (currBlockSize < imageBlockSize)
                    {
                        Array.Clear(tmpChunk, 0, tmpChunk.Length);
                        Array.Clear(chunkToSend, 0, chunkToSend.Length);
                    }
                    //chunkLoaded = FirmwareFileHandler.Read(firmwareFileName, currBlockID * imageBlockSize, currBlockSize, out tmpChunk);
                    int readResult = availableCommands.FirmwareCache.Read(firmwareFileName, currBlockID * imageBlockSize, currBlockSize, out tmpChunk);
                    if (readResult == 0)
                        for (i = 0; i < currBlockSize; i++)
                            checksum[i % 16] = (byte)(checksum[i % 16] ^ tmpChunk[i]);
                    else
                    {
                        LoggerManager.Warn($"ID {anagrafica.IDTLT} - Segment reading error {firmwareFileName} [error code {readResult}] Transfer aborted");
                        return StatoComando.Ko;
                    }
                }

                LoggerManager.Debug($"ID {sIDTLT} - Checksum: {StringByteHelper.ByteArrayToString(checksum)}");

                //Invio del blocco di file Info record con il checksum (Automaticamente si attiva il firmware)
                Array.Clear(chunkToSend, 0, chunkToSend.Length);
                for (i = 0; i < 4; i++)
                {
                    chunkToSend[i] = 0xFF;
                    chunkToSend[7 - i] = (byte)((firmwareFileLength & (0x000000FF << 8 * i)) >> 8 * i);
                }
                Array.Copy(checksum, 0, chunkToSend, 8, 16);

                chunkSent = SendValue(DlmsObjectId.CustomImageTransfer, DlmsAttributeId.Attr2, chunkToSend);
                LoggerManager.Debug($"ID {sIDTLT} Sending File id: {currBlockID} - chunk: {StringByteHelper.ByteArrayToString(chunkToSend)}");
                redis.DeleteFwDownloadStatus(sIDTLT);
                LoggerManager.Debug($"ID {sIDTLT} Download Status Cancelled from Redis");
            }
            catch (Exception ex)
            {
                if (executeResult == MeterCommunicationResult.NOK_HostNotResponding)
                    return HostNotRisponding(sIDTLT, firmwareFileChunks, currBlockID);

                LoggerManager.Error($"ID {sIDTLT} - Error while downloading firmware: {ex.Message}");
                return StatoComando.Ko;
            }

            return StatoComando.Ok;
        }

        private StatoComando HostNotRisponding(string sIDTLT, uint firmwareFileChunks, uint currBlockID)
        {
            ImageTransferProgress = new DownloadProgress(currBlockID.ToString() + "/" + firmwareFileChunks.ToString()); // Memorizzo l'ultimo blocco inviato in caso di Timeout.
            anagrafica.DLWFST = currBlockID.ToString() + "/" + firmwareFileChunks.ToString();
            LoggerManager.Debug($"ID {sIDTLT} - anagrafica.DLWFST = {currBlockID}");
            LoggerManager.Debug($"ID {sIDTLT} - Timeout error while downloading firmware");

            ISacRedis redis = SacApplication.Current.GetRedis();
            redis.AddFwDownloadStatus(sIDTLT, anagrafica.DLWFST);
            return StatoComando.InProgress;
        }

        public bool ReadPGV(out ushort ActualPGV)
        {
            object oResult;
            bool result = AskValue(DlmsObjectId.ValveConfigurationPGV, DlmsAttributeId.Attr2, out oResult);
            if (result)
                ActualPGV = (ushort)oResult;
            else
                ActualPGV = 0;
            return result;
        }

    }

    public static class DlmsObjectInfo_Metersit
    {
        private static Dictionary<DlmsObjectId, DlmsObjectProperties> _objectsProperties = new Dictionary<DlmsObjectId, DlmsObjectProperties>();
        static DlmsObjectInfo_Metersit()
        {
            //Inizializzo array di tipo
            //---------------------------------------------------------------  C L A S S E  1  -------------------------------------
            _objectsProperties.Add(DlmsObjectId.AutoConnect, new DlmsObjectProperties(DlmsClass.C0001, new DlmsDataType[] { DlmsDataType.Structure }));
            _objectsProperties.Add(DlmsObjectId.GSM_Diagnostic, new DlmsObjectProperties(DlmsClass.C0001, new DlmsDataType[] { DlmsDataType.Structure }));
        }

        public static DlmsObjectProperties GetInfo(DlmsObjectId objId)
        {
            DlmsObjectProperties oResult;
            if (_objectsProperties.TryGetValue(objId, out oResult))
                return oResult;
            return null;
        }
    }

    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                                                     C L O C K                                                      ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================

    //Il seguente gestore vale solo per la VF 2.0.0
    //Quando (e se) gestiremo tutti i Metersit con i gestori andrà fatto un rename ed una derivazione
    //oppure andrà passata la VF come parametro del costruttore
    //In un futuro lontano il getore della VF potrà essere esposto in sola lettura dalla BaseStrategy
    //ed allora sarà utilizzabile direttamente
    public class ClockHandlerMetersit : ClockHandlerDateTime        //<==== 2.0.0
    {
        public ClockHandlerMetersit(DlmsBaseStrategy ActiveStrategy) : base(ActiveStrategy)
        {
            EnableTimeZoneHandling = true;
        }

        protected override ClockValue ExtractClockValueFromAnswer(byte[] pck)
        {
            ClockValue cv = base.ExtractClockValueFromAnswer(pck);
            //Il campo time è sempre riferito a UTC, adesso viene convertito in Remote (ora del luogo dove si trova il meter)
            cv.When = DlmsActiveStrategy.ThisDataManager.BaseTime.ConvertUTCToRemoteTime(cv.When);
            //Il campo offset è in realtà il GMT
            if (cv.Gmt != Dlms_DataManager.NOT_SPECIFIED_GMT_DEVIATION && cv.IsLegal)
                cv.Gmt++;   //era stato diminuito nel base, adesso va rimesso com'era
            return cv;
        }
    }

    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                                                   C O M M A N D S                                                  ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================
    public class Metersit_UNITS_DLMSCommandsFromMDM : Metersit_DLMSCommandsFromMDM
    {
        public Metersit_UNITS_DLMSCommandsFromMDM(Dlms_Metersit_Strategy strategy)
            : base(strategy)
        {
        }

        public override List<DlmsRequestData> Command_DisconnectControl(PreProtected_DisconnectControl mcr)
        {
            //Se stiamo usando la classe Metersit_UNITS_DLMSCommandsFromMDM è sicuro che è implementato lo scheduler della valvola
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            try
            {
                switch (mcr.Operation.ToUpper())
                {
                    case "CC":
                        //Comando Chiusura
                        //Date and time for valve disconnection
                        {
                            //L'ordine in cui devono essere inviati i comandi è:
                            //prima settare l'attributo 2 che invoca lo script
                            //poi l'attributo 4 che imposta la data di chiusura 
                            Dlms_UNITSpxx_DataManager.DlmsScript script = new Dlms_UNITSpxx_DataManager.DlmsScript("0.0.10.0.106.255", (UInt16)(mcr.ClosingWithSnapshot ? 3 : 1));
                            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.DisconnectControlSchedule, DlmsAttributeId.Attr2, script.AsParametersList));
                            List<DlmsDataParameter> x = Dlms_UNITS_Strategy.BuildParametersForActivationDate(mcr.ActivationDate);
                            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.DisconnectControlSchedule, DlmsAttributeId.Attr4, x));
                        }
                        break;
                    case "AR":
                        //Abilita riapertura
                        {
                            //Remote reconnection  of the valve
                            Dlms_UNITSpxx_DataManager.DlmsScript script = new Dlms_UNITSpxx_DataManager.DlmsScript("0.0.10.0.106.255", 2);
                            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.DisconnectControlSchedule, DlmsAttributeId.Attr2, script.AsParametersList));

                            List<DlmsDataParameter> x = Dlms_UNITS_Strategy.BuildParametersForActivationDate(mcr.ActivationDate);
                            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.DisconnectControlSchedule, DlmsAttributeId.Attr4, x));

                            //Ending date and time for the time interval of the valve reconnection
                            DataParametersBuilder dpb = new DataParametersBuilder();
                            dpb.Add((UInt16)(mcr.OpenValidityTime == 0 ? 0xFFFF : mcr.OpenValidityTime));
                            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.OpeningCommandDurationValidity, DlmsAttributeId.Attr2, dpb.Lista));
                        }
                        break;
                    default:
                        LoggerManager.Warn($"ID {mcr.IDTLT} - Command '{mcr.Operation.ToUpper()}' not implemented");
                        lRequests = null;
                        break;
                }
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {mcr.IDTLT} - Exception: {ex.Message}", ex);
                lRequests = null;
            }
            return lRequests;
        }


    }



    public class Metersit_DLMSCommandsFromMDM : DLMSCommandsFromMDM
    {
        public Metersit_DLMSCommandsFromMDM(Dlms_Metersit_Strategy strategy)
            : base(strategy)
        {
        }

        /// <summary>
        /// Esegue la ricerca della stringa Key per verificare se corrisponde ad un Comando implementato, in caso affermativo effettua il
        /// parse dei parametri e prepara la lista di messaggi da inviare per l'esecuzione della richiesta.
        /// In caso di anomalia viene riportato il valore 'null' e la variabile ErrorMessage contiene la descrizione dell'anomalia.
        /// </summary>
        /// <param name="sKey">Comando da implementare</param>
        /// <param name="value">Stringa di parametri</param>
        /// <returns>Se il comando e i parametri sono validi riporta la lista dei messaggi</returns>
        protected override List<DlmsRequestData> Encode(MdmCommand CommandCode, string value)
        {
            int iParameterRequired = -1;
            string[] sValues = value.Split(';');
            try
            {
                switch (CommandCode)
                {
                    case MdmCommand.METERSITGPRSAPN:    //string APN; string USN; string PWD; string ADDRESS, ushort PORT
                        iParameterRequired = 5;
                        if (sValues.Length == 5)
                        {
                            return Command_MetersitApn(sValues[0], sValues[1], sValues[2], sValues[3], Convert.ToUInt16(sValues[4]));
                        }
                        break;
                    case MdmCommand.SET_CLOCK:
                        //Se queste verifiche fossero fatte al momento della creazione del comando la risposta sarebbe immediata
                        //Ma vale la pena lasciarle per sicurezza anche qui (si può autorizzare il comando se la VF ancora non fosse nota)
                        if (!currentStrategy.IsSetClockEnabled())
                        {
                            ErrorMessage = "SET CLOCK not allowed for this meter";
                            LoggerManager.Info($"ID {currentStrategy.IDTLT} - {ErrorMessage}");
                            return null;
                        }
                        else
                        {
                            DeviceFirmwareVersion vf = currentStrategy.DeviceFirmwareVersion;
                            if (vf.IsAtLeast('O', 4, 0, 0) || vf.IsConformTo('A', 4, 0, 2) || vf.IsConformTo('A', 4, 0, 4))
                                return base.Encode(CommandCode, value);
                            else
                            {
                                ErrorMessage = "SET CLOCK not allowed for this firmware version";
                                LoggerManager.Info($"ID {currentStrategy.IDTLT} - {ErrorMessage}");
                                return null;
                            }
                        }
                    default:
                        return base.Encode(CommandCode, value);
                }
            }
            catch (Exception ex)
            {
                //Log errore nel parsing
                ErrorMessage = $"Exception parsing command '{CommandCode}': {ex}";
                return null;
            }
            ErrorMessage = $"Wrong number of parameters for '{CommandCode}' command: provided {sValues.Length} instead of {iParameterRequired}";
            return null;
        }

        //************************************************************************

        /// <summary>
        /// Set dei soli dati relativi all'APN. ATTENZIONE con le nuove versioni non è
        /// possibile cambiare APN e RIFTEL10 con due comandi distinti nello stesso giorno
        /// </summary>
        /// <param name="apn"></param>
        /// <param name="apnUserName"></param>
        /// <param name="apnPasswprd"></param>
        /// <returns></returns>
        protected override List<DlmsRequestData> Command_Apn(string apn, string apnUserName, string apnPasswprd)
        {
            if (apn != string.Empty)
            {
                LoggerManager.Debug($"ID {currentStrategy.IDTLT} - Detected valid command GPRSAPN");
                return Command_ClientServerData(string.Empty, 0, apn, apnUserName, apnPasswprd, null);
            }
            return null;
        }
        protected override List<DlmsRequestData> Command_AutoConnect(CallingWindow[] cwArray)  // Clyde CS
        {
            //il metersit per ora accetta solo una finestra.
            if (cwArray.Length == 1)
            {
                return Command_WakeUp1(cwArray[0]); //Caso di una finestra 
            }
            //Ma posso permettere di inserire anche 2 finestre per ricavare l'intervallo tra le due
            else if (cwArray.Length == 2)
            {
                int Interval = GetCallingWindowInterval(cwArray);
                if (Interval < 0)
                    return new List<DlmsRequestData>();
                cwArray[0].intervalInSeconds = Interval;
                return Command_WakeUp1(cwArray[0]);
            }
            else
            {
                LoggerManager.Error("Wrong command format");
                return null;
            }
        }

        private int GetCallingWindowInterval(CallingWindow[] cw)
        {
            int interval = 0;
            //In questo caso non vengono considerati l'anno ed il mese.
            if ((cw[0].start_year != 0xFFFF) || (cw[0].start_month != 0xFF))
            {
                LoggerManager.Error($"ID {currentStrategy.IDTLT} - Wrong command format");
                return 0;
            }
            if ((cw[1].start_year != 0xFFFF) || (cw[1].start_month != 0xFF))
            {
                LoggerManager.Error($"ID {currentStrategy.IDTLT} - Wrong command format");
                return 0;
            }

            DateTime start = new DateTime(DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day, cw[0].start_hour, cw[0].start_minute, cw[0].start_second);
            DateTime NextWindow = new DateTime(DateTime.Today.Year, DateTime.Today.Month, DateTime.Today.Day, cw[1].start_hour, cw[1].start_minute, cw[1].start_second);
            NextWindow = NextWindow.AddDays(cw[1].start_weekDay - cw[0].start_weekDay);

            interval = (int)(NextWindow - start).TotalSeconds;

            if (interval < 0)
            {
                LoggerManager.Error($"ID {currentStrategy.IDTLT} - Wrong command format");
                return 0;
            }

            return interval;
        }

        protected override List<DlmsRequestData> Command_WakeUp1(CallingWindow cw)
        {
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            //string dlmsCommand = Dlms_DataManager.BuildStringFromLogicalName((ulong)DlmsObjectId.AutoConnect);
            string nextWakeUp = string.Empty;

            if (cw.type == 'F' || cw.type == 'f')
            {
                //LoggerManager.Debug("caso F");
                //imposto il nextWakeUp a domani: alla ora indicata da begin_start
                DateTime start = DateTime.Today;
                start = start.AddDays(1);
                start = start.AddHours(cw.start_hour);
                start = start.AddMinutes(cw.start_minute);
                start = start.AddSeconds(cw.start_second);
                LoggerManager.Debug($"Caso F: start = {start}");


                nextWakeUp = Dlms_DataManager.DateTimeToCosemString(
                    (short)start.Year,
                    (byte)start.Month,
                    (byte)start.Day,
                    Dlms_DataManager.GetUniTsDayOfWeek(start.DayOfWeek),
                    (byte)start.Hour,
                    (byte)start.Minute,
                    (byte)start.Second,
                    1,
                    DateTime.Now.IsDaylightSavingTime()
                    );
            }
            else if (cw.type == 'R' || cw.type == 'r')
            {
                //Non ho modo di impostare una variazione random in modo che chiami ogni giorno ad ora diversa. Dovrei ridare ogni giorno un comando per 
                //variare randomicamente l'intervallo: 24 ore +/- intervallo random. Invece calcolo l'intervallo random e lo aggiungo all'ora start.
                //In questo modo chiamerà tutti i giorni allo stesso orario: orario fisso ma calcolato randomicamente tra l'istante di inizio e di fine.

                //LoggerManager.Debug("caso R");

                DateTime start = DateTime.Today.AddHours(cw.start_hour);
                start = start.AddMinutes(cw.start_minute);
                start = start.AddSeconds(cw.start_second);
                LoggerManager.Debug($"Caso R: start = {start}");


                DateTime end = DateTime.Today.AddHours(cw.end_hour);
                end = end.AddMinutes(cw.end_minute);
                end = end.AddSeconds(cw.end_second);

                if (end < start)
                {
                    end = end.AddDays(1);
                }
                LoggerManager.Debug($"end = {end}");


                TimeSpan interval = end - start;
                LoggerManager.Debug($"interval in seconds = {interval.TotalSeconds}");

                int rndIntervalInSeconds = RandomGenerator.Next((int)interval.TotalSeconds); //Posso fare tranquillamente il cast perchè l'intervallo è al massimo di 23:59:59
                LoggerManager.Debug($"rndIntervalInSecons = {rndIntervalInSeconds}");

                DateTime rndStart = start.AddSeconds(rndIntervalInSeconds);
                if (rndStart.Day == start.Day)
                {
                    rndStart = rndStart.AddDays(1);
                }
                LoggerManager.Debug($"rndStart = {rndStart}");

                nextWakeUp = Dlms_DataManager.DateTimeToCosemString(
                    (short)rndStart.Year,
                    (byte)rndStart.Month,
                    (byte)rndStart.Day,
                    Dlms_DataManager.GetUniTsDayOfWeek(rndStart.DayOfWeek),
                    (byte)rndStart.Hour,
                    (byte)rndStart.Minute,
                    (byte)rndStart.Second,
                    1,
                    DateTime.Now.IsDaylightSavingTime()
                    );
            }

            DataParametersBuilder paramListBuilder = new DataParametersBuilder();
            paramListBuilder.OpenStructure();
            paramListBuilder.AddOctetString(nextWakeUp);
            //paramListBuilder.AddDoubleLongUnsigned(86400); //24 ore
            paramListBuilder.AddDoubleLongUnsigned((uint)cw.intervalInSeconds);
            paramListBuilder.CloseStructure();

            List<DlmsDataParameter> windowParamList = paramListBuilder.Lista;
            //lRequests.Add(new DlmsSetRequestData(dlmsCommand, DlmsAttributeId.Attr2, windowParamList));
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.AutoConnect, DlmsAttributeId.Attr2, windowParamList));

            return lRequests;
        }
        /// <summary>
        /// Set dei soli dati relativi all'indirizzo da contattare. ATTENZIONE con le nuove versioni
        /// non è possibile cambiare APN e RIFTEL10 con due comandi distinti nello stesso giorno
        /// </summary>
        /// <param name="tipo">Esclusivamente "GPRS"</param>
        /// <param name="indirizzo"></param>
        /// <param name="porta"></param>
        /// <returns></returns>
        protected override List<DlmsRequestData> Command_RifTel10(string tipo, string indirizzo, ushort porta)
        {
            if (tipo == "GPRS")
            {
                return Command_ClientServerData(indirizzo, porta, string.Empty, string.Empty, string.Empty, null);
            }
            return null;
        }

        protected List<DlmsRequestData> Command_MetersitApn(string apn, string apnUserName, string apnPasswprd, string ip, ushort port)
        {
            if (apn == string.Empty)
            {
                LoggerManager.Warn("Detected empty APN to set");
                return null;
            }
            LoggerManager.Debug("Detected valid command GPRSAPN");
            return Command_ClientServerData(ip, port, apn, apnUserName, apnPasswprd, null);
        }

        //I parametri non possono essere NULL perchè dalla stringa di argomenti venono estratte stringhe vuote ma non nulle
        //Per lasciare il valore inalterato prevedo l'uso della stringa vuota che quindi NON potrà essere scritta sul meter
        //Per il PIN lascio la possibilità del NULL perché (per ora) non viene mai passato nella stringa dei paramentri
        private List<DlmsRequestData> Command_ClientServerData(string indirizzo, ushort porta, string apn, string apnUserName, string apnPwd, string pin)
        {
            MetersitClientServerData clientServerData;
            bool updated = false;

            //Prima devo chiedere i valori impostati se almeno uno dei parametri non è definito
            //Il PIN non dovrebbe erssere mai settato quindi la lettura è di fatto obbligatoria
            if (pin == null || string.IsNullOrEmpty(indirizzo) || string.IsNullOrEmpty(apn))
            {
                clientServerData = ((Dlms_Metersit_Strategy)currentStrategy).AskForClientServerData();
                if (clientServerData == null)
                {
                    ErrorMessage = string.Format("Error on retriving old values");
                    LoggerManager.Error(ErrorMessage);
                    return null;
                }
            }
            else
            {
                clientServerData = new MetersitClientServerData();
            }

            if (!string.IsNullOrEmpty(indirizzo))  //Per cambiare anche solo la porta occorre sempre spedire l'indirizzo
            {
                updated = updateAddressAndPort(clientServerData, indirizzo, porta);
            }
            if (!string.IsNullOrEmpty(apn))        //Per cambiare anche solo lo username o la password occorre sempre spedire l'APN
            {
                updated = updateApn(clientServerData, apn, apnUserName, apnPwd);
            }
            if (pin != null)                       //A differenza degli altri campi, può essere impostato un PIN vuoto
            {
                updated = updatePin(clientServerData, pin);
            }

            //Basta che sia aggiornato uno dei due blocchi di parametri
            if (updated)
            {
                //Si attiva alla mezzanotte del giorno indicato
                clientServerData.dtActivationTime = DateTime.Now;

                List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
                List<DlmsDataParameter> paramList = createClientServerDataParamList(clientServerData);
                lRequests.Add(new DlmsSetRequestData(DlmsObjectId.CustomPassiveClientServerSettings, DlmsAttributeId.Attr2, paramList));
                return lRequests;
            }

            List<string> error_messages = new List<string>(3);
            if (!string.IsNullOrEmpty(indirizzo))
            {
                error_messages.Add($"Invalid Ip Address and port {indirizzo}:{porta}");
            }
            if (!string.IsNullOrEmpty(apn))
            {
                error_messages.Add($"Invalid data for server: {apn} {apnUserName} {apnPwd}");
            }
            if (pin != null)
            {
                error_messages.Add($"Invalid data for PIN: {pin}");
            }
            ErrorMessage = string.Join(", ", error_messages.ToArray());
            LoggerManager.Error(ErrorMessage);
            return null;
        }
        private List<DlmsDataParameter> createClientServerDataParamList(MetersitClientServerData clientServerData)
        {
            //Creo la lista dei parametri
            DataParametersBuilder paramListBuilder = new DataParametersBuilder();
            paramListBuilder.OpenStructure();
            paramListBuilder.AddOctetString(clientServerData.apn);  //48 caratteri
            paramListBuilder.AddOctetString(clientServerData.apnUserName); //16 caratteri
            paramListBuilder.AddOctetString(clientServerData.apnPassword); //16 caratteri
            paramListBuilder.AddOctetString(clientServerData.ipAddress); //48 caratteri
            paramListBuilder.AddOctetString(clientServerData.strPin); //5 caratteri
            paramListBuilder.AddLong((short)clientServerData.usPort);
            paramListBuilder.AddDateTime(clientServerData.dtActivationTime);
            paramListBuilder.CloseStructure();

            return paramListBuilder.Lista;
        }

        private bool updateAddressAndPort(MetersitClientServerData clientServerData, string indirizzo, ushort porta)
        {
            bool retVal = false;
            string ipAddrOctetString = StringByteHelper.EncodeAsciiStringAsOctetString(indirizzo);
            if (ipAddrOctetString != "0")  //se la conversione non riesce meglio segnalare l'errore e non inviare un indirizzo errato al device
            {
                //Aggiorno la struttura dati con i nuovi valori da spedire
                clientServerData.ipAddress = ipAddrOctetString.PadRight(96, '0');
                clientServerData.usPort = porta;
                retVal = true;
            }

            return retVal;
        }
        private bool updateApn(MetersitClientServerData clientServerData, string apn, string apnUserName, string apnPwd)
        {
            //In realtà ho gia fatto questo controllo
            if (apn == string.Empty)
                return false;
            //Aggiorno l'APN
            string apnOctetString = StringByteHelper.EncodeAsciiStringAsOctetString(apn);
            clientServerData.apn = apnOctetString.PadRight(96, '0');

            //Aggiorno l'apnUserName se è string.empty lo metto tutto a 0, ma poi deve essere string.empty anche la password
            if ((apnUserName == string.Empty) && (apnPwd == string.Empty))
            {
                clientServerData.apnUserName = "00000000000000000000000000000000";
                clientServerData.apnPassword = "00000000000000000000000000000000";
            }
            else if (apnUserName == string.Empty)
            {
                //Non posso avere apnUserName vuoto ed apn password non vuota
                return false;
            }
            else
            {
                //apnUsername != string empty e nessuna condizione su apn password
                string apnUserNameOctetString = StringByteHelper.EncodeAsciiStringAsOctetString(apnUserName);
                clientServerData.apnUserName = apnUserNameOctetString.PadRight(32, '0');
                //Aggiorno l'apnPwd se è string.empty lo metto tutto a 0
                if (apnPwd == string.Empty)
                {
                    clientServerData.apnPassword = "00000000000000000000000000000000";
                }
                else
                {
                    string apnPwdOctetString = StringByteHelper.EncodeAsciiStringAsOctetString(apnPwd);
                    clientServerData.apnPassword = apnPwdOctetString.PadRight(32, '0');
                }
            }
            return true;
        }
        private bool updatePin(MetersitClientServerData clientServerData, string strPin)
        {
            //Aggiorno il pin
            if (strPin == string.Empty)
            {
                clientServerData.strPin = "0000000000";
            }
            else
            {
                //pin troppo lungo?
                if (strPin.Length > 5)
                    return false;
                //Pin non completamente numerico?
                if (!StringByteHelper.IsDigitsOnly(strPin))
                    return false;
                string pinOctetString = StringByteHelper.EncodeAsciiStringAsOctetString(strPin);
                //Aggiorno la struttura dati con i nuovi valori da spedire
                clientServerData.strPin = pinOctetString.PadRight(10, '0');
            }
            return true;
        }

        protected override List<DlmsRequestData> Command_Reset_Event_Metrological()
        {
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            DataParametersBuilder dpb = new DataParametersBuilder();
            dpb.AddInteger(0);
            DlmsRequestData tmp = new DlmsActionRequestData(DlmsObjectId.EventLog2, DlmsMethodId.Method1, dpb.Lista);
            lRequests.Add(tmp);
            return lRequests;
        }

        protected override List<DlmsRequestData> Command_Set_Clock()
        {
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();

            //Occorre mettere il device in stato non configurato nel caso di clock molto sfasati
            DataParametersBuilder dpb = new DataParametersBuilder();
            dpb.AddLongUnsigned(0x0080); //Commuta verso modo NON CONFIGURATO indipendentemente dallo stato attuale
            DlmsActionRequestData tmp = new DlmsActionRequestData(DlmsObjectId.GlobalScript, DlmsMethodId.Method1, dpb.Lista);
            lRequests.Add(tmp);

            // Set del clock con l'ora attuale
            // Nota: la Timezone, se gestita dal meter, è già stata rimessa con il set del clock fatto nella strategia

            ClockValue TimeToSet = currentStrategy.GetTimeForSync(TimeSpan.Zero);
            string commandString = Dlms_DataManager.DateTimeToCosemString(TimeToSet);
            //Questa istruzione permette di eseguire il successivo comando anche in caso di fallimento. 
            //Serve per essere sicuri di rimettere il device in Stato Configurato
            DlmsSetRequestDataNoStop SetReq = new DlmsSetRequestDataNoStop(DlmsObjectId.Date_Time, DlmsAttributeId.Attr2, commandString);
            lRequests.Add(SetReq);

            //Si rimette il device in stato configurato 
            dpb = new DataParametersBuilder();
            dpb.AddLongUnsigned(0x0001); //Commutazione da NON CONFIGURATO a NORMALE
            tmp = new DlmsActionRequestData(DlmsObjectId.GlobalScript, DlmsMethodId.Method1, dpb.Lista);
            lRequests.Add(tmp);

            // Chiedo lo stato per essere sicuro che sia configurato
            dpb = new DataParametersBuilder();

            DlmsGetRequestData tmpr = new DlmsGetRequestData(DlmsObjectId.GasDeviceStatus, DlmsAttributeId.Attr2, dpb.Lista);
            lRequests.Add(tmpr);
            return lRequests;
        }

        protected override List<DlmsRequestData> Command_Set_PGV(string bits, UInt16 DaysWithoutComm, UInt32 TamperingAttempts)
        {
            //Il set del bit8 è possibile solo per VF >= O401 ma non per la O404. Per le successive lo scopriremo solo vivendo
            if (currentStrategy.DeviceFirmwareVersion.IsConformTo('O', 4, 0, 4))
            {
                ErrorMessage = "Set PGV not implemented for this firmware version";
                return null;
            }
            if (currentStrategy.DeviceFirmwareVersion.IsAtLeast('O', 4, 0, 1))
            {
                //Bits deve avere questo formato: xxxxxxxx1 o xxxxxxxx0 
                string UnusedBits = bits.Substring(0, bits.Length - 1).ToUpper();
                if (UnusedBits != "XXXXXXXX")
                {
                    ErrorMessage = "Set PGV error: wrong bit configuration";
                    return null;
                }
                string UsedBit = bits.Substring(bits.Length - 1);
                if (UsedBit != "0" && UsedBit != "1")
                {
                    ErrorMessage = "Set PGV error: wrong bit value";
                    return null;
                }

                //Lettura dello stato attuale dei bit della PGV
                ushort ActualPGV;
                ushort NewPGV;
                if (!(currentStrategy as Dlms_Metersit_Strategy).ReadPGV(out ActualPGV))
                {
                    ErrorMessage = "Set PGV error: reading actual PGV status";
                    return null;
                }

                List<DlmsRequestData> lRequests = new List<DlmsRequestData>();

                DataParametersBuilder dpb = new DataParametersBuilder();

                // Set del bit8  della PGV

                dpb = new DataParametersBuilder();
                if (UsedBit == "0")
                    NewPGV = (ushort)(ActualPGV & 0xFEFF);
                else
                    NewPGV = (ushort)(ActualPGV | 0x0100);

                dpb.AddLongUnsigned(NewPGV);

                lRequests.Add(new DlmsSetRequestData(DlmsObjectId.ValveConfigurationPGV, DlmsAttributeId.Attr2, dpb.Lista));

                DlmsGetRequestData tmpr = new DlmsGetRequestData(DlmsObjectId.GasDeviceStatus, DlmsAttributeId.Attr2, dpb.Lista);
                lRequests.Add(tmpr);
                return lRequests;
            }
            else
            {
                ErrorMessage = "Set PGV not implemented for this firmware version";
                return null;
            }
        }
    }
}
