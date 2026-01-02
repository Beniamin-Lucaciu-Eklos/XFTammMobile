using System;
using System.Collections.Generic;
using TammMobile.Comm.Ctr.HAL.PersistentStore;
using TammMobile.Comm.Ctr.HAL.Common;
using TammMobile.Comm.Ctr.HAL.Protocols;
using TammMobile.Comm.Ctr.HAL.DataManager;
using TammMobile.Comm.Ctr.Types;

namespace TammMobile.Comm.Ctr.HAL.Strategies
{
    public abstract class BaseStrategy
    {
        public enum CommandQueue
        {
            Inbox,
            Running
        }

        protected const int upperLimitOfMinutesOfDistanceToSkipSetDateTime = 120;
        protected const int lowerLimitOfMinutesOfDistanceToSkipSetDateTime = 1;
        public CommunicationResult executeResult = CommunicationResult.OK; //Sarebbe meglio protected ma per ora la Optical Strategy la richiede public
        protected int MAX_DAYS_STORED = TraceMeasures.MaxDaysStored;
        protected int MAX_MONTHS_STORED = TraceMeasures.MaxMonthsStored;

        public class TimeSetConstraint
        {
            public TimeSpan lower = TimeSpan.FromMinutes(lowerLimitOfMinutesOfDistanceToSkipSetDateTime);
            public TimeSpan upper = TimeSpan.FromMinutes(upperLimitOfMinutesOfDistanceToSkipSetDateTime);
        }
        public TimeSetConstraint TimeLimitToSkipSetClock = new TimeSetConstraint();

        protected CommandQueue? cmdQueue = null;

        public BaseStrategy(BaseProtocol protocol, StrategyRegistry anagrafica, CommandsContainer commandscontainer)
        {
            this.anagrafica = anagrafica;
            //this.commands = commandscontainer.News;
            this.baseProtocol = protocol;
            this.availableCommands = commandscontainer;
            if (commandscontainer != null)
            {
                commands = new List<StrategyCommand>(availableCommands.News);   //TODO: da rimuovere quando tutti i metodi useranno availableCommands
                commands.AddRange(availableCommands.Runnings);                  //TODO: da rimuovere quando tutti i metodi useranno availableCommands
            }
        }

        //Durante una fase iniziale rimane il campo commands che però dovrebbe essere rimosso in favore della struttura contenute nel CommandsContainer
        //TODO: da rimuovere quando tutti i metodi useranno availableCommands. Attualmente è usato dalle seguenti strategie: 
        //FIO-ECU_Socket_Rx_Strategy e GasNaturalStrategy        
        protected List<StrategyCommand> commands;


        protected CommandsContainer availableCommands;
        protected StrategyRegistry anagrafica;
        protected BaseProtocol baseProtocol;

        protected bool isNotConfigured;
        protected ushort sacIndirizzo;

        public BaseDataManager BaseDataMan { get; set; }

        public abstract StrategyResult Execute(CTRCommunicationMode communicationMode);
        public abstract void Terminate();
        public virtual void EndSession() { }
        public virtual void OffLineExecute(StrategyResult sr) //Inserita per non dover chiamare le funzioni di Post Process del Datamanger
        {
            BaseDataMan.ProcessDati(sr);
        }

        public string CODUTE
        {
            get
            {
                return (anagrafica == null) ? "UNKNOWN" : anagrafica.CODUTE;
            }
        }

        //------------------------------------------------------------------------------------------------

        //Forse sarebbe meglio predisporre delle variabli password / username / profile anzichè passarli come parametri a tutte le funzioni

        /// <summary>
        /// Pubblicazione delle funzioni all'esterno della strategy
        /// </summary>
        /// <param name="rt">Richiesta da eseguire</param>
        /// <param name="sr">Struttura per i risultati (per le Get) o i parametri (per le Set)</param>
        /// <param name="passw"></param>
        /// <returns>Esito esecuzione</returns>
        public virtual bool ExecuteRequest(Request rt, StrategyResult sr, byte[] passw,
            Action<CtrPacket, bool, CTRBaseProtocol> sendPacket,
            Func<byte[]> receivePacket)
        {
            throw new NotImplementedException("Metodo 'ExecuteRequest' non implementato per questo dispositivo");
        }

