using PersistentStore;
using SACObjects.Abstractions;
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
    public class Dlms_UNITSpp4_Meteritalia_Strategy : Dlms_UNITSpp4_Strategy
    {
        public Dlms_UNITSpp4_Meteritalia_Strategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new Dlms_UNITSpp4_Meteritalia_DataManager(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ);
            // come da email di F. Forapani all'interno del Ticket#2017050501000109
            // ..."quando il contatore, con i suoi buffer a disposizione e in base ai dati richiesti, riesce a rispondere solamente con il contenuto di 10giorni se si fanno richieste di tipo "profile generic", o di 14 se si fanno richieste storiche tramite "compact frame 14"
            // In questo caso il SAC utilizza richieste "profile generic"."
            base.MAX_DAYS_NUMBER_PER_REQUEST_OF_DAY = 10;
            base.MaxNumberOfBlocksPerDownloadSession = 2500; //esteso per download firmware su richiesta Vincenzi Luca in telefonata del 18/02/2016 16:10
            protocol.InactivityTimeouts.WaitingHeader = TimeSpan.FromSeconds(20); //incremento tempo di timeout in attesa richieste su richiesta di Francesco Forapani del 01/04/2016 15:26
            base.IsGetWithListSupported = false;
            GetDlmsFullObjectForActualDevice = GetDlmsFullObject_MeterItalia;
            PUBLIC_ASSOCIATION_ACTIVE_DURING_PRESTABILISHED = false;
            DeviceFirmwareVersion = new MeteritaliaFirmwareVersion(anagrafica.VF);
            blockRequestHelper.maxDaysNumberPerRequestOfDay = MAX_DAYS_NUMBER_PER_REQUEST_OF_DAY;
        }

        /// <summary>
        /// Recupera informazioni sull'oggetto DLMS cercando prima tra le proprietà specifiche del MeterItalia e poi, se non trovate, tra quelle di default
        /// </summary>
        /// <param name="oId">Identificatore dell'oggetto DLMS</param>
        /// <returns>Oggetto che contiene le proprietà dell'OBIS code richiesto</returns>
        protected DlmsFullObject GetDlmsFullObject_MeterItalia(DlmsObjectId oId)
        {
            DlmsObjectProperties objProp = DlmsObjectInfo_MeterItalia.GetInfo(oId);
            if (objProp != null)
            {
                return new DlmsFullObject(oId, objProp);
            }
            return base.GetDlmsFullObject_Default(oId);
        }

        protected override UniTsCommandsFromMDM SpecificCommandHandler
        {
            get
            {
                return new MeterItalia_UniTs_CommandsFromMDM(this);
            }
        }

        #region Periodiche

        /// <summary>
        /// Selezione degli OBIS da leggere con la periodica.
        /// </summary>
        /// <param name="EntitiesToRead"></param>
        protected override void SetCustomEntitiesForPeriodicInformationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            EntitiesToRead.Add((DlmsObjectId.BatteryResidual, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.GSM_Diagnostic, DlmsAttributeId.Attr6));
            //EntitiesToRead.Add((DlmsObjectId.AntiFraudTotalizer, DlmsAttributeId.Attr2));
            //EntitiesToRead.Add((DlmsObjectId.SynchronizationRegister, DlmsAttributeId.Attr2));
            //EntitiesToRead.Add((DlmsObjectId.EventCounter, DlmsAttributeId.Attr2));
            //EntitiesToRead.AddRange(ValveInfoGroup);    //Probabile tempo perso: la eseguirei sotto condizione di non avere già lo stato della valvola ma questa informazione non è qui disponibile
        }

        protected override void AskForMeterConfigurationParameters(IStrategyResult sr, ref bool bResultFilled)
        {
            base.AskForMeterConfigurationParameters(sr, ref bResultFilled);
            try
            {
                if (DeviceFirmwareVersion.IsAtLeast(3, 5, 04, 03))           //In generale però penso sia meglio adeguare immediatamente la strategia se trovo cambiamenti
                {
                    LoggerManager.Info($"ID {anagrafica.IDTLT} - Firmware version Greater or equal than the 35.0403. Bit5 requested");
                    AskValue(DlmsObjectId.New_Meteritalia_Behavior, DlmsAttributeId.Attr2, out object obj);
                    int behaviour = Convert.ToInt32(obj);
                    LoggerManager.Info($"ID {anagrafica.IDTLT} - behaviour is {behaviour:X4}");
                    if ((behaviour & 0x10) == 0)
                    {
                        DlmsResult esito = SendValue(DlmsObjectId.New_Meteritalia_Behavior, DlmsAttributeId.Attr2, behaviour | 0x10);
                        if (esito != DlmsResult.Success)
                            LoggerManager.Warn($"ID {anagrafica.IDTLT} - Error setting new behaviour: {esito}");
                    }
                }
                else
                    LoggerManager.Info($"ID {anagrafica.IDTLT} - Firmware version less than 35.0403");
            }
            finally
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Checked New meter behavior");
            }
        }

        //Parametri di configurazione da leggere ogni PUPP giorni con le periodiche (lunghe)
        protected override void SetCustomEntitiesForPeriodicConfigurationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            base.SetCustomEntitiesForPeriodicConfigurationRead(EntitiesToRead);
            EntitiesToRead.Add((DlmsObjectId.AutoConnect, DlmsAttributeId.Attr5));
        }

        public override void End()
        {
            try
            {
                LoggerManager.Debug("ID {0} - Custom end session via Global Script", anagrafica.IDTLT);
                DataParametersBuilder paramBuilder = new DataParametersBuilder();
                paramBuilder.AddLongUnsigned(303);
                MethodInvoke(DlmsObjectId.GlobalScript, DlmsMethodId.Method1, paramBuilder.Lista);
            }
            catch (Exception ex)
            {
                LoggerManager.Error("ID {0} - Exception {1}", ex, anagrafica.IDTLT, ex.Message);
            }
            _Protocol.EndSession(true);
        }

        #endregion

        #region Aggiornamento firmware

        //Come da mail di Kumar Ashesh di giovedì 18/02/2016 10:19
        protected override byte[] BuildImageIdentifier(string KDL, string Hash, string ActivationDate)
        {
            return BuildImageIdentifierStd2(KDL, Hash, ActivationDate);
        }

        //Avendo inserito un nuovo metodo nella classe 'padre' riscrivo qui il metodo della classe 'nonno' usato durante le prove
        protected override uint GetImageBlockSize()
        {
            LoggerManager.Warn("ID {0} - Used default image block size of {1} bytes", anagrafica.IDTLT, FIRMWARE_BLOCK_SIZE);
            return FIRMWARE_BLOCK_SIZE;
        }

        protected override bool image_transfer_initiated()
        {
            System.Threading.Thread.Sleep(10000);   //Ritardo di 10 secondi richiesto da MeterItalia (Vincenzi Luca) con mail del 23 febbraio 2016 16:23
            return true;
        }

        //Modifica come da mail di Vincenzi Luca di venerdì 26/02/2016 11:03
        protected override StatoComando ImageVerify()
        {
            return StatoComando.InProgress;
        }

        //Modifica come da mail di Vincenzi Luca di giovedì 18/02/2016 15:36
        protected override StatoComando ImageActivate()
        {
            return StatoComando.Ok;
        }

        #endregion

        protected override UInt32? FrameCounterReadLocal()
        {
            return null; // Richiesta esplicita Frame Counter al meter
        }

        public override List<DlmsDataParameter> SetDisconnectControl(string Operation, bool ClosingWithSnapshot, DateTime ActivationDate, string Password, UInt16 OpenValidityTime)
        {
            if (DeviceFirmwareVersion.IsAtLeast(3, 5, 04, 03))
                return BaseDisconnectControl(Operation, ClosingWithSnapshot, ActivationDate.ToUniversalTime(), Password, OpenValidityTime);

            return UpdatePastImplementationDatesDisconnectControl(Operation, ClosingWithSnapshot, ActivationDate, Password, OpenValidityTime);
        }

        public List<DlmsDataParameter> BaseDisconnectControl(string Operation, bool ClosingWithSnapshot, DateTime ActivationDate, string Password, UInt16 OpenValidityTime)
        {
            return base.SetDisconnectControl(Operation, ClosingWithSnapshot, ActivationDate.ToUniversalTime(), Password, OpenValidityTime);
        }

        private List<DlmsDataParameter> UpdatePastImplementationDatesDisconnectControl(string Operation, bool ClosingWithSnapshot, DateTime ActivationDate, string Password, UInt16 OpenValidityTime)
        {
            if (ActivationDate.TimeOfDay == TimeSpan.Zero)
                ActivationDate += TimeSpan.FromHours(1);
            //I MeterItalia non gestiscono date di attuazione nel passato (vedi mail Forapani di: giovedì 3 novembre 2016 17:50)
            //Per mantenere la possibilità di effettuare chiusure di PF con semplicità preferisco usare la CF9 e spostare la data nel futuro
            DateTime adesso = (BaseDataMan as Dlms_UNITSpp4_Meteritalia_DataManager).BaseTime.RemoteNow;
            if (ActivationDate < adesso)
                ActivationDate = adesso.AddSeconds(66); //Cambio la data con un 'prima possibile' nel futuro ipotizzando un clock disallineato di 60 sec max e un po' di tempo per la trasmissione
            return base.SetDisconnectControl(Operation, ClosingWithSnapshot, ActivationDate, Password, OpenValidityTime);
        }


        // ==========================================================================================================================
        // ===                                                                                                                    ===
        // ===                          M E T E R I T A L I A    O B J E C T S    P R O P E R T I E S                             ===
        // ===                                                                                                                    ===
        // ==========================================================================================================================
        public static class DlmsObjectInfo_MeterItalia
        {
            private static Dictionary<DlmsObjectId, DlmsObjectProperties> _objectsProperties = new Dictionary<DlmsObjectId, DlmsObjectProperties>();

            static DlmsObjectInfo_MeterItalia()
            {
                //---------------------------------------------------------------  C L A S S E  1  -------------------------------------
                _objectsProperties.Add(DlmsObjectId.Pdr, new DlmsObjectProperties(DlmsClass.C0001, new DlmsDataType[] { DlmsDataType.VisibleString }));
                _objectsProperties.Add(DlmsObjectId.ConventionalGasDayStart, new DlmsObjectProperties(DlmsClass.C0001, new DlmsDataType[] { DlmsDataType.Time }));
                ////---------------------------------------------------------------  C L A S S E  47  ------------------------------------
                //_objectsProperties.Add(DlmsObjectId.GSM_Diagnostic, new DlmsObjectProperties(DlmsClass.C002F, new DlmsDataType[] { DlmsDataType.Structure }));
            }

            public static DlmsObjectProperties GetInfo(DlmsObjectId objId)
            {
                DlmsObjectProperties oResult;
                if (_objectsProperties.TryGetValue(objId, out oResult))
                    return oResult;
                return null;
            }

            public static DlmsDataType GetValueDataType(DlmsObjectId objectId, DlmsAttributeId attributeId)
            {
                return GetInfo(objectId).GetAttributeDataType(attributeId);
            }
        }

        // ==========================================================================================================================
        // ===                                                                                                                    ===
        // ===                                                   C O M M A N D S                                                  ===
        // ===                                                                                                                    ===
        // ==========================================================================================================================
        public class MeterItalia_UniTs_CommandsFromMDM : UniTsCommandsFromMDM
        {
            public MeterItalia_UniTs_CommandsFromMDM(DlmsBaseStrategy strategy) : base(strategy) { }

            protected override List<DlmsRequestData> Command_Reset_Event_Metrological()
            {
                List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
                DataParametersBuilder dpb = new DataParametersBuilder();
                dpb.AddInteger(0);
                DlmsRequestData tmp = new DlmsActionRequestData(DlmsObjectId.EventLog2, DlmsMethodId.Method1, dpb.Lista);
                tmp.WaitTimePost = TimeSpan.FromSeconds(6);     //Come da mail indirizzata a Gabriele di Vincenzi Luca (MeterItalia) di mercoledì 24/02/2016 16:44
                lRequests.Add(tmp);
                return lRequests;
            }

            protected override void FillCallingWindowParamList(DataParametersBuilder listaParametri, CallingWindow cw)
            {
                StringBuilder sb1, sb2;
                if (cw != null)
                {
                    //MeterItalia accetta le date in orario locale
                    TimeSpan windowStart;
                    windowStart = new TimeSpan(cw.start_hour, cw.start_minute, cw.start_second);

                    sb1 = new StringBuilder(24);
                    sb1.Append(cw.start_year.ToString("X4"));            // year
                    sb1.Append(cw.start_month.ToString("X2"));            // month
                    sb1.Append(cw.start_day.ToString("X2"));          // day
                    sb1.Append(cw.start_weekDay.ToString("X2")); // day of week
                    sb1.Append(windowStart.Hours.ToString("X2"));        // hour
                    sb1.Append(windowStart.Minutes.ToString("X2"));      // minute
                    sb1.Append(windowStart.Seconds.ToString("X2"));      // second
                    sb1.Append("008000FF");                              // hundredth of second fix at 00, undefined the deviation (change with DST) and the clock status

                    TimeSpan windowEnd;
                    if (cw.type == 'R' || cw.type == 'r')
                        windowEnd = new TimeSpan(cw.end_hour, cw.end_minute, cw.end_second);
                    else
                        windowEnd = windowStart + TimeSpan.FromSeconds(2);

                    sb2 = new StringBuilder(24);
                    sb2.Append("FFFFFFFFFF");  // year, month, day, day of week
                    sb2.Append(windowEnd.Hours.ToString("X2"));        // hour
                    sb2.Append(windowEnd.Minutes.ToString("X2"));      // minute
                    sb2.Append(windowEnd.Seconds.ToString("X2"));      // second
                    sb2.Append("008000FF");           // hundredth of second fix at 00, undefined the deviation (change with DST) and the clock status
                }
                else
                {
                    const string UNDEFINED_WINDOW = "FFFFFFFFFFFFFFFFFF8000FF";
                    sb1 = new StringBuilder(UNDEFINED_WINDOW);
                    sb2 = new StringBuilder(UNDEFINED_WINDOW);
                }

                listaParametri.OpenStructure();
                listaParametri.AddOctetString(sb1.ToString());
                listaParametri.AddOctetString(sb2.ToString());
                listaParametri.CloseStructure();
            }

            /// <summary>
            /// Nasce dall'esigenza di poter inviare al dispositivo un valore UNITS come dayofweek (e non i soli giorni della settimana)
            /// Infatti i MeterItalia hannno un solo scheduler e per avere inviiiad intervalli di giorni non è pssibile usare i seplici giorni della settimana
            /// </summary>
            /// <param name="PushNumber"></param>
            /// <param name="CF10"></param>
            /// <param name="CF"></param>
            /// <returns></returns>
            public override List<DlmsRequestData> CreatePushRequest(int PushNumber, PreProtected_CF10 CF10, ushort? CF)
            {
                //Uso di: Scheduler1ExecutionTime1, Setup1RepetitionDelay, Setup1RandomisationStartInterval
                if (CF10.Scheduler1ExecutionTime1 == null)
                    throw new CommandRequestException(RequestFailReason.InvalidParameter, "Scheduler1 must contain a valid data");

                //Da CF10 a CallingWindow
                CallingWindow cw = new CallingWindow()
                {
                    start_year = (ushort)CF10.Scheduler1ExecutionTime1.year,
                    start_month = (byte)CF10.Scheduler1ExecutionTime1.month,
                    start_day = (byte)CF10.Scheduler1ExecutionTime1.day,
                    start_weekDay = (byte)CF10.Scheduler1ExecutionTime1.dayofweek, //Tutto questo metodo serve per consentire l'uso di questo parametro
                    start_hour = (byte)CF10.Scheduler1ExecutionTime1.hour,
                    start_minute = (byte)CF10.Scheduler1ExecutionTime1.minute,
                    start_second = 0,
                    intervalInSeconds = CF10.Setup1RepetitionDelay
                };
                TimeSpan delta;
                if (CF10.Setup1RandomisationStartInterval > 0)
                {
                    cw.type = 'R';
                    delta = TimeSpan.FromSeconds(CF10.Setup1RandomisationStartInterval);
                }
                else
                {
                    cw.type = 'F';
                    delta = TimeSpan.FromSeconds(2);
                }
                TimeSpan tmps = new TimeSpan(CF10.Scheduler1ExecutionTime1.hour, CF10.Scheduler1ExecutionTime1.minute, 0);
                TimeSpan tmp = tmps.Add(delta);

                cw.end_hour = (byte)tmp.Hours; //Dalla definizione: The hour component of the current System.TimeSpan structure. The return value
                                               //ranges from -23 through 23.
                                               // Quindi se l'ora + il delta supera le 24 ore viene comunque riportato il resto della divisione per 24 (provato)
                cw.end_minute = (byte)tmp.Minutes;
                cw.end_second = 0;

                //Con la CallingWindow posso invocare il metodo di Autoconnect
                CallingWindow[] cwArray = new CallingWindow[] { cw };
                return Command_AutoConnect(cwArray);
            }

            protected override void NullifyAuthenticationCredentials(DataParametersBuilder data)
            {
                data.OpenStructure();
                data.AddOctetString(string.Empty);
                data.AddOctetString(string.Empty);
                data.CloseStructure();
            }

        }
        // ==========================================================================================================================
        // ===                                                                                                                    ===
        // ===                                                     H E L P E R                                                    ===
        // ===                                                                                                                    ===
        // ==========================================================================================================================

        protected override bool DBaseReadRequired { get { return DeviceFirmwareVersion.IsAtLeast(2, 5, 06, 01); } }
        protected override bool MetrologicalEventReadRequired { get { return DeviceFirmwareVersion.IsAtLeast(2, 5, 06, 01); } }
    }
}
