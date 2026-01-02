using PersistentStore;
using SACObjects.Communications.DataManagers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using Terranova.Tamm.Mappers.Hes.V1.Terranova.DeviceEvents;
using static SACObjects.Communications.DataManagers.DlmsObjectInfo;

namespace SACObjects.Communications.Strategies
{
    public class DlmsUniTspp4FiorentiniHmeGprsStrategyTnv : DlmsUniTspp4SamgasStrategyTnv
    {
        public DlmsUniTspp4FiorentiniHmeGprsStrategyTnv(DlmsProtocolTnv protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commands)
            : base(protocol, anagrafica, commands)
        {
            BaseDataMan.EventsInfoMapper = EventInfoMapper;

            //Siccome non sono domestici hanno le curve abilitate di default
            HourlyLoadProfiles.IsImplemented = true;
            HourlyLoadProfiles.IsModuleActive = true;
            HourlyLoadProfiles.ActivationDate = DateTime.MinValue;
            ForceAskStatusValve = true;
        }


        //Ovveride necessario perchè il FiorentiniHmeGprs cambia il dizionario eventi sulla base della versione del firmware 
        //(almeno secondo la vecchia gestione SAC)
        protected override void UpdateEventMapperConditioned(IStrategyResult sr)
        {
            if (anagrafica.VF != sr.MeterInfo?.VF)
            {
                DeviceFirmwareVersion = new FiorentiniAquoNBioTFirmwareVersion(anagrafica.VF);
                BaseDataMan.EventsInfoMapper = DeviceEventsMapper.GetEventsInfoMapper(anagrafica.COST, DeviceFirmwareVersion);
            }
        }


        #region Personalizzazioni Strategia

        /*
            [19/05/25] Il FIORENTINI_HME_GPRS non risponde alla richiesta di CF se ha il registro degli eventi metrologici pieno.
                Per questo è necessaro, verificare a inizio chiamata se pende un comando di reset del registro e, in caso positivo,
                eseguire come prima azione il reset. Poi si può procedere con la normale strategia.
                Se non pende il comando di reset del registro, si può procedere con la normale strategia.
                Indipendentemente dall'esito del reset, si deve procede con la normale strategia.
         */

        protected override bool ExecuteStandardStrategy(IStrategyResult sr)
        {
            //Si controlla se è necessario fare il reset degli eventi, poi si esegue la strategia standard
            CheckResetEventQueue(availableCommands.News, sr);

            //Per sicurezza, si mette il risultato della comunicazione a OK_OK: bisogna proseguire indipendentemente 
            //da come è andata l'esecuzione del comando
            sr.CommunicationResult = MeterCommunicationResult.OK_OK;

            return base.ExecuteStandardStrategy(sr);
        }

