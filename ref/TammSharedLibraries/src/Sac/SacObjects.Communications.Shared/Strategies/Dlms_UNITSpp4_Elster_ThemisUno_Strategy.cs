using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PersistentStore;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using SharedDataStore;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;
using SACObjects.Abstractions.SharedHelpers;

namespace SACObjects.Communications.Strategies
{
    public class Dlms_UNITSpp4_Elster_ThemisUno_Strategy : Dlms_UNITSpp4_Strategy
    {
        public Dlms_UNITSpp4_Elster_ThemisUno_Strategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            // In assenza di indicazioni diverse dal costruttore o dall'esperienza lascio i valori della strategia UNI/TS standard
            //base.MAX_DAYS_NUMBER_PER_REQUEST_OF_DAY = 13;
            //base.MAX_NUMBER_Of_BLOCKS_PER_DOWNLOAD_SESSION = 500;
            _Protocol.InactivityTimeouts.WaitingHeader = TimeSpan.FromSeconds(20);
            protocol.InvokeIdCheck = true;
            BaseDataMan = new Dlms_UNITSpp4_Elster_ThemisUno_DataManager(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ);
            //ConfigurationRequired = true;
            ForceAskStatusValve = true;
        }

        protected override UniTsCommandsFromMDM SpecificCommandHandler
        {
            get
            {
                return new Elster_ThemisUno_UniTs_CommandsFromMDM(this);
            }
        }

        protected override bool ExecuteStandardStrategy(IStrategyResult sr)
        {
            bool someDataCollected = false;

            // Prima di tutto leggo le misure giornaliere
            someDataCollected |= AskDbases(sr);

            // Aggiusto il clock
            someDataCollected |= AdjustClockUNIXAndTMZ(sr);
        
            // Eventi
            if (MetrologicalEventReadRequired)
            { 
                someDataCollected |= AskAllEventLogs(sr);
            }
            else
                LoggerManager.Debug("ID {0} - Events skipped", sr.IDTLT);

            // Periodiche    
            AskForPeriodicData(sr, ref someDataCollected);

            return someDataCollected;
        }

