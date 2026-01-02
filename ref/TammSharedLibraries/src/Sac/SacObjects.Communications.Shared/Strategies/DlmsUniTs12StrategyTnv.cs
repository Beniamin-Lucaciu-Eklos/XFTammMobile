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
    public class DlmsUniTs12StrategyTnv : DlmsUniTspp4StrategyTnv
    {
        public DlmsUniTs12StrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            AutoconnectWindowTimeUTC = false;
            dlmsProtocolTnv.InactivityTimeouts.WaitingHeader = TimeSpan.FromSeconds(20);
            protocol.InvokeIdCheck = true;
            BaseDataMan = new DlmsUniTs12DataManagerTnv(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ);

            if (DeviceFirmwareVersion != null)
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - Assuming VF is {DeviceFirmwareVersion}");

            ConfigurationRequired = false;
        }

        #region Periodiche

        protected override void SetCustomEntitiesForPeriodicConfigurationRead(List<(DlmsObjectId, DlmsAttributeId)> entitiesToRead)
        {
            base.SetCustomEntitiesForPeriodicConfigurationRead(entitiesToRead);
            ConditionalAddICCID(entitiesToRead);
        }

        /// <summary>
        /// Conditionally adds the Integrated Circuit Card Identifier (ICCID) to the list of entities to read.
        /// </summary>
        /// <remarks>The ICCID is added to the list only if the module associated with ICCID (R-GMS42) is authorized.</remarks>
        private void ConditionalAddICCID(List<(DlmsObjectId, DlmsAttributeId)> entitiesToRead)
        {
            if (ModulesCache.IsAuthorized(anagrafica.DISCO, ModulesCache.MODULOICCID))
            {
                // Aggiungo l'ICCID solo se il modulo è autorizzato
                entitiesToRead.Add((DlmsObjectId.IntegratedCircuitCardID, DlmsAttributeId.Attr2));
            }
        }

        #endregion Periodiche


        /// <summary>
        /// Attenzione!! Il default per una strategia UNITS è stato scelto TCP su GPRS e nessun uso di strategie
        /// </summary>
        protected override UniTsCommandsFromMdmTnv SpecificCommandHandler
        {
            get
            {
                return new UniTs12CommandsFromMdmTnv(this, false, false, UNITSType.TCP_GPRS);
            }
        }

        #region Aggiornamento Firmware

        protected override StatoComando ImageVerify()
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Explicit verification not available on {anagrafica.COST}");
            return StatoComando.InProgress;
        }

        protected override StatoComando ImageActivate()
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Explicit activation not available on MESURA {anagrafica.COST}");
            return StatoComando.Ok;
        }

        protected override byte[] BuildImageIdentifier(string KDL, string Hash, string ActivationDate)
        {
            return BuildImageIdentifierStd3(KDL, Hash, ActivationDate);
        }

        #endregion Aggiornamento Firmware
    }

    #region Comandi

    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                                                   C O M M A N D S                                                  ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================
    public class UniTs12CommandsFromMdmTnv : UniTsCommandsFromMdmTnv
    {
        public UniTs12CommandsFromMdmTnv(DlmsBaseStrategyTnv strategy, bool Use_UNITS_Strategy, bool useCF41, UNITSType type) : base(strategy)
        {
            UseUNITSStrategy = Use_UNITS_Strategy;
            Use_CF41 = useCF41;
            UnitsType = type;
        }

        /// <summary>
        /// Indica se occorre usare la CF41 per la scrittura dei PushScheduler e PushSetup
        /// </summary>
        private bool Use_CF41 { get; set; }

        /// <summary>
        /// Indica se il dispositivo implementa le Strategie UNITS-12 che inviano le push in base allo stato della valvola
        /// </summary>
        private bool UseUNITSStrategy { get; set; }

        /// <summary>
        /// Indica  mezzo di trasporto (TCP-UDP, GPRS-NBIOT)
        /// </summary>
        protected UNITSType UnitsType { get; set; }

        #region RIFTEL10

        protected override List<DlmsRequestData> Command_RifTel10(string tipo, string indirizzo, ushort porta)
        {
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            DataParametersBuilder dpb = new DataParametersBuilder();
            dpb.OpenStructure();

            dpb.AddEnum(GetTransport_service(UnitsType));
            dpb.AddOctetString(GetDestination_for_SendDestinationAndMethod(indirizzo, porta));
            dpb.AddEnum(0x00); //COSEM APDU codificato A-XDR
            dpb.CloseStructure();

            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.PushSetup1, DlmsAttributeId.Attr3, dpb.Lista));
            // I push setup vengono sempre scritti tutti e 4 anche se in alcuni casi non verranno mai usati
            // (dipende se il cliente ha comprato il modulo per i comandi di Push avanzati)

            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.PushSetup2, DlmsAttributeId.Attr3, dpb.Lista));
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.PushSetup3, DlmsAttributeId.Attr3, dpb.Lista));
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.PushSetup4, DlmsAttributeId.Attr3, dpb.Lista));

            return lRequests;
        }

        protected virtual byte[] GetDestination_for_SendDestinationAndMethod(string address, UInt16 port)
        {
            return Encoding.ASCII.GetBytes($"{address}:{port}");
        }

        protected virtual byte GetTransport_service(UNITSType type)
        {
            //(0) TCP su rete GPRS, LTE/ UMTS
            //(1) UDP su rete GPRS, LTE/ UMTS
            //(254) TCP su rete NB-IoT
            //(255) UDP su rete NB-IoT

            switch (type)
            {
                case UNITSType.TCP_GPRS:
                    return 0x00;
                case UNITSType.TCP_NBIOT:
                    return 0xFE;
                case UNITSType.UDP_GPRS:
                    return 0x01;
                default: //case UNITSType.UDP_NBIOT:
                    return 0xFF;
            }
        }

        #endregion RIFTLE10

        #region Autoconnect

        /// <summary>
        /// Controlla se, sulla base dei dati in anagrafica, il comando può essere eseguito
        /// </summary>
        /// <returns></returns>
        protected virtual bool IsAllowed()
        {
            return true;
        }

        protected override List<DlmsRequestData> CommandAutoConnect(CallingWindow[] cwArray)
        {
            if (cwArray.Length > 4)
                throw new ArgumentException("Wrong array length", "cwArray");

            if (!IsAllowed())
                throw new InvalidOperationException("AutoConnect not allowed for this meter");

            DlmsUniTsDataManagerTnv.CompactFrames.PushSetupCF41 pushSetup;

            if (Use_CF41)
            {
                pushSetup = ReadCF41();
            }
            else
                pushSetup = new DlmsUniTsDataManagerTnv.CompactFrames.PushSetupCF41(new TimeZoneHelper());

            if (UseUNITSStrategy)
            {
                //Nel caso di strategie UNITS-12 programmiamo solo il PushScheduler 2
                pushSetup.PushSchedulerB.ExecutionTime = ScheduleWindowsForPush(cwArray);
                pushSetup.PushSchedulerB.RandomisationStartInterval = RandomisationStartInterval(cwArray);
            }
            else
            {
                pushSetup.PushSchedulerA.ExecutionTime = ScheduleWindowsForPush(cwArray);
                pushSetup.PushSchedulerB.ExecutionTime = ScheduleDisabledForPush();
                pushSetup.PushSchedulerC.ExecutionTime = ScheduleDisabledForPush();
                pushSetup.PushSchedulerD.ExecutionTime = ScheduleDisabledForPush();

                //Per ora imposto solo quello del PushScheduler1 tanto gli altri sono disabilitati
                pushSetup.PushSchedulerA.RandomisationStartInterval = RandomisationStartInterval(cwArray);
            }
            return CreateRequest(pushSetup);
        }


        public ushort RandomisationStartInterval(CallingWindow[] cwArray)
        {
            //Devo calcolare Setup1RandomisationStartInterval dalla differenza tra la data start e data end
            //Purtroppo dipende dal fatto di ereditare la pagina di configurazione dall'Autoconnect
            //Prendo solo la prima finestra
            TimeSpan start = new TimeSpan(cwArray[0].start_hour, cwArray[0].start_minute, cwArray[0].start_second);
            TimeSpan stop = new TimeSpan(cwArray[0].end_hour, cwArray[0].end_minute, cwArray[0].end_second);
            TimeSpan differenza = stop - start;
            if (differenza.Ticks < 0)
                return 0;
            return Convert.ToUInt16(differenza.TotalSeconds);
        }

        public List<DlmsRequestData> CreateRequest(DlmsUniTsDataManagerTnv.CompactFrames.PushSetupCF41 pushSetup)
        {
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            DataParametersBuilder listaParametri;
            if (Use_CF41)
            {
                //Spedisco la CF41
                byte[] message = pushSetup.Create();
                if (message == null)
                {
                    LoggerManager.Error("Error creating CF41");
                    return null;
                }
                else
                {
                    listaParametri = new DataParametersBuilder();
                    listaParametri.AddOctetString(message);
                    lRequests.Add(new DlmsSetRequestData(DlmsObjectId.CompactFrame41, DlmsAttributeId.Attr2, listaParametri.Lista));
                }
            }
            else
            {
                //Spedisco i parametri separati
                if (UseUNITSStrategy)
                {   //Spedisco solo il PushScheduler2

                    //Finestre ExecutionTime
                    listaParametri = pushSetup.BuildParametersForScheduler(DlmsUniTsDataManagerTnv.CompactFrames.PushSetupCF41.SchedulerType.PushSchedulerB);
                    lRequests.Add(new DlmsSetRequestData(DlmsObjectId.PushScheduler2, DlmsAttributeId.Attr4, listaParametri.Lista));
                    //Random start interval
                    listaParametri = pushSetup.BuildParametersForRandomisationStartInterval(DlmsUniTsDataManagerTnv.CompactFrames.PushSetupCF41.SchedulerType.PushSchedulerB);
                    lRequests.Add(new DlmsSetRequestData(DlmsObjectId.PushSetup2, DlmsAttributeId.Attr5, listaParametri.Lista));
                }
                else
                {   //Spedisco tutti i PushScheduler perchè devo disabilitare il 2, 3 e 4

                    //Finestre ExecutionTime
                    listaParametri = pushSetup.BuildParametersForScheduler(DlmsUniTsDataManagerTnv.CompactFrames.PushSetupCF41.SchedulerType.PushSchedulerA);
                    lRequests.Add(new DlmsSetRequestData(DlmsObjectId.PushScheduler1, DlmsAttributeId.Attr4, listaParametri.Lista));
                    listaParametri = pushSetup.BuildParametersForScheduler(DlmsUniTsDataManagerTnv.CompactFrames.PushSetupCF41.SchedulerType.PushSchedulerB);
                    lRequests.Add(new DlmsSetRequestData(DlmsObjectId.PushScheduler2, DlmsAttributeId.Attr4, listaParametri.Lista));
                    listaParametri = pushSetup.BuildParametersForScheduler(DlmsUniTsDataManagerTnv.CompactFrames.PushSetupCF41.SchedulerType.PushSchedulerC);
                    lRequests.Add(new DlmsSetRequestData(DlmsObjectId.PushScheduler3, DlmsAttributeId.Attr4, listaParametri.Lista));
                    listaParametri = pushSetup.BuildParametersForScheduler(DlmsUniTsDataManagerTnv.CompactFrames.PushSetupCF41.SchedulerType.PushSchedulerD);
                    lRequests.Add(new DlmsSetRequestData(DlmsObjectId.PushScheduler4, DlmsAttributeId.Attr4, listaParametri.Lista));

                    //Random start interval (solo per il Pushsetup 1 perchè gli altri sono disabilitati
                    listaParametri = pushSetup.BuildParametersForRandomisationStartInterval(DlmsUniTsDataManagerTnv.CompactFrames.PushSetupCF41.SchedulerType.PushSchedulerA);
                    lRequests.Add(new DlmsSetRequestData(DlmsObjectId.PushSetup1, DlmsAttributeId.Attr5, listaParametri.Lista));

                    //Parametri da spedire solo per i test ma che non dovrebbero servire normalemente
                    //NumberOfRetry
                    //listaParametri = pushSetup.BuildParameterForNumberOfRetry(Dlms_UNITS_DataManager.CompactFrames.PushSetup_CF41.SchedulerType.PushSchedulerA);
                    //lRequests.Add(new DlmsSetRequestData(DlmsObjectId.PushSetup1, DlmsAttributeId.Attr6, listaParametri.Lista));
                    ////RepetitionDelay
                    //listaParametri = pushSetup.BuildParameterForRepetitionDelay(Dlms_UNITS_DataManager.CompactFrames.PushSetup_CF41.SchedulerType.PushSchedulerA);
                    //lRequests.Add(new DlmsSetRequestData(DlmsObjectId.PushSetup1, DlmsAttributeId.Attr7, listaParametri.Lista));
                    ////ObjectList
                    //listaParametri = pushSetup.BuildParameterForPushObjectList(Dlms_UNITS_DataManager.CompactFrames.PushSetup_CF41.SchedulerType.PushSchedulerA, null);
                    //lRequests.Add(new DlmsSetRequestData(DlmsObjectId.PushSetup1, DlmsAttributeId.Attr2, listaParametri.Lista));
                }
            }
            return lRequests;
        }


        /// <summary>
        /// Preparazione delle finestre per il pushA in base alla CallingWindow e in futuro al fatto se sono implementate o no le strategie
        /// </summary>
        protected DlmsDateTime[] ScheduleWindowsForPush(CallingWindow[] cwArray)
        {
            DlmsDateTime[] Date = new DlmsDateTime[4];

            for (int i = 0; i < cwArray.Length; i++)
            {
                Date[i] = new DlmsDateTime(0xFFFF, 0xFF, cwArray[i].start_day, (DlmsDateTime.UniTSDayOfWeek)cwArray[i].start_weekDay, cwArray[i].start_hour, cwArray[i].start_minute, cwArray[i].start_second, 0, 0, false);
            }

            return Date;
        }

        protected DlmsDateTime[] ScheduleDisabledForPush()
        {
            return ScheduleWindowsForPush(new CallingWindow[0]);
        }

        public DlmsUniTsDataManagerTnv.CompactFrames.PushSetupCF41 ReadCF41()
        {
            object oResult;
            if (!currentStrategy.AskValue(DlmsObjectId.CompactFrame41, DlmsAttributeId.Attr2, out oResult))
                return null;

            object oResultCorrect = currentStrategy.dlmsBaseDataManagerTnv.DataNotificationResolver(oResult);

            if (oResultCorrect is byte[])
            {
                DlmsUniTsDataManagerTnv.CompactFrames.PushSetupCF41 CF41 = new DlmsUniTsDataManagerTnv.CompactFrames.PushSetupCF41(new TimeZoneHelper());
                CF41.Extract((byte[])oResultCorrect);  //Se non fosse una CF41 la Extract genererebbe un'eccezione 
                return CF41;
            }

            return null;
        }

        #endregion Autoconnect

        #region APN

        protected override List<DlmsRequestData> CommandApn(string apn, string apnUsername, string apnPassword)
        {
            //Nel caso di NBIOT gli OBIS per SIM setup e PPP setup sono diversi dal GPRS
            return CommandApn2(UnitsType, apn, apnUsername, apnPassword);
        }


        protected override List<DlmsRequestData> CommandSetNBIOTSETUP(string Plmn, string Earfcn, string T_3412, string T_3324, string energy_strategy)
        {
            return CommandSetNBIOTSETUP(DlmsObjectId.NBIoT_Setup, Plmn, Earfcn, T_3412, T_3324, energy_strategy, 8);
        }



        /// <summary>
        /// Set the NBIOT setup parameters. The Obis is the one of the NBIOT_Setup object
        /// </summary>
        /// <param name="Obis"></param>
        /// <param name="Plmn"></param>
        /// <param name="Earfcn"></param>
        /// <param name="T_3412"></param>
        /// <param name="T_3324"></param>
        /// <param name="energy_strategy"></param>
        /// <param name="StructureLenght"></param>
        /// <returns></returns>
        protected List<DlmsRequestData> CommandSetNBIOTSETUP(DlmsObjectId Obis, string Plmn, string Earfcn, string T_3412, string T_3324, string Energy_strategy, int StructureLenght)
        {
            DlmsUnitsStrategyTnv.ParametersForNbiotSetup Param = DlmsUnitsStrategyTnv.PrepareParametersForNbiotSetup(Plmn, Earfcn, T_3412, T_3324, Energy_strategy);

            if (Param is null)
            {
                return new List<DlmsRequestData>();
            }


            DataParametersBuilder dpb = ReadAndChangeNbiotSetup(Obis, Param.Plmn, Param.Earfcn, Param.T_3412, Param.T_3324, Param.Energy_strategy, StructureLenght);

            if (dpb is null)
            {
                return new List<DlmsRequestData>();
            }

            List<DlmsRequestData> lRequests = new List<DlmsRequestData>
            {
                new DlmsSetRequestData(Obis, DlmsAttributeId.Attr2, dpb.Lista)
            };
            return lRequests;
        }

        /// <summary>
        /// Read the NBIoT setup and change the parameters
        /// </summary>
        /// <param name="plmn"></param>
        /// <param name="t_3412"></param>
        /// <param name="t_3324"></param>
        ///  <param name="StructureLenght"></param>
        /// <returns></returns>
        protected virtual DataParametersBuilder ReadAndChangeNbiotSetup(DlmsObjectId Obis, uint? plmn, ushort? earfcn, uint? t_3412, ushort? t_3324, byte? energy_strategy, int StructureLenght)
        {

            //PLMN_setting: double-long - unsigned
            //PDP: visible - string(length 8 max)
            //EARFCN: long-unsigned
            //eDRX_cycle length: enum
            //t_3412 : long-unsigned – corrisponde al timer di tipo 3 3GPP 24.008 tabella 10.5.163
            //t_3324: long-unsigned – corrisponde al timer di tipo 2 3GPP 24.008 tabella 10.5.163
            //PTW: enum
            //energy_strategy : enum

            // La versione -13 ha un campo in più rispetto alla -12
            //band: enum identifica la banda su cui il GdM deve operare

            if (!currentStrategy.AskValue(Obis, DlmsAttributeId.Attr2, out object oResult))
            {
                LoggerManager.Error("Error reading NBIoT_Setup");
                return null;
            }
            DlmsValueAndType[] Vobject = (DlmsValueAndType[])oResult;
            if (Vobject.Length != StructureLenght)
            {
                LoggerManager.Error($"The lenght of NBIoT_Setup structure is not correct: aspected 8, received {Vobject.Length}");
                return null;
            }
            DataParametersBuilder dpb = new DataParametersBuilder();
            dpb.OpenStructure();
            dpb.AddDoubleLongUnsigned((plmn is null) ? (uint)Vobject[0].value : plmn.Value); //PLMN
            dpb.AddVisibleString((string)Vobject[1].value);    //PDP
            dpb.AddLongUnsigned((earfcn is null) ? (ushort)Vobject[2].value : earfcn.Value); //EARFCN
            dpb.AddEnum((byte)Vobject[3].value);               //eDRX_cycle
            dpb.AddLongUnsigned((t_3412 is null) ? (ushort)Vobject[4].value : (ushort)t_3412.Value); //t_3412
            dpb.AddLongUnsigned((t_3324 is null) ? (ushort)Vobject[5].value : t_3324.Value);  //t_3324
            dpb.AddEnum((byte)Vobject[6].value);               //PTW
            dpb.AddEnum((energy_strategy is null) ? (byte)Vobject[7].value : energy_strategy.Value); //energy_strategy
            if (StructureLenght > 8)
                dpb.AddEnum((byte)Vobject[8].value);           //band
            dpb.CloseStructure();
            return dpb;
        }


        #endregion

        /// <summary>
        /// Generates a list of DLMS request data objects for reading the Integrated Circuit Card ID (CCID).
        /// </summary>
        /// <remarks>This method creates a DLMS GET request targeting the Integrated Circuit Card ID
        /// (CCID) attribute.
        public override List<DlmsRequestData> CommandCCIDReading()
        {
            List<DlmsRequestData> Requests = new List<DlmsRequestData>();
            DataParametersBuilder dpb = new DataParametersBuilder();
            Requests.Add(new DlmsGetRequestData(DlmsObjectId.IntegratedCircuitCardID, DlmsAttributeId.Attr2, dpb.Lista));
            return Requests;
        }
    }

    #endregion Comandi
}

