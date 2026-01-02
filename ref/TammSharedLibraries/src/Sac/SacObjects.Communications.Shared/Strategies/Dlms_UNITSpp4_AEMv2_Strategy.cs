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
using System.Xml;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class Dlms_UNITSpp4_AEMv2_Strategy : Dlms_UNITSpp4_Strategy
    {
        public Dlms_UNITSpp4_AEMv2_Strategy(DlmsProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            base.MAX_NUMBER_OF_EVENTS_PER_REQUEST = 3;
            base.BaseDataMan = new Dlms_UNITSpp4_AEM_DataManager(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ);
            base.ConfigurationRequired = false;
            base._Protocol.InactivityTimeouts.WaitingHeader = TimeSpan.FromSeconds(20);
            base._Protocol.InvokeIdCheck = true;
            _Protocol.anagrafica = anagrafica;  //Serve per gestire a livello di protocollo il fatto che le notification (CF21) hanno sempre InvokeID=0000
            base.MAX_DAYS_NUMBER_PER_REQUEST_OF_DAY = 12;
            base.IsGetWithListSupported = true;

            base.ImageTransferID = DlmsObjectId.ImageTransferNM;
            DeviceFirmwareVersion = new AemFirmwareVersion(anagrafica.VF);
            if (!DeviceFirmwareVersion.IsAtLeast(0x408))  // continuer
                _Protocol.ChangeIndexSelectorBuilder(IndexSelectorType.CustomAEM);
            else
                _Protocol.ChangeIndexSelectorBuilder(IndexSelectorType.CustomMoreAEM);

            blockRequestHelper.maxDaysNumberPerRequestOfDay = MAX_DAYS_NUMBER_PER_REQUEST_OF_DAY;
            ForceAskStatusValve = true;
        }
        //AEM maleducato! non supporta il rilascio dell'associazione
        public override void End()
        {
            _Protocol.EndSession(true);
        }

        protected override UniTsCommandsFromMDM SpecificCommandHandler
        {
            get
            {
                return new AEM_PP4_UniTsCommandsFromMDM(this);
            }
        }

        //Il seguente override non è sufficiente: AEM implementa una tipizzazione proprietaria del Selective Access by Index
        protected override int AskXmlFor(DlmsObjectId logProfileId, DlmsObjectId CounterId, object FromEventCode, object ToEventCode, out System.Xml.XmlDocument docResponse)
        {
            //return AskIndexedSelectiveAccess(logProfileId, (UInt16)FromEventCode, (UInt16)ToEventCode, out docResponse);
            return AskIndexedSelectiveAccess(logProfileId, Convert.ToUInt32(FromEventCode), Convert.ToUInt32(ToEventCode), out docResponse);
        }

        //Se la versione firmware è < di 0x400 non chiedo il DBase (AEM tratta il numero come fosse un esadecimale)
        protected override bool DBaseReadRequired { get { return (DeviceFirmwareVersion.IsAtLeast(0x400)); } }

        #region Periodic

        protected override void SetCustomEntitiesForPeriodicInformationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            EntitiesToRead.Add((DlmsObjectId.BatteryResidual, DlmsAttributeId.Attr2));
        }

        protected override void SetCustomEntitiesForPeriodicConfigurationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            EntitiesToRead.Add((DlmsObjectId.Firmware_version, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.FirmwareVersionNonMetrological, DlmsAttributeId.Attr2));
            EntitiesToRead.Add((DlmsObjectId.PushScheduler3, DlmsAttributeId.Attr4));
        }

        #endregion

        protected override int AskWithSelection(DlmsObjectId obis, DateTime dtStartTime, DateTime dtEndTime, out XmlDocument docResponse)
        {
            UInt32 StartIndex = ConvertDateToIndex(dtEndTime);
            UInt32 StopIndex = ConvertDateToIndex(dtStartTime) - 1;
            if (StopIndex == 1)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - never ask only current day: use CF17");
                docResponse = null;
                return -1;
            }
            if (StartIndex == 1)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} - never ask current day");
                StartIndex = 2;     //Never ask for current day
            }
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Asking {obis} for records between {StartIndex} and {StopIndex}");
            return AskIndexedSelectiveAccess(obis, StartIndex, StopIndex, out docResponse);
        }

        /// <summary>
        /// Conversione di una data in un indice
        /// </summary>
        /// <param name="timestamp">Data da convertire</param>
        /// <returns>Indice ricavato</returns>
        private UInt32 ConvertDateToIndex(DateTime timestamp)
        {
            try
            {
                DateTime conventional_today = ThisDataManager.BaseTime.ConventionalNow.Date;
                DateTime conventional_stamp = ThisDataManager.BaseTime.ConvertDeviceToConventionalTime(timestamp).Date;
                return (UInt32)(conventional_today - conventional_stamp).TotalDays + 1;  //+1 perchè l'indice parte da 1
            }
            catch (Exception ex)
            {
                LoggerManager.Error($"ID {anagrafica.IDTLT} - Exception: {ex.Message}", ex);
                return 1;
            }
        }

        #region Eventi
        protected override bool CheckMetrologicalEvents(IStrategyResult sr, UInt16 cnt)
        {
            // cnt dovrebbe essere l'obis 0-0:96.15.1.255 (Contiene il contatore degli eventi inseriti nel registro eventi metrologici. Il contatore è incrementato al verificarsi di un nuovo evento metrologico. Il contatore non è mai resettato.Ritorna a zero solo in seguito a overflow)
            // AEM sbaglia ad inserire l'evento nel caso di registro pieno: avrebbe voluto inserirlo in posizione 1 ma invece lo inserisce in posizione 2. Quindi quando va a leggere il progressivo
            // nella posizione 1 per restituire il contatore eventi, restituisce non l'ultimo ma 180. Quindi in caso di registro full il dato non ha senso
            // Sono quindi costretto a chiedere sempre almeno il primo blocco di eventi per essere sicuro di prendere l'ultimo e chiedere quanti eventi sono realmente presenti

            /*        Esempio di registro pieno                                          Esempio di registro svuotato
             *    |  Indice   |   Progressivo Evento |                              |  Indice   |   Progressivo Evento | 
             *    |    1      |         180          |  cnt=180                     |    1      |         337          |      Ora cnt vale 337
             *    |    2      |         335          |                              |    2      |         336          |
             *    |    3      |         178          |                              |    3      |         --           |
             *    |    4      |         177          |                              |    4      |         --           |
             */

            // test(1);
            sr.Bookmark = BookMarks.Events;
            // Leggo quanti eventi ci sono effettivamente nel buffer
            if (!AskValue(DlmsObjectId.EventLog2, DlmsAttributeId.Attr7, out object ob))
                return false;

            UInt16 NumeroEventiPresentiNelBuffer = Convert.ToUInt16(ob);
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - NumeroEventiPresentiNelBuffer={NumeroEventiPresentiNelBuffer}");
            // Leggo l'ultimo progressivo conosciuto
            UInt16 lastKnown = (UInt16)codeves.GetLastKnown(LogSource.metrological);

            List<MeterEvent> lme = ReadEvents(DlmsObjectId.EventLog2, DlmsObjectId.MetrologicalEventCounter, lastKnown, cnt, NumeroEventiPresentiNelBuffer); //In caso di errore ritorna cmq una lista vuota
            if (lme != null)
            {
                //Inserisco gli eventi persi tra lastKnow ed il massimo dei progressivi presenti in lme
                sr.Events.AddRange(AggiungiMancanti(lme, lastKnown));
                return lme.Any();
            }
            else
                return false;
        }

        /// <summary>
        /// Inserisce gli eventi persi tra lastKnow ed il massimo dei progressivi presenti in lme (cancella anche gli eventi presenti due volte)
        /// </summary>
        protected List<MeterEvent> AggiungiMancanti(List<MeterEvent> lme, int lastKnown)
        {

            List<MeterEvent> ListaCompleta = new List<MeterEvent>();
            try
            {
                UInt32 MaxProgressivo = lme.Max(t => t.ProgressivoEvento);
                UInt32 MinProgressivo = lme.Min(t => t.ProgressivoEvento);
                DateTime DataMinProgressivo = lme.Where(t => t.ProgressivoEvento == MinProgressivo).First().DataEvento;
                for (int i = lastKnown + 1; i <= MaxProgressivo; i++)
                {
                    MeterEvent ME = lme.Where(t => t.ProgressivoEvento == i).FirstOrDefault();
                    if (ME != null)
                        ListaCompleta.Add(ME);
                    else
                        ListaCompleta.Add(DummyEvent(i, DataMinProgressivo));
                }
                return ListaCompleta;
            }
            catch (Exception ex)
            {
                LoggerManager.Debug($"ID {anagrafica.IDTLT} - " + ex.Message);
                return lme;
            }

        }

        /// <summary>
        /// Crea un evento "segnaposto" che verrà inserito tra i risultati al posto di un evento accaduto ma non presente nel registro perchè pieno
        /// </summary>
        protected MeterEvent DummyEvent(int i, DateTime data)
        {
            MeterEvent ME = new MeterEvent
            {
                DataEvento = data,
                ProgressivoEvento = (UInt32)i,
                GlobalID = EgId.Unknown
            };
            ME.HexEvento = ME.GlobalID.Value.ToString("X2");
            ME.InizioFine = EventStartEnd.NonDefinito;
            ME.Descrizione = "Evento perso, registro pieno";
            ME.InfoAggiuntive2 = "User=0";
            return ME;
        }


        /// <summary>
        /// Restituisce la lista degli eventi nuovi presenti nel Logbook Metrologico
        /// </summary>
        protected List<MeterEvent> ReadEvents(DlmsObjectId logProfileId, DlmsObjectId CounterId, UInt16 LastKnownCodeEve, UInt16 CurrentCodEve, UInt16 EventiPresenti)
        {
            // LastKnownCodeEve = Ultimo progressivo in anagrafica
            // CurrentCodEve:  è il progressivo dell'evento in cima al registro eventi ma non è detto che sia l'ultimo, infatti se il registro è pieno gli eventi nuovi vengono messi nella posizione 2
            // EventiPresenti: Eventi realmente presenti nel buffer (diverso a CurrentCodEve nel caso di registro resettato)

            List<MeterEvent> lMeterEvents = new List<MeterEvent>();
            List<MeterEvent> tmp = new List<MeterEvent>();

            //Calcolo l'indice di partenza a partire da CurrentCodEve (leggerò ovviamente anche la posizione 2 e prenderò anche l'ultimo nel caso di registro pieno)
            int UltimoIndice = CercaUltimoIndice(LastKnownCodeEve, CurrentCodEve, EventiPresenti);

            lMeterEvents = ReadEvents(logProfileId, CounterId, UltimoIndice, LastKnownCodeEve, tmp);

            LoggerManager.Debug($"ID {anagrafica.IDTLT} - {lMeterEvents.Count} event(s) retrieved from {CounterId}");
            return lMeterEvents;
        }

        /// <summary>
        /// Restituisce la posizione relativa all'evento più vecchio da leggere, comunque il primo blocco lo chiede sempre (necessario nel caso di registro pieno)
        /// </summary>
        protected int CercaUltimoIndice(UInt16 LastKnown, int Evento1, int NumeroEventiNelRegistro)
        {
            int EventiDaChiedere = Evento1 - LastKnown;
            if (EventiDaChiedere < 4)
                EventiDaChiedere = 3;
            int IndiceDiPartenza = (EventiDaChiedere < NumeroEventiNelRegistro) ? EventiDaChiedere : NumeroEventiNelRegistro;

            return IndiceDiPartenza;
        }

        /// <summary>
        /// Legge gli eventi partendo da quelli più vecchi 
        /// </summary>
        protected List<MeterEvent> ReadEvents(DlmsObjectId logProfileId, DlmsObjectId CounterId, int UltimoIndice, int LastKnownCodeEve, List<MeterEvent> FirstBlock)
        {
            List<MeterEvent> lMeterEvents = new List<MeterEvent>();
            List<MeterEvent> tmp = new List<MeterEvent>();
            bool Finito = false;
            int i = 1;
            int FirstToRead;
            int LastToRead;

            while (!Finito)
            {
                FirstToRead = (UltimoIndice - MAX_NUMBER_OF_EVENTS_PER_REQUEST * (i) + 1);  //1  4  7
                LastToRead = (UltimoIndice - MAX_NUMBER_OF_EVENTS_PER_REQUEST * (i - 1));  //3 6 9

                if (FirstToRead < 1)
                    FirstToRead = 1;

                i++;

                LoggerManager.Debug($"ID {anagrafica.IDTLT} - First event to read is #{FirstToRead}, last event to read is #{LastToRead}");

                tmp = ReadEventsBlock(logProfileId, CounterId, FirstToRead, LastToRead);
                // tmp==null        No answare o non è un array (ad esempio nel blocco richiesto non ci sono memorizzati eventi)
                // tmp.Count = 0     No more events found
                if ((tmp == null) || (tmp.Count == 0)) //c'è stato un errore nel processo di lettura
                {
                    //Posso salvare i risultati parziali perchè ho chiesto gli eventi dal fondo
                    return lMeterEvents;
                }
                lMeterEvents.AddRange(tmp.Where(t => t.ProgressivoEvento > LastKnownCodeEve));

                if (FirstToRead == 1)
                    Finito = true;
            }
            return lMeterEvents;
        }

        #endregion

        #region Image transfer

        protected override List<DlmsDataParameter> BuildInitiateParameter(string firmwareSignature, uint firmwareFileLength, DateTime ActivationDate)
        {
            /*
             * Vedi manuale AEM a pag 65 e 66
             * 
             */

            //Per ora è previsto l'aggironamento del solo FW non Metrologico
            //In caso di bisgno qui potrei eseguire l'assegnamento della variabile base.ImageTransferID con il valore corretto in base
            uint image_size = (uint)((base.ImageTransferID == DlmsObjectId.ImageTransferNM) ? 131072 : 57344);
            if (firmwareFileLength == 139264)
            {
                base.ImageTransferID = DlmsObjectId.ImageTransferNM;
                image_size = 131072;
            }
            else
            {
                base.ImageTransferID = DlmsObjectId.Imagetransfer;
                image_size = 57344;
            }

            //firmwareFileLength non viene usato perchè la dimensione del file è differente dalla dimensione dell'immagine che si aspetta il meter
            //firmwareFileLength   = 139264
            //Image size           = 131072
            //Difference           =   8192
            //Number of blocks     =   1024
            //Difference per block =      8
            //Header blocchi: AMG4Y7 + CNTL + CNTH = 8 byte :-)
            if (firmwareSignature.Length != 48)
                return null;
            if (!StringByteHelper.IsHex(firmwareSignature))
                return null;

            string Data = Dlms_DataManager.DateTimeToCosemString(ActivationDate.Date);
            Data = Data.Substring(0, 8) + "FF" + Data.Substring(10, 4) + "00FFFFFFFF";

            string body = firmwareSignature + Data;

            DataParametersBuilder parameterBuilder = new DataParametersBuilder();
            parameterBuilder.OpenStructure();
            parameterBuilder.AddOctetString(body);
            parameterBuilder.AddDoubleLongUnsigned(image_size);
            parameterBuilder.CloseStructure();
            return parameterBuilder.Lista;
        }

        protected override uint GetImageBlockSize()
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Image block size is fixed for AEM devices");
            return 136; // fixed value for AEM
        }

        protected override uint GetFirstNonTransferredBlockNumber()
        {
            return base.GetFirstNonTransferredBlockNumber() - 1;
        }

        protected override StatoComando ImageVerify()
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Explicit verification not available on AEM device");
            return StatoComando.InProgress;
        }

        protected override StatoComando ImageActivate()
        {
            LoggerManager.Debug($"ID {anagrafica.IDTLT} - Explicit activation not available on AEM device");
            return StatoComando.Ok;
        }

        #endregion

        //La richiesta dei DBase day avviene per indice anziché per data. Se voglio i dati di 1 giorno fa l'indice da usare è 1, di n giorni fa l'indice è n.
        //Posso chiedere un massimo di 13 giorni alla volta, la profondità è di 70 giorni
        //Il tipo da usare come selettore è DoubleLongUnsigned * 4 (il blue book prevede diverso)

    }

    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                                                   C O M M A N D S                                                  ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================
    public class AEM_PP4_UniTsCommandsFromMDM : UniTsCommandsFromMDM
    {
        public AEM_PP4_UniTsCommandsFromMDM(DlmsBaseStrategy strategy) : base(strategy) { }

        protected override List<DlmsRequestData> Command_RifTel10(string tipo, string indirizzo, ushort porta)
        {
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            if (tipo == "GPRS")
            {
                //DLMS prevede un array di un solo elemento OCTET-STRING
                string newDestination = $"{indirizzo}:{porta}";
                DataParametersBuilder dataParameter = new DataParametersBuilder();
                dataParameter.AddOctetString(Encoding.ASCII.GetBytes(newDestination));
                lRequests.Add(new DlmsSetRequestData(DlmsObjectId.AutoConnect, DlmsAttributeId.Attr6, dataParameter.Lista));
                return lRequests;
            }
            return null;
        }

        protected override List<DlmsRequestData> Command_AutoConnect(CallingWindow[] cwArray)
        {
            List<DlmsRequestData> lRequests = new List<DlmsRequestData>();
            DataParametersBuilder listaParametri = composeAutoConnectParametersList(cwArray);
            lRequests.Add(new DlmsSetRequestData(DlmsObjectId.PushScheduler3, DlmsAttributeId.Attr4, listaParametri.Lista));
            return lRequests;
        }

        protected override void FillCallingWindowParamList(DataParametersBuilder listaParametri, CallingWindow cw)
        {
            //AEM usa un PushScheduler invece del'AutoConnect quindi i parametri da passare sono diversi:
            //   Array
            //   {
            //       Struct
            //       {
            //          Date
            //          Time
            //       }
            //   }
            string t1, d1;
            if (cw != null)
            {
                //date in orario locale
                if (cw.type == 'R' || cw.type == 'r')
                {
                    int minvalue = cw.start_hour * 3600 + cw.start_minute * 60 + cw.start_second;
                    int maxvalue = cw.end_hour * 3600 + cw.end_minute * 60 + cw.end_second;
                    TimeSpan windowStart = TimeSpan.FromSeconds(RandomGenerator.Next(minvalue, maxvalue));
                    t1 = $"{windowStart.Hours:X2}{windowStart.Minutes:X2}{windowStart.Seconds:X2}00";
                }
                else
                {
                    t1 = $"{cw.start_hour:X2}{cw.start_minute:X2}{cw.start_second:X2}00";
                }
                d1 = $"{cw.start_year:X4}{cw.start_month:X2}{cw.start_day:X2}{cw.start_weekDay:X2}";
            }
            else
            {
                t1 = "FFFFFFFF";
                d1 = "FFFFFFFFFF";
            }

            listaParametri.OpenStructure();
            listaParametri.AddOctetString(t1);
            listaParametri.AddOctetString(d1);
            listaParametri.CloseStructure();
        }
    }
}