        /// <summary>
        /// Simile a quella principale, solo che se si ottiene un errore (caso -1) si continuano a chiedere gli altri blocchi. Infatti il ThemisUno
        /// restituisce errore (TemporaryFailure) invece di array vuoto se non ci sono eventi (per esempio a seguito del reset del registro eventi)
        /// </summary>
        /// <param name="logProfileId"></param>
        /// <param name="CounterId"></param>
        /// <param name="FromEventCode"></param>
        /// <param name="ToEventCode"></param>
        /// <returns></returns>
        protected override List<MeterEvent> ReadEventsBlock(DlmsObjectId logProfileId, DlmsObjectId CounterId, object FromEventCode, object ToEventCode)
        {
            System.Xml.XmlDocument docResponse;
            int iArrayElements = AskXmlFor(logProfileId, CounterId, FromEventCode, ToEventCode, out docResponse);
            if (iArrayElements == -999)
            {
                LoggerManager.Warn("ID {0} - No answer to event request", anagrafica.IDTLT);
                return null;
            }
            if (iArrayElements == -998)
            {
                LoggerManager.Warn("ID {0} - Received answer for Event request is NOT an array!", anagrafica.IDTLT);
                // E' arrivato un errore ma continuo a chiedere gli altri blocchi
                return new List<MeterEvent>();
            }
            if (iArrayElements < 0)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - Received data access error: {(DlmsResult)(-iArrayElements)}");
                // E' arrivato un errore ma continuo a chiedere gli altri blocchi
                return new List<MeterEvent>();
            }
            if (iArrayElements == 0)
            {
                LoggerManager.Warn("ID {0} - No more events found", anagrafica.IDTLT);
                return new List<MeterEvent>(); 
            }
            LoggerManager.Debug("ID {0} - Received {1} event(s)", anagrafica.IDTLT, iArrayElements);
            List<MeterEvent> lme = ThisDataManager.EventLogsImmediateExtract(logProfileId, docResponse, anagrafica.IDTLT);
            if (lme == null || !lme.Any())
                return null;
            return lme;
        }

        protected override UInt32? FrameCounterReadLocal()
        {
            return null;    //Il dispositivo non risponde con i NAK quindi meglio procedere con la lettura da remoto
        }

        #region Clock

        // Clock (0-0:1.0.0.255) direttamente dal manuale:
        // Attribute 2 contains the local time of the device, together with the total deviation to UTC, and the status.
        // During the clock reading, the deviation has the same value as attribute 3, meaning for Italy, +60 for normal time and +120 during DSTtime.
        private bool AdjustClockUNIXAndTMZ(IStrategyResult sr)
        {
            bool someDataCollected = false;
            DateTime UtcTimeOfSend = DateTime.UtcNow;
            object obj;
            ClockValue TimeDevice;
            if (!AskValue(DlmsObjectId.Date_Time, DlmsAttributeId.Attr2, out obj))                
                return false;
            DateTime UtcTimeOfReceive = DateTime.UtcNow;
            TimeDevice = Dlms_DataManager.CosemOctetStringToClockValue((byte[])obj);
            TimeSpan NetLag = TimeSpan.FromTicks((UtcTimeOfReceive - UtcTimeOfSend).Ticks / 2);
            if (NetLag > TimeSpan.FromSeconds(5))   //se il ritardo è troppo lungo è sicuramente dovuto a qualche problema di rete
                NetLag = TimeSpan.Zero;             //meglio trascurarne gli effetti

            DateTime UtcTimeOfSync = UtcTimeOfReceive - NetLag;

            //Calcolo dell'orario UTC del dispositivo a partire dalla sua deviazione e ora legale        
            DateTime DeviceUTC = TimeDevice.IsLegal? (TimeDevice.When.AddMinutes(-(TimeDevice.Gmt*60+60))) : (TimeDevice.When.AddMinutes(-(TimeDevice.Gmt*60)));

            // Nota: il Device che viene usato all'interno di ConvertDeviceToUTC è UTC
            TimeSpan ClockOffset = ThisDataManager.BaseTime.ConvertDeviceToUTC(DeviceUTC) - UtcTimeOfSync;
            sr.MeterInfo.ClockDisplacement = ClockOffset.TotalSeconds;

            if (!GestoreClock.SetConditionedClock(ClockOffset, NetLag, ClockHandler.AdjustPolicy.IfNeededLimited))
            {
                sr.DiagnosticInformation.Add(MeterDiag.Disallineamento_clock);                
                someDataCollected= true;
            }
            else
                someDataCollected = false;

            // Controllo che la TMZ sia coerente con quella in anagrafica e nel caso la cambio
            CheckTMZ(TimeDevice);

            return someDataCollected;

        }


   
        protected override bool CheckTMZ(ClockValue cvDeviceTime)
        {    // Gmt è la deviazione da UTC senza il DTS 
            if (cvDeviceTime.Gmt == Dlms_DataManager.NOT_SPECIFIED_GMT_DEVIATION)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Device clock deviation undefined: assuming the anagrafica value");
                cvDeviceTime.Gmt = ThisDataManager.BaseTime.RemoteTMZ;
            }
            else
            {
                if (cvDeviceTime.Gmt != ThisDataManager.BaseTime.RemoteTMZ)
                {
                    LoggerManager.Info($"ID {anagrafica.IDTLT} - Incorrect device timezone found: {cvDeviceTime.Gmt}. Setting the anagrafica value: {ThisDataManager.BaseTime.TMZ}");
                    cvDeviceTime.Gmt = ThisDataManager.BaseTime.RemoteTMZ;
                    return SetTMZ(cvDeviceTime);
                }
            }
            return true;
        }

        /// Calcolo dell'attributo 3 del Clock secondo UNI/TS (+120 in ora legale)
        public override Int16 GetTimeZone(ClockValue cv)
        {
            return GetTimeZoneAsDeviation(cv);
        }

        #endregion

        #region Periodiche

        /// <summary>
        /// Metodo per la selezione degli OBIS da leggere con la periodiche veloci (ogni PUPD giorni)
        /// </summary>
        /// <param name="EntitiesToRead"></param>
        protected override void SetCustomEntitiesForPeriodicInformationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            EntitiesToRead.AddRange(BatteriesResidualInfoGroup);
            EntitiesToRead.Add((DlmsObjectId.GSM_Diagnostic, DlmsAttributeId.Attr6));
            EntitiesToRead.AddRange(ValveInfoGroup);
        }

        #endregion

        #region firmware
        protected override uint GetImageBlockSize()
        {
            LoggerManager.Debug("ID {0} - Image block size is fixed for ThamisUno devices", anagrafica.IDTLT);
            return 200; // fixed value for ThamisUno
        }

        protected override byte[] BuildImageIdentifier(string KDL, string Hash, string ActivationDate)
        {
            return BuildImageIdentifierStd3(KDL, Hash, ActivationDate);
        }

        protected override string FirmwareActivationDate(DateTime ActivationDate)
        {
            //Concatenazione di Data (Date) e Ora (Time) ma senza i centesimi
            byte UNITS_day_of_week = Dlms_DataManager.GetUniTsDayOfWeek(ActivationDate.DayOfWeek);
            return Dlms_DataManager.DateToCosemString(ActivationDate.Year, ActivationDate.Month, ActivationDate.Day, UNITS_day_of_week) + Dlms_DataManager.TimeToCosemString(ActivationDate.TimeOfDay).Substring(0, 6);
        }

        #endregion
        // ==========================================================================================================================
        // ===                                                                                                                    ===
        // ===                                                   C O M M A N D S                                                  ===
        // ===                                                                                                                    ===
        // ==========================================================================================================================
        public class Elster_ThemisUno_UniTs_CommandsFromMDM : UniTsCommandsFromMDM
        {
            public Elster_ThemisUno_UniTs_CommandsFromMDM(DlmsBaseStrategy strategy) : base(strategy) { }

            protected override List<DlmsRequestData> Command_RifTel10(string tipo, string indirizzo, ushort porta)
            {
                List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
                if (tipo == "GPRS")
                {
                    //ThemisUno vuole un array di un solo elemento OCTET-STRING e non VISIBLE-STRING come previsto dallo standard UNI/TS
                    string newDestination = string.Format("{0}:{1}", indirizzo, porta);
                    DataParametersBuilder dataParameter = new DataParametersBuilder();
                    dataParameter.OpenArray();
                    dataParameter.AddOctetString(Encoding.ASCII.GetBytes(newDestination));
                    dataParameter.CloseArray();

                    lRequests.Add(new DlmsSetRequestData(DlmsObjectId.AutoConnect, DlmsAttributeId.Attr6, dataParameter.Lista));

                    return lRequests;
                }
                return null;
            }

            /// <summary>
            /// Porta il Disconnect Control nello stato Disconnected
            /// </summary>
            /// <param name="mcr"></param>
            /// <returns></returns>
            private List<DlmsRequestData> DisconnectControl_Disconnessione(PreProtected_DisconnectControl mcr)
            {
                List<DlmsRequestData> lRequests = new List<DlmsRequestData>();

                //Prima devo settare l'attributo 2 che invoca lo script e poi l'attributo 4 che imposta la data di chiusura 
                Dlms_UNITSpxx_DataManager.DlmsScript script = new Dlms_UNITSpxx_DataManager.DlmsScript("0.0.10.0.106.255", (UInt16)(mcr.ClosingWithSnapshot ? 3 : 1));
                lRequests.Add(new DlmsSetRequestData(DlmsObjectId.DisconnectControlSchedule, DlmsAttributeId.Attr2, script.AsParametersList));

                List<DlmsDataParameter> x = Dlms_UNITS_Strategy.BuildParametersForActivationDate(mcr.ActivationDate);
                lRequests.Add(new DlmsSetRequestData(DlmsObjectId.DisconnectControlSchedule, DlmsAttributeId.Attr4, x));
                return lRequests;
            }

            /// <summary>
            /// Porta il Disconnect Control nello stato Ready_for_connection
            /// </summary>
            /// <param name="mcr"></param>
            /// <returns></returns>
            private List<DlmsRequestData> DisconnectControl_Riconnessione(PreProtected_DisconnectControl mcr)
            {
                List<DlmsRequestData> lRequests = new List<DlmsRequestData>();

                //Remote reconnection  of the valve
                Dlms_UNITSpxx_DataManager.DlmsScript script = new Dlms_UNITSpxx_DataManager.DlmsScript("0.0.10.0.106.255", 2);
                lRequests.Add(new DlmsSetRequestData(DlmsObjectId.DisconnectControlSchedule, DlmsAttributeId.Attr2, script.AsParametersList));

                List<DlmsDataParameter> x = BuildParametersForActivationDate(mcr.ActivationDate);
                lRequests.Add(new DlmsSetRequestData(DlmsObjectId.DisconnectControlSchedule, DlmsAttributeId.Attr4, x));

                //Ending date and time for the time interval of the valve reconnection
                DataParametersBuilder dpb = new DataParametersBuilder();
                dpb.Add((UInt16)(mcr.OpenValidityTime == 0 ? 0xFFFF : mcr.OpenValidityTime));
                lRequests.Add(new DlmsSetRequestData(DlmsObjectId.OpeningCommandDurationValidity, DlmsAttributeId.Attr2, dpb.Lista));

                return lRequests;
            }

            /// <summary>
            /// Abilita la connessione con password (da stato Ready_for_connection, vedi note)
            /// </summary>
            /// <param name="mcr"></param>
            /// <returns></returns>         
            private List<DlmsRequestData> DisconnectControl_ConnessioneConPassword(PreProtected_DisconnectControl mcr)
            {   
                // Nota 1) Con apertura con password qui s'intende che una volta che si riporta lo stato in ready_for_connection, per aprire la valvola                              
                // non basta premere il pulsante sul misuratore ma occorre anche mettere la password (appare sul display appena si preme il bottone).                                 
                // Non c'è invece la possibilità di portare il misuratore nello stato ready_for_connection tramite password. E' solo il SAC che lo mette in quello stato.  
                                         
                // Nota 2) Per poter abilitare con password occorre che il bit 7 del Valve Configuretion PGV (0-0:94.39.3.255) sia ad 1
                // Non è previsto nessun comando che lo setti da remoto, per ora si può fare solo in locale con la sonda

                if (mcr.ActivationDate > DateTime.Now)
                {
                    LoggerManager.Warn("ID {0} - Disconnection and password enabled reconnection cannot be scheduled in the future for the ThemisUNO", mcr.IDTLT);
                    return null;
                }

                List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
                DataParametersBuilder dpb = new DataParametersBuilder();

                // Disconnetto la valvola
                lRequests.AddRange(DisconnectControl_Disconnessione(mcr));

                //Abilito la riconnessione tramite password
                dpb = new DataParametersBuilder();
                string password = (!string.IsNullOrEmpty(mcr.Password) && mcr.Password.Length >= 4) ? mcr.Password.Substring(0, 4) : "0000";
                ushort pass;
                ushort.TryParse(password, out pass);
                dpb.Add(pass);
                lRequests.Add(new DlmsSetRequestData(DlmsObjectId.ValveEnablePassword, DlmsAttributeId.Attr2, dpb.Lista));

                // Riabilito 
                lRequests.AddRange(DisconnectControl_Riconnessione(mcr));

                return lRequests;
            }

            // Non posso applicare la CF9 perchè le compact frame non sono ufficialmente supportate (comunque da una prova il misuratore ha risposto con successo a una cf9
            // ma non ha disconnesso la valvola...)
            public override List<DlmsRequestData> Command_DisconnectControl(PreProtected_DisconnectControl mcr)
            {
                List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
                DataParametersBuilder dpb = new DataParametersBuilder();
                try
                {
                    switch (mcr.Operation.ToUpper())
                    {
                        case "CC":
                            //Comando chiusura                           
                            lRequests.AddRange(DisconnectControl_Disconnessione(mcr));
                            break;
                        case "AR":
                            //Abilita riapertura                           
                            lRequests.AddRange(DisconnectControl_Riconnessione(mcr));
                            break;
                        case "CAP":
                             //Abilita riapertura con password
                             lRequests.AddRange(DisconnectControl_ConnessioneConPassword(mcr));
                            break;
                        default:
                            LoggerManager.Warn("ID {0} - Command '{1}' not implemented", mcr.IDTLT, mcr.Operation.ToUpper());
                            lRequests = null;
                            break;
                    }
                }
                catch (Exception ex)
                {
                    LoggerManager.Error("Exception {0} - Message {1}", ex, ex.Message);
                    lRequests = null;
                }
                return lRequests;
            }
        }
    }
}