        /// <summary>
        /// Pubblicazione delle funzioni all'esterno della strategy
        /// </summary>
        /// <param name="rt">Richiesta da eseguire</param>
        /// <param name="sr">Struttura per i risultati (per le Get) o i parametri (per le Set)</param>
        /// <param name="passw"></param>
        /// <returns>Esito esecuzione</returns>
        public virtual bool ExecuteRequest(Request rt, StrategyResult sr, byte[] passw, byte byChannel,
            Action<CtrPacket, bool, CTRBaseProtocol> sendPacket,
            Func<byte[]> receivePacket)
        {
            throw new NotImplementedException("Metodo 'ExecuteRequest' non implementato per questo dispositivo");
        }

        public enum Request
        {
            GetClock,
            SetClock,
            GetIndirizzo,
            SetIndirizzo,
            GetMeterInfo,
            GetStato,
            SetStato,
            SetNuovoIdentificativo,
            GetInternalSoftwareInfo,
            GetGestioneAutomaticaOraLegale,
            SetGestioneAutomaticaOraLegale,
            GetChangeBatteriesInfo,
            SetChangeBatteriesInfo,
            ResetCodaEventi,
            GetEvents,
            //GetCurves,
            //GetTotals,
            SetWuW,
            GetDataByCategoryAndSla,

            GetAllPA,
            GetAnCORR,
            GetBatterieAutonomiaResidua,
            GetCCID,
            GetDiagnostica,
            GetDiagnosticaPrivata,
            GetDisco,
            GetGiornoGas,
            GetGprsDce,
            GetInboundDataCP,
            GetNEM,
            GetPIN,
            GetRifTelServer,
            GetSacReference,
            GetSerialNumber,
            GetShiftClock,
            GetStatoValvola,
            GetTotVB,
            GetTotVBE,
            GetTotVM,
            GetTotVME,
            GetVFA,
            GetVFM,
            GetWakeUP,

            GetTraceCQbH,
            GetTraceCQmH,
            GetTraceCPH,
            GetTraceCTH
        }

        /// <summary>
        /// Sincronizza l'ora in ClockValue con quella del PC eventualmente sfalsandola secondo il GMT e l'Ora Legale presenti nel ClockValue
        /// </summary>
        /// <param name="cv">Struttura da sincronizzare in base ai valori presenti</param>
        public virtual void SyncNow(ref ClockValue cv)
        {
            if (cv.Gmt == -127)
                cv.When = DateTime.Now;
            else
                cv.When = DateTime.UtcNow.AddHours(cv.Gmt + (cv.IsLegal ? 1 : 0));
        }

        public static ClockValue SyncNow(int iTimeZone)
        {
            ClockValue result = new ClockValue();
            result.Gmt = (sbyte)iTimeZone;
            DateTime now = DateTime.Now;
            result.IsLegal = now.IsDaylightSavingTime();
            now = now.ToUniversalTime();
            int iOraLegale = (result.IsLegal) ? 1 : 0;
            result.When = now.AddHours(iTimeZone + iOraLegale);
            return result;
        }

        #region Configuration ===================================================================================================

        protected bool IsInitRequired
        {
            get
            {
                return (anagrafica.FST == "P" || (anagrafica.DTUPD == DateTime.MinValue && anagrafica.PUPD != 0));
            }
        }

        //Non la metto virtual perchè dubito che ci sia mai bisogno di sovrascriverla
        [Flags]
        protected enum PeriodicUpdates
        {
            None = 0,
            Parameters = 1,     //Lenti  PUPP (~30gg) Configuration Parameter
            Informations = 2,   //Veloci PUPD (~10gg) Dati Meter
        }

