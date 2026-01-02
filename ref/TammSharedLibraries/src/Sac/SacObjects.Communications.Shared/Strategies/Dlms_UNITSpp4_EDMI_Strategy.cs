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
    public class Dlms_UNITSpp4_EDMI_Strategy : Dlms_UNITSpp4_Strategy
    {
        public Dlms_UNITSpp4_EDMI_Strategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            MAX_NUMBER_OF_EVENTS_PER_REQUEST = 20;
            BaseDataMan = new Dlms_UNITSpp4_EDMI_DataManager(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ);
            ConfigurationRequired = false;
            //PresetContext.NegotiatedMaxPduSize = 1024;    //Simone qual è il valore corretto?
            _Protocol.InactivityTimeouts.WaitingHeader = TimeSpan.FromSeconds(20);
            GetDlmsFullObjectForActualDevice = GetDlmsFullObject_CustomEDMI;
            GestoreClock = new ClockHandlerUnixShift(this);
            IsGetWithListSupported = false;
            _Protocol.InvokeIdCheck = true;
            ForceAskStatusValve = true;
        }

        protected override UniTsCommandsFromMDM SpecificCommandHandler
        {
            get
            {
                return new UniTs_EDMI_CommandsFromMDM(this);

            }
        }

        #region Periodic

        //Parametri di configurazione da leggere ogni PUPP giorni con le periodiche (lunghe)
        protected override void SetCustomEntitiesForPeriodicConfigurationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            base.SetCustomEntitiesForPeriodicConfigurationRead(EntitiesToRead);
            EntitiesToRead.Remove((DlmsObjectId.IM_Setup, DlmsAttributeId.Attr2));
            EntitiesToRead.Remove((DlmsObjectId.ConventionalGasDayStart, DlmsAttributeId.Attr2));
        }

        #endregion

        #region Events

        //protected bool CheckNonMetrologicalEvents(StrategyResult sr, UInt32 cnt)
        //{
        //    //UInt16 lastKnown = UInt16.Parse(anagrafica.CODEVE1);
        //    UInt16 lastKnown = (UInt16)GetLastCodeveValueFromAnagrafica(LogSource.standard);
        //    List<MeterEvent> lme = ReadEvents(DlmsObjectId.Event_Log_Std, DlmsObjectId.EventCounter, lastKnown, cnt);
        //    sr.Events.AddRange(lme);
        //    return lme.Any();
        //}

        //Spostato in base
        ////Il seguente codice è molto simile a quello della classe padre, cambiano alcuni tipi e la filosofia per cui qui, seguendo la norma, si leggono TUTTI gli eventi mancanti (anche quelli che foese non esistono +)
        //private List<MeterEvent> ReadEvents(DlmsObjectId logProfileId, DlmsObjectId CounterId, UInt32 LastKnownCodeEve, UInt32 CurrentCodEve)
        //{
        //    //EDMI non prevede la lettura a blocchi, occorre fare richieste mirate in modo da non 'sforare' le dimensioni del singolo blocco
        //    //spero che implementi code abbastanza grandi per non perdere tempo a cercare di leggere eventi non più disponibili
        //    List<MeterEvent> lMeterEvents = new List<MeterEvent>();
        //    List<MeterEvent> tmp;

        //    while (LastKnownCodeEve < CurrentCodEve)
        //    {
        //        uint n = Math.Min(MAX_NUMBER_OF_EVENTS_PER_REQUEST, CurrentCodEve - LastKnownCodeEve);
        //        UInt32 FirstToRead = (UInt32)(LastKnownCodeEve + 1);
        //        UInt32 LastToRead = (UInt32)(LastKnownCodeEve + n);

        //        LoggerManager.Debug("ID {0} - First event to read is #{1}, last event to read is #{2}", anagrafica.IDTLT, FirstToRead, LastToRead);
        //        tmp = ReadEventsBlock(logProfileId, CounterId, FirstToRead, LastToRead);
        //        if (tmp == null) //c'è stato un errore nel processo di lettura, il CurrentCodEve potrebbe non essere stato raggiunto
        //            return lMeterEvents;
        //        if (!tmp.Any())
        //        {
        //            //Il device segnala che non ci sono più eventi disponibili quando invece mi sarei aspettato il Codeve segnalato come presente dalla CF
        //            //È una anomalia che cmq non si dovrebbe maipresentare
        //            LoggerManager.Warn("ID {0} - Event #{1} is not available in the device!", anagrafica.IDTLT, CurrentCodEve);
        //            lMeterEvents.Add(new MeterEvent() { ProgressivoEvento = CurrentCodEve, Descrizione = "ATTENZIONE: l'evento non è più disponibile sul dispositivo", DataEvento = DateTime.Now, HexEvento = "FF" });
        //            break;
        //        }
        //        LastKnownCodeEve = (UInt32)(tmp.Max(t => t.ProgressivoEvento) + 1);
        //        //LoggerManager.Debug("ID {0} - Max loaded event is {1}", anagrafica.IDTLT, FirstMissingEventCode - 1);
        //        lMeterEvents.AddRange(tmp);
        //    }
        //    LoggerManager.Debug("ID {0} - {1} event(s) retrieved from {2}", anagrafica.IDTLT, lMeterEvents.Count, CounterId);
        //    return lMeterEvents;
        //}

        #endregion Events

        #region Aggiornamento firmware

        //TODO (Simone) Questo era il valore usto durante le prove effettuate ma andrebbe verificato
        protected override string FirmwareActivationDate(DateTime ActivationDate)
        {
            return Dlms_DataManager.DateTimeToCosemString(ActivationDate);
        }

        #endregion

        /// <summary>
        /// Recupera informazioni sull'oggetto DLMS cercando prima tra le proprietà specifiche del ItronCompact e poi, se non trovate, tra quelle di default
        /// </summary>
        /// <param name="oId">Identificatore dell'oggetto DLMS</param>
        /// <returns>Oggetto che contiene le proprietà dell'OBIS code richiesto</returns>
        protected DlmsFullObject GetDlmsFullObject_CustomEDMI(DlmsObjectId oId)
        {
            DlmsObjectProperties objProp = DlmsObjectInfo_EDMI.GetInfo(oId);   //Qui si perde un po' di tempo ma il dizionario dovrebbe essere veramente piccolo!
            if (objProp != null)
            {
                return new DlmsFullObject(oId, objProp);
            }
            return base.GetDlmsFullObject_Default(oId);
        }

        //protected override Dlms_UNITS_DataManager.CompactFrames.ValveManagement_CF09.DLMS_script Setup_DLMS_script(string obisCode, UInt16 Selector)
        //{
        //    return new Dlms_UNITS_DataManager.CompactFrames.ValveManagement_CF09.UNITS_Custom_DLMS_script(obisCode, Selector);
        //}

        protected override Dlms_UNITSpxx_DataManager.DlmsScript Setup_DLMS_script(string obisCode, UInt16 Selector)
        {
            return new Dlms_UNITSpxx_DataManager.UNITS_Custom_DLMS_script(obisCode, Selector);
        }

    }


    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                                    E D M I    O B J E C T S    P R O P E R T I E S                                 ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================
    public static class DlmsObjectInfo_EDMI
    {
        private static Dictionary<DlmsObjectId, DlmsObjectProperties> _objectsProperties = new Dictionary<DlmsObjectId, DlmsObjectProperties>();

        static DlmsObjectInfo_EDMI()
        {
            //---------------------------------------------------------------  C L A S S E  1  -------------------------------------
            _objectsProperties.Add(DlmsObjectId.Pdr, new DlmsObjectProperties(DlmsClass.C0001, new DlmsDataType[] { DlmsDataType.VisibleString }));
            _objectsProperties.Add(DlmsObjectId.EventCounter, new DlmsObjectProperties(DlmsClass.C0001, new DlmsDataType[] { DlmsDataType.DoubleLongUnsigned }));
            //---------------------------------------------------------------  C L A S S E  3  -------------------------------------
            //---------------------------------------------------------------  C L A S S E  4  -------------------------------------
            //---------------------------------------------------------------  C L A S S E  7  -------------------------------------
            //---------------------------------------------------------------  C L A S S E  8  -------------------------------------
            //---------------------------------------------------------------  C L A S S E  9  -------------------------------------
            //---------------------------------------------------------------  C L A S S E  12  ------------------------------------
            //---------------------------------------------------------------  C L A S S E  17  ------------------------------------
            //---------------------------------------------------------------  C L A S S E  18  ------------------------------------
            //---------------------------------------------------------------  C L A S S E  70  ------------------------------------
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

    //==========================================================================================================================
    //===                                                                                                                    ===
    //===                                             E D M I     C O M M A N D S                                            ===
    //===                                                                                                                    ===
    //==========================================================================================================================
    public class UniTs_EDMI_CommandsFromMDM : UniTsCommandsFromMDM
    {
        public UniTs_EDMI_CommandsFromMDM(DlmsBaseStrategy strategy) : base(strategy) { }

        //protected override Dlms_UNITS_DataManager.CompactFrames.ValveManagement_CF09.DLMS_script Setup_DLMS_script(string obisCode, UInt16 Selector)
        //{
        //    //return new Dlms_UNITSpp4_EDMI_Strategy.Custom_DLMS_script(obisCode, Selector);
        //    return new Dlms_UNITS_DataManager.CompactFrames.ValveManagement_CF09.UNITS_Custom_DLMS_script(obisCode, Selector);
        //}

        protected override List<DlmsRequestData> Command_RifTel10(string tipo, string indirizzo, ushort porta)
        {
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            if (tipo == "GPRS")
            {
                //UNI/TS prevede un array di un solo elemento VISIBLE-STRING ma EDMI usa un OCTET-STRING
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

        protected override void BuildParameterForPdrSet(DataParametersBuilder dpb, string sPDRcode)
        {
            dpb.AddOctetString(Encoding.ASCII.GetBytes(sPDRcode));
        }

        protected override DataParametersBuilder composeAutoConnectParametersList(CallingWindow[] cwArray)
        {
            DataParametersBuilder listaParametri = new DataParametersBuilder();
            listaParametri.OpenArray();
            int size = cwArray.Length;
            if (size > 4)
                LoggerManager.Warn("Too many autoconnect windows, keeping only the first 4");
            for (int i = 0; i < size && i < 4; i++)
                FillCallingWindowParamList(listaParametri, cwArray[i]);
            for (int i = size; i < 4; i++)
                FillUnusedWindowParamList(listaParametri);
            listaParametri.CloseArray();
            return listaParametri;
        }
        private void FillUnusedWindowParamList(DataParametersBuilder listaParametri)
        {
            const string UNDEFINED_WINDOW = "FFFFFFFFFFFFFFFFFF8000FF";
            listaParametri.OpenStructure();
            listaParametri.AddOctetString(UNDEFINED_WINDOW);
            listaParametri.AddOctetString(UNDEFINED_WINDOW);
            listaParametri.CloseStructure();
        }
    }
}