        /// <summary>
        /// Controlla se ci sono comandi di reset del registro eventi metrologici
        /// </summary>
        /// <param name="commandList"></param>
        /// <param name="sr"></param>
        private void CheckResetEventQueue(List<StrategyCommand> commandList, IStrategyResult sr)
        {
            StrategyCommand ResetCommand = commandList.FirstOrDefault(c => string.Equals(c.Key, nameof(MdmCommand.RESET_EVE_MET), StringComparison.OrdinalIgnoreCase));

            if (ResetCommand != null)
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} Need to start communication with a reset of metrological event queue");
                DoCommand(commandList, ResetCommand, sr);
            }
            else
            {
                //Se non ci sono comandi di reset del registro eventi, si può procedere con la normale strategia
                LoggerManager.Debug($"ID {anagrafica.IDTLT} No reset of metrological event queue needed. Start with normal strategy");
            }
        }

        /// <summary>
        /// Esegue il comando passato come parametro, lo elimina dalla lista dei comandi passatagli e inserisce il risultato nella lista dei risultati in strategy result
        /// </summary>
        /// <param name="commandList"></param>
        /// <param name="command"></param>
        /// <param name="sr"></param>
        private void DoCommand(List<StrategyCommand> commandList, StrategyCommand command, IStrategyResult sr)
        {
            //Istanzio un encoder dei comandi
            UniTsCommandsFromMdmTnv CommandEncoder = SpecificCommandHandler;

            //Eseguo il comando
            (StatoComando Esito, string ErrorMsg) = PerformCommandExecution(CommandEncoder, command);

            //Rimuovo il comando dalla lista dei comandi (non deve essere eseguito più di una volta)
            commandList.Remove(command);

            //Creo il risultato del comando
            MeterCommandResult CommandResult = new MeterCommandResult
            {
                DataExe = dlmsBaseDataManagerTnv.BaseTime.ConvertUTCToRemoteTime(DateTime.UtcNow),
                Ticket = command.Ticket,
                Esito = Esito,
                FailureRson = ErrorMsg
            };

            //Aggiungo il risultato del comando alla lista dei risultati
            sr.CommandResults.Add(CommandResult);
        }

        /// <summary>
        /// Esegue il comando passato come parametro
        /// </summary>
        /// <param name="commandEncoder"></param>
        /// <param name="command"></param>
        /// <returns></returns>
        private (StatoComando Esito, string ErrorMsg) PerformCommandExecution(UniTsCommandsFromMdmTnv commandEncoder, StrategyCommand command)
        {
            try
            {
                List<DlmsRequestData> Requests = commandEncoder.Encode(command);

                //Se l'encoder ha restituito null, significa che non è riuscito a codificare il comando
                if (Requests == null)
                {
                    LoggerManager.Info($"ID {anagrafica.IDTLT} Ticket {command.Ticket}: {commandEncoder.ErrorMessage}");
                    return (StatoComando.Ko, $"Error encoding command: {commandEncoder.ErrorMessage}");
                }

                LoggerManager.Debug($"ID {anagrafica.IDTLT} Need to perform {Requests.Count} requests to execute ticket {command.Ticket}");
                for (int i = 0; i < Requests.Count; i++)
                {
                    DlmsRequestData Request = Requests[i];
                    StatoComando TmpEsito = Request.PerformRequest(anagrafica.IDTLT, this);
                    if (TmpEsito != StatoComando.Ok)
                    {
                        LoggerManager.Info($"ID {anagrafica.IDTLT} Ticket {command.Ticket}: command executed with result {TmpEsito} - {commandEncoder.ErrorMessage}");
                        return (TmpEsito, $"Error executing command {command.Ticket}: {TmpEsito} performing request n.{i + 1} of {Requests.Count}");
                    }
                }
                //se ho eseguito tutto senza errori, ritorno ok
                LoggerManager.Debug($"ID {anagrafica.IDTLT} Ticket {command.Ticket}: executed successfully");
                return (StatoComando.Ok, string.Empty);
            }
            catch (Exception e)
            {
                //stampo tutta l'eccezione (incluso lo stack), ma non la lancio
                LoggerManager.Error($"ID {anagrafica.IDTLT} Exception executing command: {e}");
                return (StatoComando.Ko, $"Exception executing command: {e.Message}");
            }
        }

        #endregion Personalizzazioni Strategia


        protected override void PreSetFirmwareUpdateParameters()
        {
            CreateStandardParameters();
        }

        public override int GrandezzaPerTraceMeasure(OutType Grandezza)
        {
            //Come Texnopark
            switch (Grandezza)
            {
                case OutType.Tot_Vb_g:
                    return 0;
                case OutType.Tot_Vme_g:
                    return 1;
                case OutType.Qb_h:
                    return 2;
                default:
                    return -1;
            }
        }

        protected override UniTsCommandsFromMdmTnv SpecificCommandHandler
        {
            get
            {
                return new UniTsFiorentiniHmeCommandsFromMdmTnv(this);
            }
        }

        /// <summary>
        /// Metodo per la selezione degli OBIS da leggere con la periodiche veloci (ogni PUPD giorni)
        /// </summary>
        /// <param name="EntitiesToRead"></param>
        protected override void SetCustomEntitiesForPeriodicInformationRead(List<(DlmsObjectId, DlmsAttributeId)> EntitiesToRead)
        {
            EntitiesToRead.AddRange(BatteriesResidualInfoGroup);
            EntitiesToRead.Add((DlmsObjectId.GSM_Diagnostic, DlmsAttributeId.Attr6));
        }

        protected override DlmsUniTsDataManagerTnv.DlmsScript SetupDlmsScript(string obisCode, UInt16 Selector)
        {
            return new DlmsUniTsDataManagerTnv.DlmsScript(obisCode, Selector);
        }
    }

    // ==========================================================================================================================
    // ===                                                                                                                    ===
    // ===                                                   C O M M A N D S                                                  ===
    // ===                                                                                                                    ===
    // ==========================================================================================================================
    public class UniTsFiorentiniHmeCommandsFromMdmTnv : UniTsSamgasCommandsFromMdmTnv  // Clyde CS
    {
        public UniTsFiorentiniHmeCommandsFromMdmTnv(DlmsBaseStrategyTnv strategy) : base(strategy) { }

        protected override void BuildParameterForPdrSet(DataParametersBuilder dpb, string sPDRcode)
        {
            dpb.AddVisibleString(sPDRcode);
        }
    }
}