        protected PeriodicUpdates getAskDataPeriods()
        {
            if (anagrafica.FST == "P")
            {
                //Pdr non inizializzato. Chiedo tutto.
                return PeriodicUpdates.Informations | PeriodicUpdates.Parameters;
            }
            //PeriodicUpdate ParametersRequest = PeriodicUpdate.Parameters;
            //if ((anagrafica.DTUPP == DateTime.MinValue) && (anagrafica.PUPP == 0))
            //{
            //    //Se DTUPP e PUPP non sono valorizzati i parametri vengono richiesti insieme alle informazioni DTUPD (può accadere ad interim ma potrebbe anche essere voluto
            //    ParametersRequest |= PeriodicUpdate.Informations;
            //}
            PeriodicUpdates result = PeriodicUpdates.None;
            //A regime: chiedo gli oggetti del primo gruppo (informazioni 'veloci' in base alla DTUPD e gli oggetti del secondo (parametri 'lenti') in base alla DTUPP
            if (anagrafica.PUPD != 0 && DateTime.Today.Subtract(anagrafica.DTUPD).TotalDays >= anagrafica.PUPD)
            {
                result = PeriodicUpdates.Informations;
            }
            if (anagrafica.PUPP != 0 && DateTime.Today.Subtract(anagrafica.DTUPP).TotalDays >= anagrafica.PUPP)
            {
                result |= PeriodicUpdates.Parameters;
            }
            //Temporaneo
            if ((anagrafica.DTUPP == DateTime.MinValue) && (anagrafica.PUPP == 0) && result != PeriodicUpdates.None)
            {
                //Se DTUPP e PUPP non sono valorizzati i parametri vengono richiesti insieme alle informazioni DTUPD (può accadere ad interim ma potrebbe anche essere voluto
                result |= PeriodicUpdates.Parameters;
            }
            return result;
        }

        //Codice spostato qui dal DLMS per essere usato nel FIO
        //È presente una versione simile (ma con diversi parametri) per il CTR
        protected PeriodicUpdates AskForPeriodicData(StrategyResult sr, ref bool bResultFilled)
        {
            PeriodicUpdates periods = getAskDataPeriods();
            LoggerManager.Debug("ID {0} - Periodic data to read: {1}", anagrafica.CODUTE, periods);
            if (periods.HasFlag(PeriodicUpdates.Informations))
            {
                AskForMeterInformation(sr, ref bResultFilled);
                sr.ComunicInfo.instantDataRead = true;
            }
            if (periods.HasFlag(PeriodicUpdates.Parameters))
            {
                AskForMeterConfigurationParameters(sr, ref bResultFilled);
                sr.ComunicInfo.parametersRead = true;
            }
            return periods;
        }

        protected virtual void AskForMeterInformation(StrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.Info("ID {0} - Method 'AskForMeterInformation' not defined for this strategy ({1})", sr.CODUTE, LogHelper.GetStringAfterLastChar(this.GetType().ToString(), '.'));
        }

        protected virtual void AskForMeterConfigurationParameters(StrategyResult sr, ref bool bResultFilled)
        {
            LoggerManager.Info("ID {0} - Method 'AskForMeterConfigurationParameters' not defined for this strategy ({1})", sr.CODUTE, LogHelper.GetStringAfterLastChar(this.GetType().ToString(), '.'));
        }

        #endregion

    }

    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                                                   C O M M A N D S                                                  ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================
    public abstract class CommandsFromMDM<T>
    {
        public string ErrorMessage { get; protected set; }
        public List<T> Encode(StrategyCommand sc) //(string sKey, string value)
        {
            try
            {
                //sc.Key = MapCommand.RevertMapping(sc.Key);
                MdmCommand CommandCode = (MdmCommand)Enum.Parse(typeof(MdmCommand), sc.Key, true);
                return Encode(CommandCode, sc.Value);
            }
            catch (ArgumentException) //Sollevata da 'Enum.Parse' in caso di stringa non riconosciuta come comando
            {
                LoggerManager.GetInstance().Write(string.Format("Command unknown: {0}:{1}({2})", sc.Command, sc.Key, sc.Value), LoggerLevel.Warning, LoggerTypes.TextFile);
                return null;
                //return OldFormatCommand(sc);
            }
            catch (Exception ex)
            {
                //Log errore nel parsing
                ErrorMessage = string.Format("Exception parsing command '{0}': {1}", sc.Key, ex.ToString());
                return null;
            }
        }

        //************************************************************************

