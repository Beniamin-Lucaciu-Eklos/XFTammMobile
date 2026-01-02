using PersistentStore;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class Dlms_UNITSpp4_DRESSER_Strategy : Dlms_UNITSpp4_Strategy
    {
        public Dlms_UNITSpp4_DRESSER_Strategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            // In assenza di indicazioni diverse dal costruttore o dall'esperienza lascio i valori della strategia UNI/TS standard
            //base.MAX_DAYS_NUMBER_PER_REQUEST_OF_DAY = 13;
            //base.MAX_NUMBER_Of_BLOCKS_PER_DOWNLOAD_SESSION = 500;
            MAX_NUMBER_OF_EVENTS_PER_REQUEST = 50; // Da prove sembra che il Dresser abbia difficoltà a leggere 64 eventi metrologici
            _Protocol.InactivityTimeouts.WaitingHeader = TimeSpan.FromSeconds(20);
            protocol.InvokeIdCheck = true;
            DeviceFirmwareVersion = new DresserFirmwareVersion(anagrafica.VF);
            BaseDataMan = new Dlms_UNITSpp4_DRESSER_DataManager(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ);
            //ConfigurationRequired = true;
            ForceAskStatusValve = true;
        }

        protected override UniTsCommandsFromMDM SpecificCommandHandler
        {
            get
            {
                return new Dresser_GSM_UniTs_CommandsFromMDM(this);
            }
        }

        protected override bool ExecuteStandardStrategy(IStrategyResult sr)
        {
            bool someDataCollected = false;
            if (DeviceFirmwareVersion.IsUnknown)
                AskForMeterConfigurationParameters(sr, ref someDataCollected);
            someDataCollected |= AskDbases(sr);                 // Prima di tutto leggo le misure giornaliere
            someDataCollected |= AdjustClockUNIXAndTMZ(sr);     // Aggiusto il clock
            if (MetrologicalEventReadRequired)                  // Eventi
                someDataCollected |= AskAllEventLogs(sr);
            else
                LoggerManager.Debug($"ID {sr.IDTLT} - Events skipped");
            AskForPeriodicData(sr, ref someDataCollected);      // Periodiche   

            //Spostato la richiesta dello stato valvola nelle periodiche. (Veniva richiesto sempre.) da chiedere a Simone
            //AskForValveState(sr, ref someDataCollected);        // Da Fare - Come mai nel Dresser lo stato della valvola viene chiesto sempre?
            return someDataCollected;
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
            DateTime DeviceUTC = TimeDevice.IsLegal ? (TimeDevice.When.AddMinutes(-(TimeDevice.Gmt * 60 + 60))) : (TimeDevice.When.AddMinutes(-(TimeDevice.Gmt * 60)));

            // Nota: il Device che viene usato all'interno di ConvertDeviceToUTC è UTC
            TimeSpan ClockOffset = ThisDataManager.BaseTime.ConvertDeviceToUTC(DeviceUTC) - UtcTimeOfSync;
            sr.MeterInfo.ClockDisplacement = ClockOffset.TotalSeconds;

            if (!GestoreClock.SetConditionedClock(ClockOffset, NetLag, ClockHandler.AdjustPolicy.IfNeededLimited))
            {
                sr.DiagnosticInformation.Add(MeterDiag.Disallineamento_clock);
                someDataCollected = true;
            }
            else
                someDataCollected = false;

            // Controllo che la TMZ sia coerente con quella in anagrafica e nel caso la cambio
            CheckTMZ(TimeDevice);

            return someDataCollected;

        }

        protected override bool CheckTMZ(ClockValue cvDeviceTime)
        {
            // Gmt è la deviazione da UTC senza il DTS 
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

        /// <summary>
        /// Metodo per la selezione degli OBIS da leggere con la periodiche veloci (ogni PUPD giorni)
        /// </summary>
        /// <param name="EntitiesToRead"></param>
        protected override void SetCustomEntitiesForPeriodicInformationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            EntitiesToRead.Add((DlmsObjectId.BatteryResidual, DlmsAttributeId.Attr2));
            EntitiesToRead.AddRange(PgvInfoGroup);
            EntitiesToRead.AddRange(ValveInfoGroup);
        }

        #region firmware

        protected override uint GetImageBlockSize()
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Image block size is fixed for Dresser devices");
            return 768; // fixed value for Dresser
        }

        protected override byte[] BuildImageIdentifier(string KDL, string Hash, string ActivationDate)
        {
            return BuildImageIdentifierStd2(KDL, Hash, ActivationDate);
        }

        protected override StatoComando ImageVerify()
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Explicit verification not available on DRESSER device");
            return StatoComando.InProgress;
        }

        protected override StatoComando ImageActivate()
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Explicit activation not available on DRESSER device");
            return StatoComando.Ok;
        }

        protected override StatoComando ImageTransferNotInit(ref string DownloadStep, string firmwareSignature, uint firmwareFileLength, DateTime ActivationDate, string firmwareFileName, DlmsDownloadMode mode, string RealSize)
        {
            //Se versione < A208 devo saltare il controllo perchè lo status viene messo a 01 solo alla ricezione del primo pacchetto e 
            // quindi si entrerebbe in un loop senza fine
            if (DeviceFirmwareVersion.IsAtLeast(208))     //Se >= A208 seguo la normale strategia
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - VF>207, ImageTransferNotInitiate");
                return ImageTransferNotInitiated(ref DownloadStep, firmwareSignature, firmwareFileLength, ActivationDate, RealSize);
            }
            else                                   //(VF<208)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - VF<208, ImageTransferInitiate");
                return ImageTransferInitiated(ref DownloadStep, firmwareFileLength, firmwareFileName, mode);
            }
        }

        #endregion

        #region comandi
        public class Dresser_GSM_UniTs_CommandsFromMDM : UniTsCommandsFromMDM
        {
            public Dresser_GSM_UniTs_CommandsFromMDM(DlmsBaseStrategy strategy) : base(strategy) { }

            protected override List<DlmsRequestData> Command_RifTel10(string tipo, string indirizzo, ushort porta)
            {
                List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
                if (tipo == "GPRS")
                {
                    //ThemisUno vuole un array di un solo elemento OCTET-STRING e non VISIBLE-STRING come previsto dallo standard UNI/TS
                    string newDestination = $"{indirizzo}:{porta}";
                    DataParametersBuilder dataParameter = new DataParametersBuilder();
                    dataParameter.OpenArray();
                    dataParameter.AddOctetString(Encoding.ASCII.GetBytes(newDestination));
                    dataParameter.CloseArray();

                    lRequests.Add(new DlmsSetRequestData(DlmsObjectId.AutoConnect, DlmsAttributeId.Attr6, dataParameter.Lista));

                    return lRequests;
                }
                return null;
            }

            #region comandi gestione valvola
            enum DisconnectControlScriptId
            {
                Close = 1,
                Open = 2,
                CloseWithsnapshot = 3
            }
            /// <summary>
            /// Predispone azione ed orario di effettuazione
            /// </summary>
            /// <param name="selector">Selettore dell'azione</param>
            /// <param name="timestamp">Orario di effettuazione</param>
            /// <returns></returns>
            private List<DlmsRequestData> SetDisconnectControlSchedule(DisconnectControlScriptId selector, DateTime timestamp)
            {
                Dlms_UNITSpxx_DataManager.DlmsScript script = new Dlms_UNITSpxx_DataManager.DlmsScript("0.0.10.0.106.255", (UInt16)selector);

                List<DlmsRequestData> result = new List<DlmsRequestData>();
                result.Add(new DlmsSetRequestData(DlmsObjectId.DisconnectControlSchedule, DlmsAttributeId.Attr2, script.AsParametersList));

                DataParametersBuilder dpb = new DataParametersBuilder();
                dpb.OpenArray();
                dpb.OpenStructure();
                dpb.AddOctetString(Dlms_DataManager.TimeToCosemString(timestamp.TimeOfDay));
                byte UNITS_day_of_week = Dlms_DataManager.GetUniTsDayOfWeek(timestamp.DayOfWeek);
                dpb.AddOctetString(Dlms_DataManager.DateToCosemString(timestamp.Year, timestamp.Month, timestamp.Day, UNITS_day_of_week));
                dpb.CloseStructure();
                dpb.CloseArray();
                result.Add(new DlmsSetRequestData(DlmsObjectId.DisconnectControlSchedule, DlmsAttributeId.Attr4, dpb.Lista));
                return result;
            }
            private DlmsRequestData SetPIN(string pin)
            {
                string password = (!string.IsNullOrEmpty(pin) && pin.Length >= 4) ? pin.Substring(0, 4) : "0";
                ushort pass;
                ushort.TryParse(password, System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture, out pass);
                DataParametersBuilder dpb = new DataParametersBuilder();
                dpb.Add(pass);
                return new DlmsSetRequestData(DlmsObjectId.ValveEnablePassword, DlmsAttributeId.Attr2, dpb.Lista);
            }
            private DlmsRequestData SetOpeningCommandDurationValidation(int hours_of_validity)
            {
                //Ending date and time for the time interval of the valve reconnection
                DataParametersBuilder dpb = new DataParametersBuilder();
                dpb.Add((UInt16)(hours_of_validity == 0 ? 0xFFFF : hours_of_validity));
                return new DlmsSetRequestData(DlmsObjectId.OpeningCommandDurationValidity, DlmsAttributeId.Attr2, dpb.Lista);
            }
            #endregion

            /// <summary>
            /// Porta il Disconnect Control nello stato Disconnected
            /// </summary>
            /// <param name="mcr"></param>
            /// <returns></returns>
            private List<DlmsRequestData> DisconnectControl_Disconnessione(PreProtected_DisconnectControl mcr)
            {
                List<DlmsRequestData> result = new List<DlmsRequestData>();
                result.AddRange(SetDisconnectControlSchedule((mcr.ClosingWithSnapshot ? DisconnectControlScriptId.CloseWithsnapshot : DisconnectControlScriptId.Close), mcr.ActivationDate));
                result.Add(SetPIN(mcr.Password));
                return result;
            }

            /// <summary>
            /// Porta il Disconnect Control nello stato Ready_for_connection
            /// </summary>
            /// <param name="mcr"></param>
            /// <returns></returns>
            private List<DlmsRequestData> DisconnectControl_Riconnessione(PreProtected_DisconnectControl mcr)
            {
                //NOTA  Simone ==================================================================================
                //Il comando di apertura non prevederebbe la necessità di impostatre il PIN. Il dispositivo invece pare richiederla sempre se il bit della PGV lo richiede
                //Per far bene andrebbe:
                // 1) Letta la PGV
                // 2) Resettato il bit che richiede l'inserimento del PIN
                // 3) Scritta la nuova PGV (se diversa da quella letta)
                //===============================================================================================
                //Per ora meglio soprassedere in attesa di verifiche sul comportamento effettivo del meter

                return DisconnectControl_ReadyFroReconnection(mcr);
            }
            private List<DlmsRequestData> DisconnectControl_ReadyFroReconnection(PreProtected_DisconnectControl mcr)
            {
                // Le versioni < 208 hanno un bug per cui la riconnessione non controlla lo schedule ma viene effettuata immediatamente
                if ((mcr.ActivationDate > DateTime.Now) && !currentStrategy.DeviceFirmwareVersion.IsAtLeast(208))
                {
                    LoggerManager.Warn($"ID {mcr.IDTLT} - Reconnection cannot be scheduled in the future for this VF");
                    return null;
                }
                List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
                lRequests.AddRange(SetDisconnectControlSchedule(DisconnectControlScriptId.Open, mcr.ActivationDate));
                lRequests.Add(SetPIN(mcr.Password));
                lRequests.Add(SetOpeningCommandDurationValidation(mcr.OpenValidityTime));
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

                //NOTA  Simone ==================================================================================
                //Il comando prevederebbe la necessità di impostatre il PIN. Il dispositivo pare richiederlo sempre se il bit della PGV lo richiede
                //Quindi per fare bene andrebbe
                // 1) Letta la PGV
                // 2) Settato il bit che richiede l'inserimento del PIN
                // 3) Scritta la nuova PGV (se diversa da quella letta)
                //===============================================================================================
                //Per ora meglio soprassedere in attesa di verifiche sul comportamento effettivo del meter

                return DisconnectControl_ReadyFroReconnection(mcr);
            }

            // Non posso applicare la CF9 perchè le compact frame non sono ufficialmente supportate (comunque da una prova il misuratore ha risposto con successo a una cf9
            // ma non ha disconnesso la valvola...)
            public override List<DlmsRequestData> Command_DisconnectControl(PreProtected_DisconnectControl mcr)
            {
                List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
                try
                {
                    switch (mcr.Operation.ToUpper())
                    {
                        case "CC":        //Comando chiusura          
                            lRequests.AddRange(DisconnectControl_Disconnessione(mcr));
                            break;
                        case "AR":        //Abilita riapertura
                            lRequests.AddRange(DisconnectControl_Riconnessione(mcr));
                            break;
                        case "ARP":       //Abilita riapertura con password
                            lRequests.AddRange(DisconnectControl_ConnessioneConPassword(mcr));
                            break;
                        case "CAP":
                            //Chiude la valvola e l'abilita con password. Per i limiti del misuratore che non può gestire più comandi
                            //valvola alla volta, il comando non è stato implementato (altrimenti la valvola rimane aperta)
                            LoggerManager.Warn($"ID {mcr.IDTLT} - Command '{mcr.Operation.ToUpper()}' not implemented");
                            lRequests = null;
                            break;
                        default:
                            LoggerManager.Warn($"ID {mcr.IDTLT} - Command '{mcr.Operation.ToUpper()}' not implemented");
                            lRequests = null;
                            break;
                    }
                }
                catch (Exception ex)
                {
                    LoggerManager.Error($"ID {mcr.IDTLT} - Message {ex.Message}");
                    lRequests = null;
                }
                return lRequests;
            }

        }
        #endregion

        public override void End()
        {
            if (DeviceFirmwareVersion.IsAtLeast(208))
            {
                base.End();
            }
            else
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} - End strategy without release association");
                _Protocol.EndSession(true);
            }
        }
    }
}
