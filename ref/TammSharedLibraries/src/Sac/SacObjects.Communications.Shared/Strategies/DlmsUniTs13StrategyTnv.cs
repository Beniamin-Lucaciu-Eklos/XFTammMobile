using PersistentStore;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsUniTs13StrategyTnv : DlmsUniTs12StrategyTnv
    {
        /// <summary>
        ///Come da normativa UNITS-13-2, pag. 57,(5.4.12.2.1)
        ///"[...] Tutti i blocchi immagine devono essere trasferiti con dimensione pari a 450 byte"
        /// </summary>
        private const uint UniTs13ImageBlockSize = 450;

        public DlmsUniTs13StrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands) : base(protocol, anagrafica, commands)
        {
            BaseDataMan = new DlmsUniTs13Pp4DataManagerTnv(TimeSpan.FromHours(anagrafica.OFGC), (TimeZoneHelper.Zone)anagrafica.TMZ);

            BaseDataMan.EventsInfoMapper = EventInfoMapper;

            //In teoria la richiesta con lista dovrebbe essere supportata per chi implementa la normativa UNITS-13
            IsGetWithListSupported = true;

            HourlyLoadProfiles.IsImplemented = false;  //Le curve verranno lette solo se arrivano le CF61, CF62, CF63 o CF64. In futuro solo le CF63 e 64
            HourlyLoadProfiles.IsModuleActive = true;
            HourlyLoadProfiles.ActivationDate = DateTime.MinValue;

            //La norma UNITS-13 è riferita principalmente agli NBIOT. In modalità connection-less, norma UNITS-13 specifica che si deve usare il metodo shift [sezione 5.4.4.3.1 della UNITS-13-2].
            //Per la modalit connection-oriented (ad esempio per i GPRS) è consigliato l'utilizzo della SET sugli attributi dell'oggetto clock, tuttavia non è vietato l'uso del metodo shift.
            //Per questo si lascia di default il metodo shift per tutti i dipsositivi UNITS-13
            GestoreClock = new ClockHandlerUnixShiftTnv(this);

            //Si assume che i dispositivi che implementano la UNITS-13 forniscano un FrameCounter corretto in caso di ExceptionResponse
            protocol.UpdateFCFromExceptionResponse = true;
        }

        protected override bool FindObjectID(byte CF_Number, out DlmsObjectId CFObjectID)
        {
            bool Value = base.FindObjectID(CF_Number, out CFObjectID);

            //Se, a questo punto HourlyLoadProfiles.IsImplemented = false vuol dire che è arrivata una CF senza curve
            //e quindi non dobbiamo leggere le curve. In futuro, appena pronto il PushScheduler_13 aggiungeremo la CF61 e 62 
            //a quelle che non devono generare la gestione delle curve
            (BaseDataMan as DlmsUniTs13Pp4DataManagerTnv).HourlyProfileEnabled = HourlyLoadProfiles.IsImplemented;

            return Value;
        }

        protected override bool MeasureTraceUpdateByCF(DlmsObjectId CFObjectID)
        {
            switch (CFObjectID)
            {
                case DlmsObjectId.CompactFrame61:
                    MarkAcquired(1, false);
                    break;
                case DlmsObjectId.CompactFrame62:
                    MarkAcquired(2, false);
                    break;
                case DlmsObjectId.CompactFrame63:
                    MarkAcquired(1, true);
                    break;
                case DlmsObjectId.CompactFrame64:
                    MarkAcquired(2, true);
                    break;
                default:
                    break;
            }
            return true;
        }

        /// <summary>
        /// Marca come acquisite le letture giornaliere e orarie per un certo numero di giorni. 
        /// Inserisce delle misure con validità nulla perchè non acquisite.
        /// </summary>
        /// <param name="n">Numero di giorni indietro (a partire da oggi) da smarcare</param>
        /// <param name="alsoHourly">Stabilisce se anche le curve devono essere inerite con validità nulla</param>
        private void MarkAcquired(int n, bool alsoHourly)
        {
            if (BaseDataMan is DlmsUniTs13Pp4DataManagerTnv Dm)
            {
                DateTime Now = DateTime.Now;
                for (int i = 0; i < n; i++)
                {
                    DateTime NotAvailableDay = Now.Date.AddDays(-i);
                    Dm.InsertNotAvailableReading(IDTLT, NotAvailableDay, OutType.Tot_Vb_g);
                    Dm.InsertNotAvailableReading(IDTLT, NotAvailableDay, OutType.Tot_Vme_g);

                    if (alsoHourly)
                        Dm.InsertNotAvailableTrace(IDTLT, NotAvailableDay.AddDays(-1), OutType.Qb_h);
                }
            }
            else
                return; //Handle the case where BaseDataMan is not of type DlmsUniTs13Pp4DataManagerTnv
        }


        /// <summary>
        /// Ritorna il DlmsObjectId della CF da richiedere per ottenere uno Snapshot
        /// </summary>
        protected override DlmsObjectId GetCFToReadSnapshot()
        {
            return DlmsObjectId.CompactFrame65; //Specificato dalla norma UNITS-13
        }

        /// <summary>
        /// Ritorna il DlmsObjectId della CF da richiedere per ottenere uno Snapshot
        /// </summary>
        protected override DlmsObjectId GetCFToRead(bool prepaid)
        {
            return DlmsObjectId.CompactFrame63; //Mettiamo la 63 così ha sia i giornalieri che gli orari
        }

        #region Periodiche

        protected override void SetCustomEntitiesForPeriodicInformationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            base.SetCustomEntitiesForPeriodicInformationRead(EntitiesToRead);

            EntitiesToRead.Add((DlmsObjectId.GSM_Diagnostic, DlmsAttributeId.Attr6));
        }

        #endregion Periodiche

        #region Firmware dowload

        protected override uint GetImageBlockSize()
        {
            return UniTs13ImageBlockSize;
        }

        #endregion Firmware dowload


        public override void CheckNbiotSetup(StrategyCommand Sc, ref StatoComando tmpEsito, ref string ErrorMsg)
        {
            CheckNbiotSetup(DlmsObjectId.NBIoT_Setup_Units13, 9, Sc, ref tmpEsito, ref ErrorMsg);
        }

        public override void End()
        {
            //La normativa UNITS-13-4 specifica esplicitamente (pagina 13, figura 7):
            //"[...] nella modalità connection-less il comando esplicito della chiusura di comunicazione non deve essere utilizzato."
            dlmsProtocolTnv.EndSession(false);
        }


        #region COMANDI UNITS-13 ==============================================================================================================

        protected override UniTsCommandsFromMdmTnv SpecificCommandHandler
        {
            //Nota: La units13 potrebbe avere anche dispositivi non Nbiot, ma per ora la tendenza però è questa, quindi lo lasciamo così
            //Si suppone che gli UNITS13 siano tutti in questa modalità.
            get { return new UniTs13CommandsFromMdmTnv(this, false, false, UNITSType.UDP_NBIOT); }
        }

        public class UniTs13CommandsFromMdmTnv : UniTs12CommandsFromMdmTnv
        {
            /// <summary>
            /// Elenco delle CF disponibili nella normativa UNITS-13
            /// </summary>
            readonly static byte[] UniTs13AllowedCF = new byte[6] { 41, 61, 62, 63, 64, 65 };

            public UniTs13CommandsFromMdmTnv(DlmsBaseStrategyTnv strategy, bool Use_UNITS_Strategy, bool useCF41, UNITSType type) : base(strategy, Use_UNITS_Strategy, useCF41, type)
            { }

            protected override List<DlmsRequestData> CommandSetNBIOTSETUP(string Plmn, string Earfcn, string T_3412, string T_3324, string energy_strategy)
            {
                return CommandSetNBIOTSETUP(DlmsObjectId.NBIoT_Setup_Units13, Plmn, Earfcn, T_3412, T_3324, energy_strategy, 9);
            }

            #region Comandi legati alla Valvola non presente in UNITS-13

            protected override List<DlmsRequestData> CommandSetPGV(string bits, ushort DaysWithoutComm, uint TamperingAttempts)
            {
                LoggerManager.Warn("Set PGV not allowed for UNITS-13 device");
                ErrorMessage = "Set PGV not allowed for UNITS-13 device";
                return null;
            }
            protected override List<DlmsRequestData> CommandAutoConnect(CallingWindow[] cwArray)
            {
                LoggerManager.Warn("Command AutoConnect not allowed for UNITS-13 device");
                ErrorMessage = "Command AutoConnect not allowed for UNITS-13 device";
                return null;
            }

            public override List<DlmsRequestData> CommandDisconnectControl(PreProtected_DisconnectControl mcr)
            {
                LoggerManager.Warn("Command DISCONNECT_CONTROL not allowed for UNITS-13 device");
                ErrorMessage = "Command DISCONNECT_CONTROL not allowed for UNITS-13 device";
                return null;
            }

            #endregion Comandi legati alla Valvola non presente in UNITS-13


            #region Override usati nel setting dei PushScheduler

            //Nella UNITS-13 l'execution_time del device è inteso UTC, pertanto, si deve modificare l'orario dello scheduler,
            //che nel comando è inteso in locale, portandolo indietro
            //Verificare se ha senso portare questo metodo anche nella UNITS-12
            public override DlmsDateTime CreateDlmsDateTime(string date, bool utcTime)
            {
                //Costruisco un DateTime e lo converto in UTC. La data non è importante: servono solo ore e minuti
                DlmsDateTime RemoteTime = base.CreateDlmsDateTime(date, utcTime);

                //Il codice sotto è stato commentato perchè il comando già prevede la possibilità di scrivere 01D8 se l'operatore vuole
                //gli orari in local time. Invece, per come era fatto, si perdeva la possibilità d'impostare un orario in UTC perchè verrebbe 
                //sempre impostato 01D8

                //Se è tutto a 0xFF, allora il time è da intendersi UTC (Simon di fiorentini). Perciò si cambia a 01D8 che
                //indica tutti i giorni ma con orario locale
                //if (RemoteTime.day == 0xFF && RemoteTime.dayofweek == 0xFF && !utcTime)
                //{
                //    RemoteTime.day = 0x01;
                //    RemoteTime.dayofweek = 0xD8;
                //}

                return RemoteTime;
            }

            //Override perchè nella UNITS-13 esistono solo queste wildcard, a differenza della UNITS-11 dove ci sono
            //wildcard diverse sulla base di UTC o TimeLocale.
            //Verificare se ha senso portare questo metodo anche nella UNITS-12 (per lo stesso motivo)
            public override int MapDayOfWeek(int n, bool utcTime)
            {
                if (n > 0 && n < 8)
                    return n;
                switch (n)
                {
                    case 8:
                        return 0xD8;  //Ogni “dayOfMonth” giorni dall’inizio del mese
                    case 9:
                        return 0xD7;  //Come 0xD8, ma a partire dal secondo giorno del mese
                    case 10:
                        return 0xD6;  //Come 0xD8, ma a partire dal terzo giorno del mese
                    case 11:
                        return 0xDC;  //Alla fine del periodo di fatturazione
                    case 12:
                        return 0xDE;  //Periodo di Intercorrenza ovvero da cinque giorni prima a cinque giorni dopo la chiusura di un periodo di fatturazione.
                    default:
                        throw new ArgumentException("Invalid value for day of week");
                }
            }

            #endregion Override usati nel setting dei PushScheduler
        }


        #endregion COMANDI UNITS-13 =========================================================================================
    }
}