        protected virtual List<T> Encode(MdmCommand CommandCode, string value)
        {
            int iParameterRequired = -1;
            //int iBadParameter = 0; TODO (Simone) potrebbe essere utile per tenere traccia del parametro che è non valido
            string[] sValues = value.Split(';');
            try
            {
                switch (CommandCode)
                {
                    case MdmCommand.RAW:
                        iParameterRequired = 2;
                        if (sValues.Length == 2)
                        {
                            return Command_RAW(sValues[0], sValues[1]);
                        }
                        break;
                    case MdmCommand.RIFTEL10:
                        iParameterRequired = 3;
                        if (sValues.Length == 3)
                        {
                            ushort porta = ushort.Parse(sValues[2]);
                            return Command_RifTel10(sValues[0], sValues[1], porta);
                        }
                        break;
                    case MdmCommand.WAKEUP1:
                        iParameterRequired = 8;
                        if (sValues.Length == 8)
                        {
                            CallingWindow cw = new CallingWindow();

                            cw.tipo = sValues[0][0];
                            cw.durataSecondi = int.Parse(sValues[1]);

                            cw.anno_start = 0xFFFF;
                            cw.mese_start = 0xFF;
                            cw.giorno_start = 0xFF;
                            cw.giornoSettimana_start = 0xFF;

                            cw.ora_start = byte.Parse(sValues[2]);
                            cw.minuti_start = byte.Parse(sValues[3]);
                            cw.secondi_start = byte.Parse(sValues[4]);
                            cw.ora_end = byte.Parse(sValues[5]);
                            cw.minuti_end = byte.Parse(sValues[6]);
                            cw.secondi_end = byte.Parse(sValues[7]);
                            return Command_WakeUp1(cw);
                        }
                        break;
                    case MdmCommand.PDR:
                        iParameterRequired = 1;
                        if (sValues.Length == 1)
                        {
                            return Command_PDR(sValues[0]);
                        }
                        break;
                    case MdmCommand.OFG:
                        iParameterRequired = 1;
                        if (sValues.Length == 1)
                        {
                            byte OraFineGiornoGas = byte.Parse(sValues[0]);
                            if (OraFineGiornoGas >= 24)
                                throw new Exception("Not a valid hour");
                            return Command_OFG(OraFineGiornoGas);
                        }
                        break;
                    case MdmCommand.DSTHANDLING:
                        iParameterRequired = 5;
                        if (sValues.Length == 5)
                        {
                            int iEnable = int.Parse(sValues[0]);
                            byte byStartMonth = byte.Parse(sValues[1]);
                            byte byStartDay = byte.Parse(sValues[2]);
                            byte byEndMonth = byte.Parse(sValues[3]);
                            byte byEndDay = byte.Parse(sValues[4]);
                            //Occorre accettare come valido il valore di mese uguale a zero per significare la data CEE standard
                            if (byStartMonth > 12 ||
                                byEndMonth > 12 ||
                                (byStartMonth != 0 && byStartDay > DateTime.DaysInMonth(2001, byStartMonth)) ||
                                (byStartMonth != 0 && byEndDay > DateTime.DaysInMonth(2001, byEndMonth)))
                                throw new Exception("Not a valid date");
                            return Command_DSTHandling(iEnable != 0, byStartMonth, byStartDay, byEndMonth, byEndDay);
                        }
                        break;
                    case MdmCommand.DISCONNECT_CONTROL:
                        iParameterRequired = 6;
                        if (sValues.Length == 6)
                        {
                            //Il CTR ha più parametri, qui ne uso uno solo.
                            //Quando (e se) sarà implementata una gestione simile dei comandi anche nel CTR andrà modificato il parsing ed il numero di parametri passati
                            //return Command_DisconnectControl(sValues[0].ToUpper());
                            return Command_DisconnectControl(sValues);
                        }
                        break;
                    default:
                        ErrorMessage = string.Format("Command '{0}' is not used by this type of device", CommandCode);
                        return null;
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = string.Format("Exception parsing command '{0}': {1}", CommandCode, ex.ToString());
                return null;
            }
            ErrorMessage = string.Format("Wrong number of parameters for '{0}' command: provided {1} instead of {2}", CommandCode, sValues.Length, iParameterRequired);
            return null;
        }

        //protected virtual List<T> OldFormatCommand(StrategyCommand sc)
        //{
        //    ErrorMessage = string.Format("Command unknown: {0}:{1}", sc.Command, sc.Key);
        //    return null;
        //}

        protected virtual List<T> Command_RAW(string sAddress, string sPayload)
        {
            ErrorMessage = string.Format("'RAWcommand' command not implemented");
            return null;
        }
        protected virtual List<T> Command_RifTel10(string tipo, string indirizzo, ushort porta)
        {
            ErrorMessage = string.Format("'RIFTEL10' command not implemented");   //TODO descrivere il tipo T in modo da dare evidenza alla mancanza
            return null; // default(T);
        }
        protected virtual List<T> Command_WakeUp1(CallingWindow cw)
        {
            ErrorMessage = string.Format("'WakeUp1' command not implemented");   //TODO descrivere il tipo T in modo da dare evidenza alla mancanza
            return null; // default(T);
        }
        protected virtual List<T> Command_PDR(string sPDRcode)
        {
            ErrorMessage = string.Format("'PDR' command not implemented");   //TODO descrivere il tipo T in modo da dare evidenza alla mancanza
            return null; // default(T);
        }
        protected virtual List<T> Command_OFG(byte OraFineGiornoGas)
        {
            ErrorMessage = string.Format("'OFG' command not implemented");   //TODO descrivere il tipo T in modo da dare evidenza alla mancanza
            return null; // default(T);
        }
        protected virtual List<T> Command_DSTHandling(bool bEnable, byte byStartMonth, byte byStartDay, byte byEndMonth, byte byEndDay)
        {
            ErrorMessage = string.Format("'DSTHandling' command not implemented");
            return null;
        }
        protected virtual List<T> Command_DisconnectControl(string[] command)
        {
            ErrorMessage = string.Format("'Disconnect Control' command not implemented");
            return null;
        }
        //protected virtual List<T> Command_AutoConnect(CallingWindow[] cwArray)
        //{
        //    ErrorMessage = string.Format("'AutoConnect' command not implemented");   //TODO descrivere il tipo T in modo da dare evidenza alla mancanza
        //    return null; // default(T);
        //}
        //protected virtual List<T> Command_Download(string sFileName, string CIA, string VF, string sSignature, DateTime ActivationDate)
        //{
        //    ErrorMessage = string.Format("'Download' command not implemented");
        //    return null;
        //}

        //Questa classe statica serve per annullare gli effetti della tabella MAP dell'MDM. Utile solo durante la transizione al nuovo metodo
        //public static class MapCommand
        //{
        //    //Ripresenta i comandi generici al posto di quelli specifici
        //    //Serve per annullare gli effetti della MAP (finchè sarà in funzione)
        //    private static Dictionary<string, string> OldMap = new Dictionary<string, string>();
        //    static MapCommand()
        //    {
        //        //DLMS
        //        OldMap.Add("0;0;25;7;128;255", "RIFTEL10");
        //        OldMap.Add("0;0;96;1;10;255", "PDR");
        //        OldMap.Add("7;0;0;12;66;255", "CO2C");
        //        OldMap.Add("7;0;0;12;45;255", "GASDENSITY");
        //        OldMap.Add("7;0;0;12;61;255", "H2C");
        //        OldMap.Add("7;0;0;12;60;255", "N2C");
        //        OldMap.Add("7;0;0;12;54;255", "PCS");
        //        OldMap.Add("7;0;0;12;67;255", "CH4C");
        //        OldMap.Add("7;0;0;12;46;255", "RELDENSITY");
        //        OldMap.Add("7;0;0;12;65;255", "COC");
        //        OldMap.Add("7;0;49;2;0;255", "AIRDENSITY");
        //        OldMap.Add("7;0;0;7;2;255", "INPUTPULSEWEIGHT");
        //        OldMap.Add("0;0;25;11;128;255", "WAKEUP1");
        //        //Itron
        //        OldMap.Add("0;0;25;1;128;255", "GPRSAPN");
        //    }
        //    public static string RevertMapping(string sValue)
        //    {
        //        if (OldMap.ContainsKey(sValue))
        //            return OldMap[sValue];
        //        return sValue;
        //    }
        //}
    }
}
