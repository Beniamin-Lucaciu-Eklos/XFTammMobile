using PersistentStore;
using SACObjects.Abstractions;
using SACObjects.Abstractions.SharedHelpers;
using SACObjects.Communications.Protocols;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using Terranova.CrossPlatform.Core.Diagnostics.TUF;
using static SACObjects.Communications.DataManagers.CtzInfo;
using static SACObjects.Communications.DataManagers.SharedInfo;

namespace SACObjects.Communications.Strategies
{
    public class ContazNbiotDataDownloadStrategy : ContazNbiotStrategy
    {
        private readonly CtzObjects[] infoObjects = new CtzObjects[] { CtzObjects.Status };
        private int infoObjectsIndex = 0;

        private readonly CtzObjects[] paramObjects = new CtzObjects[] { CtzObjects.ConnectionParams };
        private int paramObjectsIndex = 0;

        private CtzCommandStateMachine currentCommandStateMachine;
        private int? ratTimer = null;

        public ContazNbiotDataDownloadStrategy(ContazNBIoTProtocol protocol, StrategyRegistryEnhanced anagrafica, CommandsContainer commandsContainer)
            : base(protocol, anagrafica, commandsContainer)
        {
            commandListManager = new CommandListsManager(availableCommands);

            allowedPacketsForDownloadData();
            executeStrategyStep = ExecuteStepForDataDownload;
            exitPhase = UDPStrategyPhase.CommandResults;
        }

        private int? getRatTimer()
        {
            //TMBL [SHARING ConfigurationManager]
            int? ctzRatTimer = SacApplication.Current.Options.CtzRatTimer;
            return ctzRatTimer;
        }

        //public override StrategyResult Execute(CommunicationMode communicationMode)
        //{
        //    throw new NotImplementedException();
        //}

        private void allowedPacketsForDownloadData()
        {
            allowedPackets = new Dictionary<UDPStrategyPhase, CtzPacketType[]>
            {
                { UDPStrategyPhase.BeforeConnection, new CtzPacketType[] { CtzPacketType.Connection } },
                { UDPStrategyPhase.Connected, new CtzPacketType[] { CtzPacketType.Null } },
                { UDPStrategyPhase.Initialization, new CtzPacketType[] { CtzPacketType.Null, CtzPacketType.Read, CtzPacketType.Write } },
                { UDPStrategyPhase.Informations, new CtzPacketType[] { CtzPacketType.Null, CtzPacketType.Read } },
                { UDPStrategyPhase.Parameters, new CtzPacketType[] { CtzPacketType.Null, CtzPacketType.Read } },
                { UDPStrategyPhase.ParametersAdditional, new CtzPacketType[] { CtzPacketType.Null, CtzPacketType.Read, CtzPacketType.Write } },
                { UDPStrategyPhase.ClockSetting, new CtzPacketType[] { CtzPacketType.Null, CtzPacketType.Read, CtzPacketType.Write } },
                { UDPStrategyPhase.DataRequest, new CtzPacketType[] { CtzPacketType.Null, CtzPacketType.DataRecord, CtzPacketType.DataEnd } },
                { UDPStrategyPhase.Commands, new CtzPacketType[] { CtzPacketType.Null, CtzPacketType.Read, CtzPacketType.Write } },
                { UDPStrategyPhase.CommandResults, new CtzPacketType[] { CtzPacketType.Null } },
                { UDPStrategyPhase.EndSession, new CtzPacketType[] { CtzPacketType.Null, CtzPacketType.Read, CtzPacketType.Write } }
            };
        }

        private PacketsContainer ExecuteStepForDataDownload(byte[] receivedPacket, CtzPacketType receivedPacketType, IStrategyResult sr)
        {
            switch (phase)
            {
                case UDPStrategyPhase.BeforeConnection:
                    return ExecuteConnection(receivedPacket, sr);

                case UDPStrategyPhase.Connected:
                case UDPStrategyPhase.Initialization:
                    return ExecuteInitialization(receivedPacketType, receivedPacket, sr);

                case UDPStrategyPhase.Informations:
                    return ExecutePeriodicInformationsRequest(receivedPacketType, receivedPacket, sr);

                case UDPStrategyPhase.Parameters:
                    return ExecutePeriodicParametersRequest(receivedPacketType, receivedPacket, sr);

                case UDPStrategyPhase.ParametersAdditional:
                    return ExecutePeriodicParametersAdditionalRequest(receivedPacketType, receivedPacket, sr);

                case UDPStrategyPhase.ClockSetting:
                    return ExecuteAdjustClock(receivedPacketType, receivedPacket, sr);

                case UDPStrategyPhase.DataRequest:
                    return ExecuteDataRequest(receivedPacketType, receivedPacket, sr);

                case UDPStrategyPhase.Commands:
                    return ExecuteCommand(receivedPacketType, receivedPacket, sr);

                case UDPStrategyPhase.CommandResults:
                    return ExecuteCommandResults(sr);

                case UDPStrategyPhase.EndSession:
                    return ExecuteEndSession(sr);
            }
            return null;
        }


        public override PacketsContainer ExecuteStep(byte[] receivedPacket, IStrategyResult sr)
        {
            CtzPacketType receivedPacketType = CtzObjectInfo.getPacketType(receivedPacket);

            if (!CheckPacket(receivedPacketType, phase))
            {
                //Termino la sessione
                phase = exitPhase;
                return ExecuteStep(null, sr);
            }

            if (phase == UDPStrategyPhase.BeforeConnection)
            {
                //Popolo il CNCID con l'IDTLT della stessa strategyResult per fare in modo che il campo CNCID venga 
                //popolato nella tabella LET. Questo servirà poi all'MDM per stabilire il legame tra meter ed hub.
                //Per prudenza popolo il CNCID solo dopo che il meter ha inviato la risposta alla richiesta di connessione.
                sr.CNCID = sr.IDTLT;
            }

            if (executeStrategyStep != null)
                return executeStrategyStep(receivedPacket, receivedPacketType, sr);

            return null;
        }


        private PacketsContainer ExecuteInitialization(CtzPacketType receivedPacketType, byte[] receivedPacket, IStrategyResult sr)
        {
            phase = UDPStrategyPhase.Initialization;
            sr.Bookmark = BookMarks.Periodics;
            byte[] buffer = new byte[0];

            if (/*(anagrafica.DTUPP == null) ||*/ (anagrafica.DTUPP == DateTime.MinValue) || (anagrafica.DTUPP.Date < anagrafica.DTI.Date))
            {
                if (receivedPacketType == CtzPacketType.Null)
                {
                    //Invio il comando per leggere l'oggetto 6
                    buffer = ((ContazNBIoTProtocol)baseProtocol).buildRequestPacket(CtzObjects.OfflineProgram);
                    if (buffer == null)
                    {
                        LoggerManager.Warn($"ID {anagrafica.IDTLT} Error in creating packet to read object {CtzObjects.OfflineProgram}");
                        phase = UDPStrategyPhase.EndSession;
                        return ExecuteStep(null, sr);
                    }
                    return new PacketsContainer(buffer);
                }
                else
                {
                    CtzObjects ctZobj = (CtzObjects)receivedPacket[3];
                    if (ctZobj != CtzObjects.OfflineProgram)
                    {
                        LoggerManager.Warn($"ID {anagrafica.IDTLT} Warning, unexpected object {ctZobj}");
                        phase = UDPStrategyPhase.EndSession;
                        return ExecuteStep(null, sr);
                    }

                    if (receivedPacketType == CtzPacketType.Read)
                    {
                        bool extracted = ctzDataManager.EstraiDati(receivedPacket, sr);
                        //Se l'estrazione del dato è andata a buon fine, significa che ho ricevuto la risposta alla 
                        //richiesta dell'oggetto 6 ed ho la lista degli istanti di lettura attualmente configurati 
                        //sull'apparato.
                        //Posso esaminare la lista per decidere se devo modificarla o no.

                        //Se l'estrazione del dato è fallita non ho ricavato la lista degli istanti di lettura dei meter 
                        //quindi non sono in grado di sapere se devo modificarla o lasciarla stare così come è.
                        //Nel dubbio la lascio stare così come è.
                        //La fase di inizializzazione è finita. Passo alla fase successiva.
                        if (!extracted)
                        {
                            LoggerManager.Warn($"ID {anagrafica.IDTLT} Warning, initializing error: error in extracting data");
                            //((CtzExtraInfo)sr.InternalInfo).RdmStructs = createDefaultRdmStructs();
                            phase = UDPStrategyPhase.Informations;
                            return ExecuteStep(null, sr);
                        }

                        //Ho estratto la configurazione corrente. Se sono configurate delle letture orarie le cancello 
                        //e ci metto la mia. Se non ci sono letture orarie allora non faccio niente, la fase di 
                        //inizializzazione finisce qui e passo alla fase successiva.
                        if (!offlineConfigMustBeChanged(((CtzExtraInfo)sr.InternalInfo).RdmStructs))
                        {
                            phase = UDPStrategyPhase.Informations;
                            return ExecuteStep(null, sr);
                        }

                        buffer = OfflineObjectMeterInit(((CtzExtraInfo)sr.InternalInfo).RdmStructs);
                        if (buffer == null)
                        {
                            LoggerManager.Warn($"ID {anagrafica.IDTLT} Warning, initializing error");
                            phase = UDPStrategyPhase.EndSession;
                            return ExecuteStep(null, sr);
                        }
                        return new PacketsContainer(buffer);
                    }
                    else if (receivedPacketType == CtzPacketType.Write)
                    {
                        //Arrivata la risposta all'oggetto 6. Esco.
                        phase = UDPStrategyPhase.Informations;
                        return ExecuteStep(null, sr);
                    }
                }
            }
            else
            {
                phase = UDPStrategyPhase.Informations;
                return ExecuteStep(null, sr);
            }

            LoggerManager.Warn($"ID {anagrafica.IDTLT} Warning, initializing error");
            phase = UDPStrategyPhase.EndSession;
            return ExecuteStep(null, sr);
        }


        private PacketsContainer ExecutePeriodicInformationsRequest(CtzPacketType receivedPacketType, byte[] receivedPacket, IStrategyResult sr)
        {
            phase = UDPStrategyPhase.Informations; //Inutile? No! c'e anche la strategia di reset
            sr.Bookmark = BookMarks.Periodics;
            byte[] buffer = new byte[0];

            PeriodicUpdate periods = GetAskDataPeriods();
            if (periods.HasFlag(PeriodicUpdate.Informations))
            {
                if (receivedPacketType == CtzPacketType.Read)
                {
                    bool extracted = ctzDataManager.EstraiDati(receivedPacket, sr);
                    //Se l'estrazione del dato è fallita emetto un log, ma continuo la esecuzione della fase di richiesta
                    //delle informazioni periodiche perchè potrei ottenere altri dati  dai pacchetti successivi.
                    if (!extracted)
                    {
                        CtzObjects ctZobj = (CtzObjects)receivedPacket[3];
                        LoggerManager.Warn($"ID {anagrafica.IDTLT} Error in extracting object {ctZobj}");
                    }
                }
                if (infoObjectsIndex < infoObjects.Length)
                {
                    buffer = ((ContazNBIoTProtocol)baseProtocol).buildRequestPacket(infoObjects[infoObjectsIndex++]);
                    if (buffer == null)
                    {
                        LoggerManager.Warn($"ID {anagrafica.IDTLT} Error in creating packet to read object {paramObjects[paramObjectsIndex++]}");
                        phase = UDPStrategyPhase.EndSession;
                        return ExecuteStep(null, sr);
                    }
                    return new PacketsContainer(buffer);
                }
                else
                {
                    sr.ComunicInfo.informations = ComInfo.PeriodicDataRead.Done;
                }
            }

            phase = UDPStrategyPhase.Parameters;
            return ExecuteStep(null, sr);
        }


        private PacketsContainer ExecutePeriodicParametersRequest(CtzPacketType receivedPacketType, byte[] receivedPacket, IStrategyResult sr)
        {
            phase = UDPStrategyPhase.Parameters;
            sr.Bookmark = BookMarks.Periodics;
            byte[] buffer = new byte[0];

            PeriodicUpdate periods = GetAskDataPeriods();
            if (periods.HasFlag(PeriodicUpdate.Parameters))
            {
                if (receivedPacketType == CtzPacketType.Read)
                {
                    bool extracted = ctzDataManager.EstraiDati(receivedPacket, sr);
                    //Se l'estrazione del dato è fallita emetto un log, ma continuo la esecuzione della fase di richiesta
                    //dei parametri periodici perchè potrei ottenere altri dati  dai pacchetti successivi.
                    if (!extracted)
                    {
                        CtzObjects ctZobj = (CtzObjects)receivedPacket[3];
                        LoggerManager.Warn($"ID {anagrafica.IDTLT} Error in extracting object {ctZobj}");
                    }
                }
                if (paramObjectsIndex < paramObjects.Length)
                {
                    buffer = ((ContazNBIoTProtocol)baseProtocol).buildRequestPacket(paramObjects[paramObjectsIndex++]);
                    if (buffer == null)
                    {
                        LoggerManager.Warn($"ID {anagrafica.IDTLT} Error in creating packet to read object {paramObjects[paramObjectsIndex++]}");
                        phase = UDPStrategyPhase.EndSession;
                        return ExecuteStep(null, sr);
                    }
                    return new PacketsContainer(buffer);
                }
                else
                {
                    sr.ComunicInfo.parameters = ComInfo.PeriodicDataRead.Done;
                    phase = UDPStrategyPhase.ClockSetting;

                    //Ho finito la fase parameters vedo se devo passare alla fase parameters additional per
                    //scrivere il rat timer o se posso andare direttamente alla fase clock.
                    if ((deviceProtoType == CtzDeviceProtocol.Rev01) ||
                        (deviceProtoType == CtzDeviceProtocol.Rev02) ||
                        (deviceProtoType == CtzDeviceProtocol.Rev10) ||
                        (deviceProtoType == CtzDeviceProtocol.Rev20))
                    {
                        ratTimer = getRatTimer();
                        if (ratTimer != null)
                        {
                            //Devo scrivere il rat timer. Passo alla fase parameters additional.
                            phase = UDPStrategyPhase.ParametersAdditional;
                        }
                    }
                }
            }
            else
            {
                phase = UDPStrategyPhase.ClockSetting;
            }
            return ExecuteStep(null, sr);
        }


        private PacketsContainer ExecutePeriodicParametersAdditionalRequest(CtzPacketType receivedPacketType, byte[] receivedPacket, IStrategyResult sr)
        {
            //Entro in questo stato dalla fase di PeriodicParameters.
            //Posso entrare qui dentro solo se:
            //1) In questa comunicazione dovevo chiedere i parametri periodici
            //2) Ho già chiesto i parametri periodici e tutto è andato a buon fine
            //3) L'hub è un Rev01
            //4) Rat timer non è nullo

            //Posso risparmiarmi tutti i controlli a monte. Però non so se tra gli oggetti da chiedere per i
            //parametri periodici c'era anche l'oggetto 8. Ci dovrebbe essere ma gli oggetti sono programmabili,
            //quindi non posso esserne sicuro.
            //Per capirlo vado a vedere nella strategyResult se ci sono dei parametri che derivano dalla estrazione
            //dell'oggetto 8.
            //sr.CurrentDeviceConfiguration.SacReferences non viene creato automaticamente nel momento in cui si
            //crea la strategyResult, ma viene creato dai datamanager solo quando si è ricevuto il dato, quindi, 
            //per essere certo di aver già chiesto l'oggetto 8, posso verificare la presenza di 
            //sr.CurrentDeviceConfiguration.SacReferences

            phase = UDPStrategyPhase.ParametersAdditional;
            bool connParamsObjectPresent = sr.CurrentDeviceConfiguration.SacReferences != null;
            byte[] buffer = new byte[0];

            if (receivedPacketType == CtzPacketType.Null)
            {
                if (!connParamsObjectPresent)
                {
                    //Se non ho ancora chiesto l'ogetto 8 lo chiedo.
                    buffer = ((ContazNBIoTProtocol)baseProtocol).buildRequestPacket(CtzObjects.ConnectionParams);
                    if (buffer == null)
                    {
                        LoggerManager.Warn($"ID {anagrafica.IDTLT} Error in creating packet to read object {CtzObjects.ConnectionParams}");
                        phase = UDPStrategyPhase.EndSession;
                        return ExecuteStep(null, sr);
                    }
                    return new PacketsContainer(buffer);
                }
                else
                {
                    //Qui devo creare il pacchetto per scrivere l'oggetto 8 con il rat timer
                    buffer = BuildPacketForRatTimer(sr);
                    if (buffer == null)
                    {
                        LoggerManager.Warn($"ID {anagrafica.IDTLT} Error in creating packet to write object {CtzObjects.ConnectionParams}");
                        phase = UDPStrategyPhase.EndSession;
                        return ExecuteStep(null, sr);
                    }
                    return new PacketsContainer(buffer);
                }
            }
            else
            {
                CtzObjects ctZobj = (CtzObjects)receivedPacket[3];
                if (receivedPacketType == CtzPacketType.Read)
                {
                    //Estraggo comunque il pacchetto arrivato
                    bool extracted = ctzDataManager.EstraiDati(receivedPacket, sr);
                    //Se l'estrazione del dato è fallita non abbatto la chiamata, ma non posso scrivere il rat timer
                    //Quindi posso passare alla fase successiva
                    if (!extracted)
                    {
                        LoggerManager.Warn($"ID {anagrafica.IDTLT} Warning, error in extracting data");
                        phase = UDPStrategyPhase.ClockSetting;
                        return ExecuteStep(null, sr);
                    }

                    //L'unica risposta read che posso ricevere in questa fase è la risposta alla 
                    //lettura dell'oggetto 8 nel caso in cui abbia dovuto chiederlo.
                    if (ctZobj != CtzObjects.ConnectionParams)
                    {
                        LoggerManager.Warn($"ID {anagrafica.IDTLT} Unwaited packet in phase {phase}");
                        phase = UDPStrategyPhase.EndSession;
                        return ExecuteStep(null, sr);
                    }

                    //Qui devo creare il pacchetto per scrivere l'oggetto 8 con il rat timer
                    buffer = BuildPacketForRatTimer(sr);
                    if (buffer == null)
                    {
                        LoggerManager.Warn($"ID {anagrafica.IDTLT} Error in creating packet to write object {CtzObjects.ConnectionParams}");
                        phase = UDPStrategyPhase.EndSession;
                        return ExecuteStep(null, sr);
                    }
                    return new PacketsContainer(buffer);
                }
                else if (receivedPacketType == CtzPacketType.Write)
                {
                    //L'unica risposta write che posso ricevere in questa fase è la risposta alla scrittura dell'oggetto 8
                    if (ctZobj == CtzObjects.ConnectionParams)
                    {
                        phase = UDPStrategyPhase.ClockSetting;
                        return ExecuteStep(null, sr);
                    }
                    else
                    {
                        LoggerManager.Warn($"ID {anagrafica.IDTLT} Unwaited packet in phase {phase}");
                        phase = UDPStrategyPhase.EndSession;
                        return ExecuteStep(null, sr);
                    }
                }
            }
            return new PacketsContainer(buffer);
        }


        private PacketsContainer ExecuteAdjustClock(CtzPacketType receivedPacketType, byte[] receivedPacket, IStrategyResult sr)
        {
            phase = UDPStrategyPhase.ClockSetting;
            sr.Bookmark = BookMarks.Clock;
            byte[] buffer = new byte[0];
            if (receivedPacketType == CtzPacketType.Null)
            {
                buffer = ((ContazNBIoTProtocol)baseProtocol).buildRequestPacket(CtzObjects.Clock);
            }
            else if (receivedPacketType == CtzPacketType.Read)
            {
                //Ho ricevuto la risposta alla richiesta di clock
                //Se l'estrazione del dato è fallita non abbatto la chiamata e passo alla fase successiva.
                //Potrei anche inserire in diagnostica la segnalazione di disallineamento clock. 
                //Per adesso non lo faccio.
                bool extracted = ctzDataManager.EstraiDati(receivedPacket, sr);
                if (!extracted)
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} Error in extracting clock");
                    phase = UDPStrategyPhase.DataRequest;
                    return ExecuteStep(null, sr);
                }

                //Verifico se è il caso di mandare il set del clock
                DateTime deviceNow = ctzDataManager.BaseTime.ConvertLocalToDeviceTime(DateTime.Now);
                bool isDeviceTimeDst = ctzDataManager.BaseTime.IsDeviceDst(deviceNow);
                TimeSpan tsDifference = sr.InternalInfo.clockValue.When.Subtract(deviceNow);

                sr.MeterInfo.ClockDisplacement = tsDifference.TotalSeconds;

                if (IsInRangeForSet(tsDifference))
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} Set clock");
                    //Preparo il pacchetto da inviare per l'aggiornamento clock
                    buffer = ((ContazNBIoTProtocol)baseProtocol).buildSetClockPacket(deviceNow, isDeviceTimeDst);
                }
                else if (IsOutOfRangeForSet(tsDifference))
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} Time difference is too high. Don't set clock");

                    //Se è un meter integrato salvo la diagnostica dell'hub in due posti.
                    //Se dal meter integrato non scarico nessun record allora la diagnostica nella internal info
                    //non servirà a niente. Ma se dal meter integrato scarico dei record userò la diagnostica della 
                    //internal info per fare il merge della diagnostica dei record con quella dell'hub 
                    sr.DiagnosticInformation.Add(MeterDiag.Disallineamento_clock);
                    if ((deviceType == CtzDeviceType.NbMeter) || (deviceType == CtzDeviceType.StaticMeter))
                        ((CtzExtraInfo)sr.InternalInfo).HubDiagInNBMeter.Add(MeterDiag.Disallineamento_clock);
                    //Eseguo lo step successivo
                    phase = UDPStrategyPhase.DataRequest;
                    return ExecuteStep(null, sr);
                }
                else
                {
                    LoggerManager.Debug($"ID {anagrafica.IDTLT} Time difference is low. Don't set clock");
                    //Eseguo lo step successivo
                    phase = UDPStrategyPhase.DataRequest;
                    return ExecuteStep(null, sr);
                }
            }
            else if (receivedPacketType == CtzPacketType.Write)
            {
                phase = UDPStrategyPhase.DataRequest;
                return ExecuteStep(null, sr);
            }
            return new PacketsContainer(buffer);
        }


        private PacketsContainer ExecuteDataRequest(CtzPacketType receivedPacketType, byte[] receivedPacket, IStrategyResult sr)
        {
            phase = UDPStrategyPhase.DataRequest;
            sr.Bookmark = BookMarks.Readings;
            byte[] buffer = new byte[0];
            if (receivedPacketType == CtzPacketType.Null)
            {
                buffer = ((ContazNBIoTProtocol)baseProtocol).buildReadingsRequestPacket();
            }
            else if (receivedPacketType == CtzPacketType.DataRecord)
            {
                if (ctzDataManager.EstraiDati(receivedPacket, sr))
                {
                    buffer = ((ContazNBIoTProtocol)baseProtocol).buildAckDataPacket();
                }
                else
                {
                    buffer = ((ContazNBIoTProtocol)baseProtocol).buildNackDataPacket();
                }
            }
            else if (receivedPacketType == CtzPacketType.DataEnd)
            {
                phase = UDPStrategyPhase.Commands;
                return ExecuteStep(null, sr);
            }
            return new PacketsContainer(buffer);
        }


        private PacketsContainer ExecuteCommand(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr)
        {
            sr.Bookmark = BookMarks.Commands;
            //Se non ci sono comandi (o li ho esauriti) esco.
            //Qui in realtà sarebbe comodo differenziare: se non ci sono comandi vado in 
            //EndSession, se invece i comandi c'erano ma li ho esauriti vado in CommandResults
            if (commandListManager.currentCommandList == CommandListsManager.ListType.None)
            {
                if (commandListManager.anyCommandPresent)
                {
                    //Non devo processare nessun comando, ma ce ne sono stati, quindi ho finito di processarli,
                    //Metto a null la currentCommandStateMachine e passo alla fase CommandResults per scrivere 
                    //il risultato dei comandi processati.
                    currentCommandStateMachine = null;
                    phase = UDPStrategyPhase.CommandResults;
                }
                else
                {
                    //Non devo processare nessun comando, e non ce ne sono mai stati,
                    //vado direttamente nella fase EndSession
                    phase = UDPStrategyPhase.EndSession;
                }
                return ExecuteStep(null, sr);
            }

            commandListManager.SetCurrentList();

            //Se non c'è nessuna state machine dei comandi significa che sto per processare il primo comando.
            //Se il ticket della state machine è diverso dal ticket del comando che devo processare significa 
            //che la state machine è relativa al comando precedente. La sostituisco con quella per il prossimo comando. 
            if ((currentCommandStateMachine == null) || (currentCommandStateMachine.ticket != commandListManager.currentCommand.Ticket))
            {
                LoggerManager.Info($"ID {anagrafica.IDTLT} Processing comand {commandListManager.currentCommand.Key}");
                currentCommandStateMachine = getCommandStateMachine(commandListManager.currentCommand);
                if (currentCommandStateMachine == null)
                {
                    //C'è stato un errore nella creazione della macchina a stati del comando.
                    //Questo significa che il comando è sbagliato. 
                    //Devo dichiarare il comando KO ed uscire.
                    MeterCommandResult mcr = new MeterCommandResult();
                    mcr.Ticket = commandListManager.currentCommand.Ticket;
                    sr.CommandResults.Add(mcr);
                    mcr.Esito = StatoComando.Ko;
                    mcr.DataExe = ctzDataManager.BaseTime.ConvertUTCToRemoteTime(DateTime.UtcNow);

                    phase = UDPStrategyPhase.CommandResults;
                    return ExecuteStep(null, sr);
                }
                allowedPackets[UDPStrategyPhase.Commands] = currentCommandStateMachine.allowedPackets;
            }

            if (receivedPacketType == CtzPacketType.Read)
            {
                //Qui controllo il risultato ma in caso di fallimento non faccio niente e continuo tentando di 
                //inviare i comandi
                //La lettura degli oggetti durante le procedure di invio comandi avviene tutte le volte che si 
                //deve leggere un oggetto dal device, modificarne una parte e poi riscriverlo sul device.
                //Questo avviene per quasi tutti i comandi (RIFTEL10, RIFTEL20, GPRSAPN, AUTOCONNECT) pertanto, 
                //diventa fondamentale per la corretta esecuzione del comando essere sicuri di aver scaricato 
                //ed estratto correttamente l'oggetto. Perciò in caso di fallimento della estrazione dichiaro
                //fallita anche l'esecuzione del comando.
                bool extracted = ctzDataManager.EstraiDati(packet, sr);
                if (!extracted)
                {
                    CtzObjects ctZobj = (CtzObjects)packet[3];
                    LoggerManager.Warn($"ID {anagrafica.IDTLT} Error in extracting object {ctZobj}");
                    currentCommandStateMachine.forceFail(sr);
                    if (currentCommandStateMachine.commandProcessed)
                    {
                        //Aggiorno l'indice del comando da processare spostandomi sul comando successivo.
                        commandListManager.updateCurrentCommandIndex();
                        return ExecuteStep(null, sr);
                    }
                }
            }

            PacketsContainer retVal = currentCommandStateMachine.ExecuteStep(receivedPacketType, packet, sr);
            //Se la execute della macchina a stati del comando restituisce null c'è stato un errore, ma la 
            //macchina a stati dei comandi deve provvedere ad aggiornare correttamente lo stato del comando. 
            if (currentCommandStateMachine.commandProcessed)
            {
                //Aggiorno l'indice del comando da processare spostandomi sul comando successivo.
                commandListManager.updateCurrentCommandIndex();
                return ExecuteStep(null, sr);
            }
            return retVal;
        }


        protected override PacketsContainer ExecuteCommandResults(IStrategyResult sr)
        {
            sr.CommunicationResult = executeResult;

            //Questo controllo è necessario nel caso in cui scada il timeout durante l'esecuzione di un comando
            if (currentCommandStateMachine != null)
            {
                if ((executeResult != MeterCommunicationResult.OK_OK) && (executeResult != MeterCommunicationResult.OK_WarningUserCode) && (executeResult != MeterCommunicationResult.NOK_HostNotResponding))
                {
                    currentCommandStateMachine.forceFail(sr);
                }
            }

            if (sr.CommandResults.Count > 0)
                availableCommands.SetResult(sr.CommandResults);

            phase = UDPStrategyPhase.EndSession;
            return ExecuteStep(null, sr);
        }


        public override void PostProcess(IStrategyResult sr)
        {
            ctzDataManager.RemainingBatteryCalculate(sr, deviceType, anagrafica.DTI);
        }


        #region inizializzazione


        //Devo lasciare la configurazione inalterata in due casi:
        //1) In configurazione non c'è nessuna lettura di tipo orario 0xN3
        //2) In configurazione c'è una sola lettura di tipo orario 0xNB, la lettura oraria è di tipo 0x1B, 
        //ed ha il seguente formato: { 0x1B, minutes, 0, 0, 7, 0 }
        private bool offlineConfigMustBeChanged(byte[][] rdmStructs)
        {
            List<byte[]> rdmStructsList = new List<byte[]>(rdmStructs);

            ////Se dovessi restituire true anche nel caso in cui le rdmstruct
            ////siano tutte vuote, dovrei fare qui il test, perchè se lo spostassi
            ////più in basso verrebbe sodisfatta prima la condizione che tutte le
            ////Rdmstruct sono diverse da 0xN3, e quindi restituirei false.
            ////Per adesso questo non è richiesto, e nel caso in cui la configurazione
            ////è vuota la si lascia vuota.
            //if (rdmStructsList.All(rdm => (rdm.All(b => b == 0x00))))
            //    return true;


            //La seguente parte commentata è stata sostituita con quella non commentata sottostante

            ////Se tutte letture configurate sono diverse dalla oraria (0xN3) non c'è bisogno
            ////di modificare la configurazione.
            //if (rdmStructsList.All(rdm => (rdm[0] & 0x0F) != 0x03))
            //    return false;

            ////Se c'è una sola lettura oraria (0xN3) e quell'unica lettura oraria
            ////ha il seguente formato: { 0x13, minutes, 0, 0, 7, 0 } allora non devo 
            ////modificare la configurazione. 
            //if (rdmStructsList.Count(rdm => (rdm[0] & 0x0F) == 0x03) == 1)
            //{
            //    byte[] rdmStruct = rdmStructsList.Find(rdm => (rdm[0] & 0x0F) == 0x03);
            //    if ((rdmStruct[0] == 0x13) &&
            //        ((rdmStruct[1] > 0) && (rdmStruct[1] < 60)) &&
            //        (rdmStruct[2] == 0x00) &&
            //        (rdmStruct[3] == 0x00) &&
            //        (rdmStruct[4] == 0x07) &&
            //        (rdmStruct[5] == 0x0))
            //        return false;
            //}

            //Modifico il criterio di decisione considerando quanto segue:
            //Nella email di Javier di giovedì 15/07/2021 13:12 (e seguenti) ci dice che per fare in modo che l'orologio
            //della parte di comunicazione aggiorni l'orologio della parte metrologica è necessario alzare i quarto bit 
            //del campo "modo di lettura" della struttura Rdm quando si configura il reading type Hourly.
            //Nelle email successive Javier dice che è sufficiente alzare i quarto bit quando si configura il reading
            //type hourly 0x13 e non serve quando si configuano gli altri tipi di lettura: 0x00, 0x01 e 0x02.
            //Pertanto ho commentato la precedente parte che andava bene finchè le letture orarie erano configurate solo con 0xN3
            //e la ho sostituita con questa nuova parte che va bene quando le letture orarie possono essere di tipo 0xN3 o 0xNB

            //Se tutte letture configurate sono diverse dalla oraria (0xN3 o 0xNB) non c'è bisogno
            //di modificare la configurazione.
            if (rdmStructsList.All(rdm => (rdm[0] & 0x07) != 0x03)) //Qui potrei mettere (rdm[0] & 0x03) != 0x03)
                return false;


            //Se c'è una sola lettura oraria (0xNB) e quell'unica lettura oraria
            //ha il seguente formato: { 0x1B, minutes, 0, 0, 7, 0 } allora non devo 
            //modificare la configurazione.
            //Se invece ci fosse una lettura oraria (0xN3) con formato { 0x13, minutes, 0, 0, 7, 0 }
            //allora devo cancellarla e sostituirla con una di tipo { 0x1B, minutes, 0, 0, 7, 0 }
            //pertanto anche in quel caso dovrei modificare la configurazione
            if (rdmStructsList.Count(rdm => (rdm[0] & 0x0F) == 0x0B) == 1)
            {
                byte[] rdmStruct = rdmStructsList.Find(rdm => (rdm[0] & 0x0F) == 0x0B);
                if ((rdmStruct[0] == 0x1B) &&
                    ((rdmStruct[1] > 0) && (rdmStruct[1] < 60)) &&
                    (rdmStruct[2] == 0x00) &&
                    (rdmStruct[3] == 0x00) &&
                    (rdmStruct[4] == 0x07) &&
                    (rdmStruct[5] == 0x0))
                    return false;
            }

            //In tutti gli altri casi devo modificare la configurazione.
            return true;
        }

        private byte[] OfflineObjectMeterInit(byte[][] rdmStructs)
        {
            if (rdmStructs == null)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} invalid rdm structs");
                return null;
            }

            //Se non riesco a modificare le rdm structs non le invio all'hub e quindi non
            //costruisco il pacchetto e restituisco null.
            if (!updateRdmStructs(ref rdmStructs))
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} can't update rdm structs");
                return null;
            }

            //Il flag active può assumere i tre seguenti valori:
            // 0x00 - Lettura disabilitata. L'hub non fa le letture dei record dei meter.
            // 0x01 - Lettura abilitata. L'hub fa le letture dei record dei meter.
            // 0x11 - Lettura abilitata e connessione al SAC. L'hub fa le letture dei record dei meter e subito dopo chiama il SAC.
            byte active = 0x01;
            return ((ContazNBIoTProtocol)baseProtocol).buildOfflineReadingProgPacket(active, rdmStructs);
        }

        private bool updateRdmStructs(ref byte[][] rdmStructs)
        {
            List<byte[]> rdmStructsList = new List<byte[]>(rdmStructs);

            //Rimuovo tutte le righe che hanno una configurazione con un record 0xN3
            rdmStructsList.RemoveAll(rdm => (rdm[0] & 0x0F) == 0x03);

            //Rimuovo tutte le righe vuote
            rdmStructsList.RemoveAll(rdm => (rdm.All(b => b == 0)));

            //Faccio in modo che il valore dei minuti assuma randomicamente uno dei seguenti valori:
            //10-15-20-25-30-35-40-45-50 
            //in modo da non essere troppo vicini al cambio di ora ed avere una configurazione "elegante"
            int num = RandomGenerator.Next(2, 10);
            byte minutes = (byte)(5 * num);

            //Se ho rimosso alcune righe e sono meno di 8 ne aggiungo una.
            //Altrimenti sovrascrivo la prima.
            //Nella email di Javier di giovedì 15/07/2021 13:12 (e seguenti) ci dice che per fare in modo che l'orologio
            //della parte di comunicazione aggiorni l'orologio della parte metrologica è necessario alzare i quarto bit 
            //del campo "modo di lettura" della struttura Rdm quando si configura il reading type Hourly.
            //Nelle email successive Javier dice che è sufficiente alzare i quarto bit quando si configura il reading
            //type hourly 0x13 e non serve quando si configuano gli altri tipi di lettura: 0x00, 0x01 e 0x02.
            //Pertanto, per programmare una lettura di tipi orario non uso più 0x13 ma 0x1B
            if (rdmStructsList.Count < 8)
            {
                rdmStructsList.Add(new byte[] { 0x1B, minutes, 0, 0, 7, 0 });
                while (rdmStructsList.Count < 8)
                {
                    rdmStructsList.Add(new byte[] { 0, 0, 0, 0, 0, 0 });
                }
            }
            else
            {
                rdmStructsList[0] = new byte[] { 0x1B, minutes, 0, 0, 7, 0 };
            }
            rdmStructs = rdmStructsList.ToArray();

            return true;
        }

        //private byte[][] createDefaultRdmStructs()
        //{
        //    byte[][] rdmStructs = new byte[ContazNBIoTProtocol.MAX_READ][];

        //    int num = RandomGenerator.Next(2, 10);
        //    byte minutes = (byte)(5 * num);

        //    //Come prima entry metto quella relativa all'istante di lettura dei record orari
        //    rdmStructs[0] = new byte[] { 0x1B, minutes, 0, 0, 7, 0 };

        //    //Compelto la con array che hanno tutti gli elementi pari a 0
        //    for (int i = 1; i < ContazNBIoTProtocol.MAX_READ; i++)
        //    {
        //        rdmStructs[i] = new byte[] { 0, 0, 0, 0, 0, 0 };
        //    }
        //    return rdmStructs;
        //}

        #endregion inizializzazione

        #region richieste periodiche parameters

        private ContazNBIoTProtocol.CtzConnectionParameters ratTimerUpdate(IStrategyResult sr)
        {
            //Aggiorno il rat timer nella struttura 8 appena letta
            byte encodedTime = PsmTimersEncoder.RATTimerEncode(new TimeSpan(0, 0, ratTimer.Value));
            string encodedString = Convert.ToString(encodedTime, 2).PadLeft(8, '0');
            byte[] bytes = Encoding.ASCII.GetBytes(encodedString);
            if (bytes.Length != 8)
                throw new FormatException("Error in encoding timer");
            ConnectionParametersManager connectionParametersManager = new ConnectionParametersManager();
            ContazNBIoTProtocol.CtzConnectionParameters connParams = connectionParametersManager.getConnectionParameters(sr);
            connParams.RATTimer = new byte[9];
            Array.Copy(bytes, connParams.RATTimer, bytes.Length);
            return connParams;
        }

        private byte[] BuildPacketForRatTimer(IStrategyResult sr)
        {
            ContazNBIoTProtocol.CtzConnectionParameters connParams;
            //Aggiorno il rat timer nella struttura 8 appena letta
            try
            {
                connParams = ratTimerUpdate(sr);
            }
            catch (Exception)
            {
                LoggerManager.Warn($"ID {anagrafica.IDTLT} Error in updating RAT timer");
                return null;
            }


            //Invio la struttura 8 con il nuovo valore del rat timer
            return ((ContazNBIoTProtocol)baseProtocol).buildConnectionParamsPacket(connParams);
        }

        #endregion richieste periodiche parameters

        #region comandi

        private CtzCommandStateMachine getCommandStateMachine(StrategyCommand stratComm)
        {
            MdmCommand commandCode;
            if (!Enum.TryParse(stratComm.Key, out commandCode))
            {
                LoggerManager.Warn($"Invalid command name {stratComm.Key}");
                return null;
            }
            try
            {
                switch (commandCode)
                {
                    case MdmCommand.RIFTEL10:
                    case MdmCommand.RIFTEL20:
                    case MdmCommand.GPRSAPN:
                        return new ConnectionParamsCommandStateMachine(stratComm, (ContazNBIoTProtocol)baseProtocol, ctzDataManager.BaseTime, anagrafica.IDTLT);

                    case MdmCommand.AUTOCONNECT:
                    case MdmCommand.SERVICECONNECT:
                        switch (deviceProtoType)
                        {
                            case CtzDeviceProtocol.Rev00:
                                return new AutoConnectAndServiceCommandStateMachine(stratComm, (ContazNBIoTProtocol)baseProtocol, ctzDataManager.BaseTime, anagrafica.IDTLT, anagrafica.Profile.PSW0);

                            case CtzDeviceProtocol.Rev01:
                                return new AutoConnectAndServiceCommandStateMachineRev01(stratComm, (ContazNBIoTProtocol)baseProtocol, ctzDataManager.BaseTime, anagrafica.IDTLT, anagrafica.Profile.PSW0);

                            case CtzDeviceProtocol.Rev02:
                            case CtzDeviceProtocol.Rev10:

                            //Attenzione!! L'oggetto 1 non è cambiato tra la Rev10 e la Rev20, ma è stato aggiunto un significato al bit 5 
                            //del byte Active. La novità del Rev20 è la seguente:
                            //Byte Active is set by value 1 of its LSb. However, setting bit 5 means that all connections will not be
                            //executed if there has been a successful one on the same natural day.
                            //Non gestiamo questa funzionalità, pertanto la macchina a stati Rev02 va ancora bene.
                            //Se dovessimo gestirla allora devo fare una macchia a stati dedicata alla Rev20 
                            case CtzDeviceProtocol.Rev20:
                                return new AutoConnectAndServiceCommandStateMachineRev02(stratComm, (ContazNBIoTProtocol)baseProtocol, ctzDataManager.BaseTime, anagrafica.IDTLT, anagrafica.Profile.PSW0);

                            default:
                                LoggerManager.Warn($"Command {stratComm.Key} can't be sent to devices that use {deviceProtoType} protocol");
                                return null;
                        }

                    case MdmCommand.READINGS_SETUP:
                        return new MixedReadingCommandStateMachine(stratComm, (ContazNBIoTProtocol)baseProtocol, ctzDataManager.BaseTime, anagrafica.IDTLT, deviceProtoType);

                    case MdmCommand.MODEMWINDOWWAKEUP:
                        switch (deviceProtoType)
                        {
                            case CtzDeviceProtocol.Rev02:
                            case CtzDeviceProtocol.Rev10:
                            case CtzDeviceProtocol.Rev20:
                                return new ModemSwapCommandStateMachine(stratComm, (ContazNBIoTProtocol)baseProtocol, ctzDataManager.BaseTime, anagrafica.IDTLT);

                            default:
                                LoggerManager.Warn($"Command {stratComm.Key} can't be sent to devices that use {deviceProtoType} protocol");
                                return null;
                        }

                    case MdmCommand.MAINTENANCEWAKEUP:
                        switch (deviceProtoType)
                        {
                            case CtzDeviceProtocol.Rev02:
                            case CtzDeviceProtocol.Rev10:
                            case CtzDeviceProtocol.Rev20:
                                return new ModemFotaWindowCommandStateMachine(stratComm, (ContazNBIoTProtocol)baseProtocol, ctzDataManager.BaseTime, anagrafica.IDTLT);

                            default:
                                LoggerManager.Warn($"Command {stratComm.Key} can't be sent to devices that use {deviceProtoType} protocol");
                                return null;
                        }

                    default:
                        LoggerManager.Warn($"Command {stratComm.Key} not available for Contazara devices");
                        return null;
                }
            }
            catch (Exception e)
            {
                LoggerManager.Warn($"Error in creating state machine for command {stratComm.Ticket} ({stratComm.Key}) Error: {e.Message}");
            }
            return null;
        }

        #endregion comandi
    }


    #region macchine a stati per i comandi

    public class ConnectionParametersManager
    {
        public ContazNBIoTProtocol.CtzConnectionParameters getConnectionParameters(IStrategyResult sr)
        {
            ContazNBIoTProtocol.CtzConnectionParameters connParams = new ContazNBIoTProtocol.CtzConnectionParameters();

            connParams.number = sr.CurrentDeviceConfiguration.SimData.TelephoneNumber;
            connParams.apn = sr.CurrentDeviceConfiguration.SimData.APN;
            connParams.userName = sr.CurrentDeviceConfiguration.SimData.Username;
            connParams.pwd = sr.CurrentDeviceConfiguration.SimData.Password;

            connParams.hostIp = sr.CurrentDeviceConfiguration.SacReferences.Entries[0].IP;
            ushort.TryParse(sr.CurrentDeviceConfiguration.SacReferences.Entries[0].Porta, out connParams.hostPort);

            connParams.serviceIp = sr.CurrentDeviceConfiguration.SacReferences.Entries[1].IP;
            ushort.TryParse(sr.CurrentDeviceConfiguration.SacReferences.Entries[1].Porta, out connParams.servicePort);

            connParams.localPort = ((CtzExtraInfo)sr.InternalInfo).localPort;
            connParams.scanPortOrTimeRetry = ((CtzExtraInfo)sr.InternalInfo).scanPortOrTimeRetry;
            connParams.tries = ((CtzExtraInfo)sr.InternalInfo).tries;

            //Questi sono presenti solo per i Rev01 e Rev02
            connParams.RAIMode = ((CtzExtraInfo)sr.InternalInfo).RAIMode;
            if (((CtzExtraInfo)sr.InternalInfo).RATTimer != null)
                Array.Copy(((CtzExtraInfo)sr.InternalInfo).RATTimer, connParams.RATTimer, connParams.RATTimer.Length);
            if (((CtzExtraInfo)sr.InternalInfo).TAUTimer != null)
                Array.Copy(((CtzExtraInfo)sr.InternalInfo).TAUTimer, connParams.TAUTimer, connParams.TAUTimer.Length);
            if (((CtzExtraInfo)sr.InternalInfo).eDRX != null)
                Array.Copy(((CtzExtraInfo)sr.InternalInfo).eDRX, connParams.eDRX, connParams.eDRX.Length);
            if (((CtzExtraInfo)sr.InternalInfo).bands != null)
                Array.Copy(((CtzExtraInfo)sr.InternalInfo).bands, connParams.bands, connParams.bands.Length);


            connParams.NetMode = ((CtzExtraInfo)sr.InternalInfo).NetMode;
            connParams.TimeRetry1 = ((CtzExtraInfo)sr.InternalInfo).TimeRetry1;
            connParams.TimeRetry2 = ((CtzExtraInfo)sr.InternalInfo).TimeRetry2;
            connParams.Tries1 = ((CtzExtraInfo)sr.InternalInfo).Tries1;
            connParams.Tries2 = ((CtzExtraInfo)sr.InternalInfo).Tries2;

            return connParams;
        }
    }

    public abstract class CtzCommandStateMachine : CommandStateMachine
    {
        protected ContazNBIoTProtocol protocol;

        protected CtzPacketType[] commandAllowedPackets = new CtzPacketType[] { CtzPacketType.Null, CtzPacketType.Read, CtzPacketType.Write };
        public CtzPacketType[] allowedPackets
        {
            get { return commandAllowedPackets; }
        }



        protected CtzCommandStateMachine(StrategyCommand stratComm, ContazNBIoTProtocol protocol, TimeZoneHelper timeZoneHelper, string idtlt) : base(stratComm, idtlt, timeZoneHelper)
        {
            this.protocol = protocol;
        }

        public abstract PacketsContainer ExecuteStep(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr);

        protected bool discardWrongPacket(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr, CtzPacketType expectedPacketType, CtzObjects expectedObj, byte commandStep, bool updateCommand = true)
        {
            return discardWrongPacket(receivedPacketType, packet, sr, expectedPacketType, new CtzObjects[] { expectedObj }, commandStep, updateCommand);
        }

        protected bool discardWrongPacket(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr, CtzPacketType expectedPacketType, CtzObjects[] expectedObjects, byte commandStep, bool updateCommand = true)
        {
            //Verifico che il pacchetto ricevuto sia del tipo atteso
            if (receivedPacketType != expectedPacketType)
            {
                LoggerManager.Warn($"ID {idtlt} Unwaited packet type for command {stratComm.Key} at step {commandStep}: received {receivedPacketType} expected {expectedPacketType}");
                LoggerManager.Warn($"ID {idtlt} Unwaited packet {StringByteHelper.ByteArrayToString(packet)}");
                if (updateCommand)
                    updateCommandResult(sr, StatoComando.Ko);
                else
                    commandFinished();
                return true;
            }

            //Verifico che oltre ad essere del tipo atteso si riferisca anche all'oggetto atteso
            CtzObjects ctZobj = (CtzObjects)packet[3];
            if (!expectedObjects.Contains(ctZobj))
            {
                string expectedObjString = string.Empty;
                if (expectedObjects.Length == 1)
                    expectedObjString = expectedObjects[0].ToString();
                else
                    for (int i = 0; i < expectedObjects.Length; i++)
                    {
                        expectedObjString = expectedObjString + expectedObjects[i].ToString();
                        if (i != expectedObjString.Length - 1)
                            expectedObjString = expectedObjString + " or ";
                    }

                LoggerManager.Warn($"ID {idtlt} Unwaited object for packet type {expectedPacketType} for command {stratComm.Key} at step {commandStep}: received {ctZobj} expected {expectedObjString}");
                LoggerManager.Warn($"ID {idtlt} Unwaited packet {StringByteHelper.ByteArrayToString(packet)}");
                if (updateCommand)
                    updateCommandResult(sr, StatoComando.Ko);
                else
                    commandFinished();
                return true;
            }

            return false;
        }
    }

    public class ConnectionParamsCommandStateMachine : CtzCommandStateMachine
    {
        private readonly ConnectionParametersManager connectionParametersManager;

        public ConnectionParamsCommandStateMachine(StrategyCommand stratComm, ContazNBIoTProtocol protocol, TimeZoneHelper timeZoneHelper, string idtlt) : base(stratComm, protocol, timeZoneHelper, idtlt)
        {
            connectionParametersManager = new ConnectionParametersManager();
        }

        public override PacketsContainer ExecuteStep(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr)
        {
            byte[] buffer = new byte[0];
            switch (commandStep)
            {
                case 0:
                    return executeStep0(receivedPacketType, packet, sr);

                case 1:
                    return executeStep1(receivedPacketType, packet, sr);

                case 2:
                    return executeStep2(receivedPacketType, packet, sr);
            }
            return new PacketsContainer(buffer);
        }

        protected PacketsContainer executeStep0(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr)
        {
            //Questo è lo stato iniziale: è lo stato di ingresso di tutti i comandi. Tutti i comandi vengono lanciati
            //dopo la risposta alla richiesta dati o la risposta al comando precedente. 
            //Il packet type deve essere sempre null.
            if (receivedPacketType != CtzPacketType.Null)
            {
                LoggerManager.Warn($"ID {idtlt} Error in executing command {stratComm.Ticket} ({stratComm.Key})");
                updateCommandResult(sr, StatoComando.Ko);
                return null;
            }

            byte[] buffer = new byte[0];
            buffer = protocol.buildRequestPacket(CtzObjects.ConnectionParams);
            if (buffer == null)
            {
                LoggerManager.Warn($"ID {idtlt} Error in prepearing packet for command {stratComm.Ticket} ({stratComm.Key})");
                updateCommandResult(sr, StatoComando.Ko);
                return null;
            }
            //updateCommandResult(sr, StatoComando.InProgress);
            commandStep = 1;
            return new PacketsContainer(buffer);
        }


        protected PacketsContainer executeStep1(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr)
        {
            //Nello step precedente ho inviato la richiesta dell'oggetto 8 contenente i parametri di connessione
            //In questo step devo accettare solo la risposta contenente l'oggetto 8

            //Se ho ricevuto un pacchetto da scartare restituisco null
            if (discardWrongPacket(receivedPacketType, packet, sr, CtzPacketType.Read, CtzObjects.ConnectionParams, commandStep))
                return null;

            byte[] buffer = new byte[0];
            ContazNBIoTProtocol.CtzConnectionParameters connParams = getUpdatedConnParams(commandCode, values, sr);
            buffer = protocol.buildConnectionParamsPacket(connParams);
            if (buffer == null)
            {
                LoggerManager.Warn($"ID {idtlt} Error in prepearing packet for command {stratComm.Ticket} ({stratComm.Key})");
                updateCommandResult(sr, StatoComando.Ko);
                return null;
            }
            commandStep = 2;
            return new PacketsContainer(buffer);
        }


        protected PacketsContainer executeStep2(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr)
        {
            //Nello step precedente ho inviato la richiesta di scrittura dell'oggetto 8
            //In questo step devo accettare solo la risposta alla richiesta di scrittura dell'oggetto 8

            //Se ho ricevuto un pacchetto da scartare restituisco null
            if (discardWrongPacket(receivedPacketType, packet, sr, CtzPacketType.Write, CtzObjects.ConnectionParams, commandStep))
                return null;

            byte[] buffer = new byte[0];
            updateCommandResult(sr, StatoComando.Ok);
            commandStep = 3;
            return new PacketsContainer(buffer);
        }

        protected virtual ContazNBIoTProtocol.CtzConnectionParameters getUpdatedConnParams(MdmCommand commandCode, string[] values, IStrategyResult sr)
        {
            ContazNBIoTProtocol.CtzConnectionParameters connParams = connectionParametersManager.getConnectionParameters(sr);

            switch (commandCode)
            {
                case MdmCommand.RIFTEL10:
                    ushort port1;
                    ushort.TryParse(values[2], out port1);
                    connParams.hostIp = values[1];
                    connParams.hostPort = port1;
                    break;

                case MdmCommand.RIFTEL20:
                    ushort port2;
                    ushort.TryParse(values[2], out port2);
                    connParams.serviceIp = values[1];
                    connParams.servicePort = port2;
                    break;

                case MdmCommand.GPRSAPN:
                    connParams.apn = values[0]; //Verificare la lunghezza massima. Non è necessario. Fatto prima.
                    connParams.userName = values[1]; //Verificare la lunghezza massima
                    connParams.pwd = values[2]; //Verificare la lunghezza massima
                    break;
            }

            return connParams;
        }

    }

    public class AutoConnectAndServiceCommandStateMachine : CtzCommandStateMachine
    {
        protected CallingWindow[] cwArray = null;
        protected byte[][] mStructs = null;
        protected string password;

        public AutoConnectAndServiceCommandStateMachine(StrategyCommand stratComm, ContazNBIoTProtocol protocol, TimeZoneHelper timeZoneHelper, string idtlt, string password) : base(stratComm, protocol, timeZoneHelper, idtlt)
        {
            this.password = password;
        }

        public override PacketsContainer ExecuteStep(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr)
        {
            byte[] buffer = new byte[0];
            switch (commandStep)
            {
                case 0:
                    return executeStep0(receivedPacketType, packet, sr);

                case 1:
                    return executeStep1(receivedPacketType, packet, sr);

                case 2:
                    return executeStep2(receivedPacketType, packet, sr);
            }
            return new PacketsContainer(buffer);
        }

        protected PacketsContainer executeStep0(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr)
        {
            //Questo è lo stato iniziale: è lo stato di ingresso di tutti i comandi. Tutti i comandi vengono lanciati
            //dopo la risposta alla richiesta dati o la risposta al comando precedente. 
            //Il packet type deve essere sempre null.
            if (receivedPacketType != CtzPacketType.Null)
            {
                LoggerManager.Warn($"ID {idtlt} Error in executing command {stratComm.Ticket} ({stratComm.Key})");
                updateCommandResult(sr, StatoComando.Ko);
                return null;
            }

            try
            {
                cwArray = extractCallingWindowArray(stratComm.Value);
            }
            catch (Exception)
            {
                //Ho un errore nella estrazione dell'array di calling window. 
                //Devo già dichiarare fallito il comando
                LoggerManager.Warn($"ID {idtlt} Error in prepearing calling windows list for command {stratComm.Ticket} ({stratComm.Key})");
                updateCommandResult(sr, StatoComando.Ko);
                return null;
            }

            //Per poter configurare gli istanti di chiamata delle chiamate dati senza cancellare l'istante di chiamata
            //della chiamata di servizio (e viceversa) devo prima leggere l'oggetto 1
            //Invio il comando per leggere l'oggetto 1
            byte[] buffer = protocol.buildRequestPacket(CtzObjects.Programmation);
            if (buffer == null)
            {
                LoggerManager.Warn($"ID {idtlt} Error in prepearing packet for command {stratComm.Ticket} ({stratComm.Key})");
                updateCommandResult(sr, StatoComando.Ko);
                return null;
            }
            //updateCommandResult(sr, StatoComando.InProgress);
            commandStep = 1;
            return new PacketsContainer(buffer);
        }

        private CallingWindow[] extractCallingWindowArray(string value)
        {
            if (commandCode == MdmCommand.AUTOCONNECT)
                return CommonCommandsDecoder.ExtractCallingWindowArray(value);

            return extractCallingWindowArrayForServiceCall(value);
        }

        private CallingWindow[] extractCallingWindowArrayForServiceCall(string value)
        {
            //Duplico alcuni controlli che sono nella extractCallingWindowArray originale
            if ((string.IsNullOrEmpty(value)) || (!value.Contains(';')))
                return new CallingWindow[0];

            string[] windowsArray = value.Split('-');

            //Verifico che ci sia una sola finestra
            if (windowsArray.Length > 1)
                LoggerManager.Warn("Too many connection windows for service connection. Considering only first");

            //Se la finestra è disabilitata restituisco una CallingWindow con type "X" e 
            if (windowsArray[0].StartsWith("x", true, System.Globalization.CultureInfo.InvariantCulture))
            {
                CallingWindow[] cwArray = new CallingWindow[1];
                cwArray[0] = new CallingWindow();
                cwArray[0].intervalInSeconds = 0;
                cwArray[0].type = 'X';
                return cwArray;
            }

            return CommonCommandsDecoder.ExtractCallingWindowArray(windowsArray[0]);
        }


        protected virtual PacketsContainer executeStep1(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr)
        {
            //Qui devo ricevere solo la risposta alla richiesta di lettura dell'oggetto 1 
            //Qualunque altro pacchetto non va bene, ma soprattutto, se non ricevo la risposta
            //alla richiesta di scrittura dell'oggetto 1 non posso dichiarare il comando eseguito

            //Se ho ricevuto un pacchetto da scartare restituisco null
            if (discardWrongPacket(receivedPacketType, packet, sr, CtzPacketType.Read, CtzObjects.Programmation, commandStep))
                return null;

            mStructs = createMStructForCommand(sr);
            if (mStructs == null)
            {
                //Ho un errore nella estrazione delle strutture M devo dichiarare fallito il comando
                LoggerManager.Warn($"ID {idtlt} Error in prepearing M structs list for command {stratComm.Ticket} ({stratComm.Key})");
                updateCommandResult(sr, StatoComando.Ko);
                return null;
            }

            byte[] buffer = protocol.buildCallingTimePacket(mStructs, StringByteHelper.StringToByteArray(password), ((CtzExtraInfo)sr.InternalInfo).maxManualConnections);
            if (buffer == null)
            {
                LoggerManager.Warn($"ID {idtlt} Error in prepearing packet for command {stratComm.Ticket} ({stratComm.Key})");
                updateCommandResult(sr, StatoComando.Ko);
                return null;
            }

            commandStep = 2;
            return new PacketsContainer(buffer);
        }

        protected byte[][] createMStructForCommand(IStrategyResult sr)
        {
            switch (commandCode)
            {
                case MdmCommand.AUTOCONNECT:
                    return createMStructForAutoConnect(sr);

                case MdmCommand.SERVICECONNECT:
                    return createMStructForServiceCommand(sr);
            }
            return null;
        }

        protected byte[][] createMStructForAutoConnect(IStrategyResult sr)
        {
            byte[][] mStructs = new byte[DataManagers.CtzInfo.MAX_READ + 1][];

            //Devo creare le 8 mstructs degli istanti di chiamata di connessione dati
            //sulla base di quanto arrivato nel comando
            byte[][] dataCallMStructs = protocol.createDataCallMstructsToSend(cwArray);
            for (int i = 0; i < dataCallMStructs.Length; i++)
            {
                mStructs[i] = new byte[dataCallMStructs[i].Length];
                Array.Copy(dataCallMStructs[i], mStructs[i], dataCallMStructs[i].Length);
            }

            //Devo aggiungere la connessione di servizio che era stata salvata nello step precedente
            //anche se potevo mettere il riferimento faccio la copia
            mStructs[8] = new byte[((CtzExtraInfo)sr.InternalInfo).serviceConnectionMStruct.Length];
            Array.Copy(((CtzExtraInfo)sr.InternalInfo).serviceConnectionMStruct, mStructs[8], ((CtzExtraInfo)sr.InternalInfo).serviceConnectionMStruct.Length);

            return mStructs;
        }

        protected byte[][] createMStructForServiceCommand(IStrategyResult sr)
        {
            byte[][] mStructs = new byte[DataManagers.CtzInfo.MAX_READ + 1][];

            //Devo aggiungere le 8 mstructs degli istanti di chiamata di connessione dati
            //che erano state salvate nello step precedente.
            for (int i = 0; i < ((CtzExtraInfo)sr.InternalInfo).dataConnectionMStructs.Length; i++)
            {
                mStructs[i] = new byte[((CtzExtraInfo)sr.InternalInfo).dataConnectionMStructs[i].Length];
                Array.Copy(((CtzExtraInfo)sr.InternalInfo).dataConnectionMStructs[i], mStructs[i], ((CtzExtraInfo)sr.InternalInfo).dataConnectionMStructs[i].Length);
            }

            //Devo aggiungere la connessione di servizio sulla base di quanto arrivato nel comando
            //anche se potevo mettere il riferimento faccio la copia
            //Per convenzione con l'MDM se l'intervallo è 0 disabilito la service call e metto un array di bytes tutti a zero.
            //No, per convenzione con l'MDM se il tipo è 'X' devo disabilitare la service call. Per farlo scrivo un array di 
            //bytes in cui il primo byte, quello relativo ai minuti, vale 61.
            //FIX_DISABLED_MSTRUCT modificato mettendo il valore 61 nel campo minuti
            if ((cwArray[0].type == 'X') /*|| (cwArray[0].intervalInSeconds == 0)*/)
            {
                mStructs[8] = new byte[] { 0x3d, 0x00, 0x00, 0x00, 0x00 };
            }
            else
            {
                byte[] serviceCallMStructs = protocol.callingWindowToMStruct(cwArray[0]);
                mStructs[8] = new byte[serviceCallMStructs.Length];
                Array.Copy(serviceCallMStructs, mStructs[8], serviceCallMStructs.Length);
            }

            return mStructs;
        }

        //protected short createDelayForCommand()
        //{
        //    //di tutte le callingWindow contenute in cwArray prendo quelle che hanno type R,
        //    //ne calcolo il timespan e prendo il più piccolo perchè il random più piccolo è
        //    //contenuto nel random più grande

        //    //Se nessuna delle callingWindow c
        //    if (!cwArray.Any(cw => (cw.type == 'R') || (cw.type == 'r')))
        //        return 0;
        //}

        protected virtual PacketsContainer executeStep2(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr)
        {
            //Qui devo ricevere solo la risposta alla richiesta di scrittura dell'oggetto 1 
            //Qualunque altro pacchetto non va bene, ma soprattutto, se non ricevo la risposta
            //alla richiesta di scrittura dell'oggetto 1 non posso dichiarare il comando eseguito

            //Se ho ricevuto un pacchetto da scartare restituisco null
            if (discardWrongPacket(receivedPacketType, packet, sr, CtzPacketType.Write, CtzObjects.Programmation, commandStep))
                return null;

            updateCommandResult(sr, StatoComando.Ok);
            commandStep = 3;
            return new PacketsContainer(new byte[0]);
        }
    }

    public class AutoConnectAndServiceCommandStateMachineRev01 : AutoConnectAndServiceCommandStateMachine
    {
        private readonly ConnectionParametersManager connectionParametersManager;

        public AutoConnectAndServiceCommandStateMachineRev01(StrategyCommand stratComm, ContazNBIoTProtocol protocol, TimeZoneHelper timeZoneHelper, string idtlt, string password) : base(stratComm, protocol, timeZoneHelper, idtlt, password)
        {
            connectionParametersManager = new ConnectionParametersManager();
        }

        public override PacketsContainer ExecuteStep(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr)
        {
            byte[] buffer = new byte[0];
            switch (commandStep)
            {
                case 0:
                    return executeStep0(receivedPacketType, packet, sr);

                case 1:
                    return executeStep1(receivedPacketType, packet, sr);

                case 2:
                    return executeStep2(receivedPacketType, packet, sr);

                case 3:
                    return executeStep3(receivedPacketType, packet, sr);

                case 4:
                    return executeStep4(receivedPacketType, packet, sr);
            }
            return new PacketsContainer(buffer);
        }


        protected override PacketsContainer executeStep2(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr)
        {
            //Qui devo ricevere solo la risposta alla richiesta di scrittura dell'oggetto 1 
            //Qualunque altro pacchetto non va bene, ma soprattutto, se non ricevo la risposta
            //alla richiesta di scrittura dell'oggetto 1 non posso dichiarare il comando eseguito

            //Se ho ricevuto un pacchetto da scartare restituisco null
            if (discardWrongPacket(receivedPacketType, packet, sr, CtzPacketType.Write, CtzObjects.Programmation, commandStep))
                return null;

            updateCommandResult(sr, StatoComando.Ok, false);

            //Fino qui ho eseguito le azioni del comando di autoconnect o di ServiceConnect. 
            //Nello step 0 ho inviato il comando per leggere l'oggetto 1, 
            //Nello step 1 ho ricevuto la risposta che conteneva l'oggetto 1, ho modificato la parte 
            //  di configurazione che dovevo modificare secondo le indicazioni del comando ed ho 
            //  inviato il comando di scrittura
            //Qui siamo nello step 2 ed ho appena ricevuto la risposta alla scrittura dell'oggetto 1.
            //Da adesso in poi eseguo le azioni accessorie ai comandi di autoConnect o ServiceConnect,
            //ossia scrivo il tau timer. 
            //Qualunque cosa vada storto da questo punto in poi non devo più mettere il comando in KO.

            //Devo inviare la richiesta dell'oggetto 8
            byte[] buffer = protocol.buildRequestPacket(CtzObjects.ConnectionParams);
            if (buffer == null)
            {
                LoggerManager.Warn($"ID {idtlt} Error in prepearing packet to read current TAU Timer)");
                //Anche se è in errore esco con OK perchè ho già scritto gli istanti di chiamata.
                //Il comando è già in ok. Non serve ribadire lo stato
                //updateCommandResult(sr, StatoComando.Ok);
                //Ma in ogni caso devo dichiarare che il comando è terminato
                commandFinished();
                return null;
            }
            //Il comando è già in ok. non serve ribadire lo stato
            //updateCommandResult(sr, StatoComando.Ok, false);
            commandStep = 3;
            return new PacketsContainer(buffer);
        }

        protected PacketsContainer executeStep3(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr)
        {
            //Nello step precedente ho inviato la richiesta dell'oggetto 8 contenente i parametri di connessione
            //In questo step devo accettare solo la risposta contenente l'oggetto 8

            //Se ho ricevuto un pacchetto da scartare restituisco null,
            //Ma non metto il comando in KO!! Il Comando è stato eseguito correttamente, qui siamo nella parte accessoria, 
            //Quindi chiamo il metodo discardWrongPacket passando l'ultimo parametro a false.
            if (discardWrongPacket(receivedPacketType, packet, sr, CtzPacketType.Read, CtzObjects.ConnectionParams, commandStep, false))
                return null;

            //Aggiorno il valore del TAU timer e scrivo nuovamente l'oggetto 8
            int days = protocol.getMaxInterval(mStructs);

            ContazNBIoTProtocol.CtzConnectionParameters connParams;
            try
            {
                connParams = getUpdatedConnParams(days, sr);
            }
            catch (Exception)
            {
                //I metodi di conversione del timer generano eccezioni in caso di valori non previsti
                //In tal caso non aggiorno il valore del timer
                LoggerManager.Warn($"ID {idtlt} Error in encoding TAU timer)");
                //Anche se è in errore esco con OK perchè ho già scritto gli istanti di chiamata.
                //Il comando è già in ok. Non serve ribadire lo stato
                //updateCommandResult(sr, StatoComando.Ok);
                //Ma in ogni caso devo dichiarare che il comando è terminato
                commandFinished();
                return null;
            }
            byte[] buffer = protocol.buildConnectionParamsPacket(connParams);
            if (buffer == null)
            {
                LoggerManager.Warn($"ID {idtlt} Error in prepearing packet to write TAU timer)");
                //Anche se è in errore esco con OK perchè ho già scritto gli istanti di chiamata.
                //Il comando è già in ok. Non serve ribadire lo stato
                //updateCommandResult(sr, StatoComando.Ok);
                //Ma in ogni caso devo dichiarare che il comando è terminato
                commandFinished();
                return null;
            }
            commandStep = 4;

            return new PacketsContainer(buffer);
        }

        protected PacketsContainer executeStep4(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr)
        {
            //Nello step precedente ho inviato la richiesta di scrittura dell'oggetto 8
            //In questo step devo accettare solo la risposta alla richiesta di scrittura dell'oggetto 8

            //Se ho ricevuto un pacchetto da scartare restituisco null,
            //Ma non metto il comando in KO!! Il Comando è stato eseguito correttamente, qui siamo nella parte accessoria, 
            //Quindi chiamo il metodo discardWrongPacket passando l'ultimo parametro a false.
            if (discardWrongPacket(receivedPacketType, packet, sr, CtzPacketType.Write, CtzObjects.ConnectionParams, commandStep, false))
                return null;

            //Ho ricevuto la risposta all'oggetto Write. Non devo fare piu niente.
            //Il comando è già in ok. Non serve ribadire lo stato
            //updateCommandResult(sr, StatoComando.Ok);
            commandFinished();
            commandStep = 5;
            return new PacketsContainer(new byte[0]);
        }

        private ContazNBIoTProtocol.CtzConnectionParameters getUpdatedConnParams(int days, IStrategyResult sr)
        {
            ushort hours = (ushort)(days * 24 + 2); //Aggiungo 2 ore all'intervallo massimo.
            byte encodedTime = PsmTimersEncoder.TAUTimerEncode(new TimeSpan(hours, 0, 0));
            string encodedString = Convert.ToString(encodedTime, 2).PadLeft(8, '0');
            byte[] bytes = Encoding.ASCII.GetBytes(encodedString);
            if (bytes.Length != 8)
                throw new FormatException("Error in encoding timer");
            ContazNBIoTProtocol.CtzConnectionParameters connParams = connectionParametersManager.getConnectionParameters(sr);
            connParams.TAUTimer = new byte[9];
            Array.Copy(bytes, connParams.TAUTimer, bytes.Length);
            return connParams;
        }
    }

    public class AutoConnectAndServiceCommandStateMachineRev02 : AutoConnectAndServiceCommandStateMachineRev01
    {
        protected byte[] connectionDelaies = null;

        public AutoConnectAndServiceCommandStateMachineRev02(StrategyCommand stratComm, ContazNBIoTProtocol protocol, TimeZoneHelper timeZoneHelper, string idtlt, string password) : base(stratComm, protocol, timeZoneHelper, idtlt, password)
        {
        }

        protected override PacketsContainer executeStep1(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr)
        {
            //Qui devo ricevere solo la risposta alla richiesta di lettura dell'oggetto 1 
            //Qualunque altro pacchetto non va bene, ma soprattutto, se non ricevo la risposta
            //alla richiesta di scrittura dell'oggetto 1 non posso dichiarare il comando eseguito

            //Se ho ricevuto un pacchetto da scartare restituisco null
            if (discardWrongPacket(receivedPacketType, packet, sr, CtzPacketType.Read, CtzObjects.Programmation, commandStep))
                return null;

            mStructs = createMStructForCommand(sr);
            if (mStructs == null)
            {
                //Ho un errore nella estrazione delle strutture M devo dichiarare fallito il comando
                LoggerManager.Warn($"ID {idtlt} Error in prepearing M structs list for command {stratComm.Ticket} ({stratComm.Key})");
                updateCommandResult(sr, StatoComando.Ko);
                return null;
            }

            //Fino a qui è uguale al metodo da cui deriva
            connectionDelaies = createConnDelaiesFromCommand(sr);
            if (connectionDelaies == null)
            {
                LoggerManager.Warn($"ID {idtlt} Error in calculating delaies for command {stratComm.Ticket} ({stratComm.Key})");
                updateCommandResult(sr, StatoComando.Ko);
                return null;
            }


            byte[] buffer = ((ContazNBIoTRev02Protocol)protocol).buildCallingTimePacket(mStructs, StringByteHelper.StringToByteArray(password), ((CtzExtraInfo)sr.InternalInfo).maxManualConnections, connectionDelaies);
            if (buffer == null)
            {
                LoggerManager.Warn($"ID {idtlt} Error in prepearing packet for command {stratComm.Ticket} ({stratComm.Key})");
                updateCommandResult(sr, StatoComando.Ko);
                return null;
            }

            commandStep = 2;
            return new PacketsContainer(buffer);
        }

        private byte[] createConnDelaiesFromCommand(IStrategyResult sr)
        {
            switch (commandCode)
            {
                case MdmCommand.AUTOCONNECT:
                    return createConnDelaiesForAutoConnect(sr);

                case MdmCommand.SERVICECONNECT:
                    return createConnDelaiesForServiceCommand(sr);
            }
            return null;
        }



        private byte[] createConnDelaiesForAutoConnect(IStrategyResult sr)
        {
            //Devo modificare l'array dei ritardi ricevuto dall'apparato con i ritardi impostati nel comando.
            //Solo l'ultimo ritardo, relativo alla chiamata di servizio deve rimanere lo stesso.
            connectionDelaies = new byte[((CtzExtraInfo)sr.InternalInfo).connectionDelaies.Length];

            short[] delaies = new short[cwArray.Length];
            byte[] baDelay = new byte[2];

            //modifico l'array con i ritardi ricevuti bel comando 
            for (int i = 0; i < cwArray.Length; i++)
            {
                try
                {
                    delaies[i] = calculateDelay(cwArray[i]);
                }
                catch (Exception)
                {
                    LoggerManager.Warn($"ID {idtlt} Wrong value {cwArray[i].type} for calling window in command {stratComm.Ticket} ({stratComm.Key})");
                    return null;
                }
            }

            for (int i = 0; i < delaies.Length; i++)
            {
                //Qui verificare l'endianess con gli apparati veri
                baDelay = BitConverter.GetBytes(delaies[i]);
                Array.Copy(baDelay, 0, connectionDelaies, i * 2, baDelay.Length);
            }

            //Ricopio il ritardo relativo alla chiamata di servizio.
            //Il comando non lo deve modificare perciò prendo quello che è arrivato nel pacchetto appena ricevuto.
            Array.Copy(((CtzExtraInfo)sr.InternalInfo).connectionDelaies, 16, connectionDelaies, 16, 2);

            return connectionDelaies;
        }

        private byte[] createConnDelaiesForServiceCommand(IStrategyResult sr)
        {
            //Devo modificare l'array dei ritardi ricevuto dall'apparato con i ritardi impostati nel comando.
            //Tutti i ritardi relativi alle chiamate dati devono restare immutati. Solo il ritardo relativo
            //alla chiamata di servizio deve essere modificato con i valori che vengono dal comando.
            connectionDelaies = new byte[((CtzExtraInfo)sr.InternalInfo).connectionDelaies.Length];
            Array.Copy(((CtzExtraInfo)sr.InternalInfo).connectionDelaies, connectionDelaies, ((CtzExtraInfo)sr.InternalInfo).connectionDelaies.Length);

            short delay = 0;
            byte[] baDelay = new byte[2];

            try
            {
                delay = calculateDelay(cwArray[0]);
            }
            catch (Exception)
            {
                LoggerManager.Warn($"ID {idtlt} Wrong value {cwArray[0].type} for calling window in command {stratComm.Ticket} ({stratComm.Key})");
                return null;
            }

            baDelay = BitConverter.GetBytes(delay);
            Array.Copy(baDelay, 0, connectionDelaies, 16, baDelay.Length);

            return connectionDelaies;
        }

        private short calculateDelay(CallingWindow cw)
        {
            if (cw.type.ToString().ToUpper() == "F")
                return 0;

            if (cw.type.ToString().ToUpper() == "R")
            {
                TimeSpan windowStart = new TimeSpan(cw.start_hour, cw.start_minute, cw.start_second);
                TimeSpan windowEndStart = new TimeSpan(cw.end_hour, cw.end_minute, cw.end_second);

                if (windowEndStart < windowStart)          //se l'ora di fine è inferiore all'ora di inizio vuol  dire che è il giorno dopo
                    windowEndStart += TimeSpan.FromDays(1);

                double seconds = (windowEndStart - windowStart).TotalSeconds;
                if (seconds > short.MaxValue)
                {
                    LoggerManager.Warn($"ID {idtlt} Interval of {seconds} is too long");
                    throw new FormatException($"ID {idtlt} Interval of {seconds} is too long");
                }

                return (short)seconds;
            }

            LoggerManager.Warn($"ID {idtlt} Wrong value {cw.type} for calling window");
            throw new FormatException($"ID {idtlt} Wrong value {cw.type} for calling window");
        }
    }

    public class OfflineReadingCommandStateMachine : CtzCommandStateMachine
    {
        protected readonly CtzDeviceProtocol deviceProtoType;

        public OfflineReadingCommandStateMachine(StrategyCommand stratComm, ContazNBIoTProtocol protocol, TimeZoneHelper timeZoneHelper, string idtlt, CtzDeviceProtocol deviceProtoType) : base(stratComm, protocol, timeZoneHelper, idtlt)
        {
            this.deviceProtoType = deviceProtoType;
        }

        public override PacketsContainer ExecuteStep(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr)
        {
            byte[] buffer = new byte[0];
            switch (commandStep)
            {
                case 0:
                    return executeStep0(receivedPacketType, packet, sr);

                case 1:
                    return executeStep1(receivedPacketType, packet, sr);
            }
            return new PacketsContainer(buffer);
        }

        protected virtual PacketsContainer executeStep0(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr)
        {
            //Questo è lo stato iniziale: è lo stato di ingresso di tutti i comandi. Tutti i comandi vengono lanciati
            //dopo la risposta alla richiesta dati o la risposta al comando precedente. 
            //Il packet type deve essere sempre null.
            if (receivedPacketType != CtzPacketType.Null)
            {
                LoggerManager.Warn($"ID {idtlt} Error in executing command {stratComm.Ticket} ({stratComm.Key})");
                updateCommandResult(sr, StatoComando.Ko);
                return null;
            }

            if ((stratComm.Value == "Hourly") && (deviceProtoType == CtzDeviceProtocol.Rev00))
            {
                LoggerManager.Warn($"ID {idtlt} Error in executing command {stratComm.Ticket} ({stratComm.Key}). Can't set hourly readings on devices that implements {deviceProtoType} protocol revision.");
                updateCommandResult(sr, StatoComando.Ko);
                return null;
            }

            ContazNBIoTProtocol.OfflineReadingData offlineReadingData = null;

            try
            {
                offlineReadingData = createOfflineReadingDataForCommand(stratComm.Value);
            }
            catch (Exception)
            {
                offlineReadingData = null;
            }

            if (offlineReadingData == null)
            {
                //Ho un errore nella creazione della lista di strutture rdm. 
                //Devo già dichiarare fallito il comando
                LoggerManager.Warn($"ID {idtlt} Error in prepearing reading time list for command {stratComm.Ticket} ({stratComm.Key})");
                updateCommandResult(sr, StatoComando.Ko);
                return null;
            }

            IEnumerable<byte[]> rdmStructs = offlineReadingData.getRdmStructs();
            if (rdmStructs == null)
            {
                //Ho un errore nella estrazione delle strutture M devo dichiarare fallito il comando
                LoggerManager.Warn($"ID {idtlt} Error in prepearing Rdm structs list for command {stratComm.Ticket} ({stratComm.Key})");
                updateCommandResult(sr, StatoComando.Ko);
                return null;
            }

            byte[] buffer = new byte[0];
            buffer = protocol.buildOfflineReadingProgPacket(offlineReadingData.Active, rdmStructs);
            if (buffer == null)
            {
                LoggerManager.Warn($"ID {idtlt} Error in prepearing packet for command {stratComm.Ticket} ({stratComm.Key})");
                updateCommandResult(sr, StatoComando.Ko);
                return null;
            }
            commandStep = 1;
            return new PacketsContainer(buffer);
        }

        protected virtual PacketsContainer executeStep1(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr)
        {
            //Qui devo ricevere solo la risposta alla richiesta di scrittura dell'oggetto 6 
            //Qualunque altro pacchetto non va bene, ma soprattutto, se non ricevo la risposta
            //alla richiesta di scrittura dell'oggetto 6 non posso dichiarare il comando eseguito

            //Se ho ricevuto un pacchetto da scartare restituisco null
            if (discardWrongPacket(receivedPacketType, packet, sr, CtzPacketType.Write, CtzObjects.OfflineProgram, commandStep))
                return null;

            updateCommandResult(sr, StatoComando.Ok);
            commandStep = 2;
            return new PacketsContainer(new byte[0]);
        }

        protected ContazNBIoTProtocol.OfflineReadingData createOfflineReadingDataForCommand(string cmdString)
        {
            //I possibili valori della stringa di comand sono i seguenti: Hourly, Basic, Extended, Complete
            //E queste sono le quattro configurazioni richieste:
            //Hourly Reading with 24 readings per day(data & alarms)
            //Basic Reading with 8 readings per day(data & alarms): 00:00h, 03:00h, 07:00h, 10:00h, 13:00h, 16:00h, 19:00h, 22:00h
            //Extended Reading with 8 readings per day(data & alarms): 00:00h, 03:00h, 07:00h, 10:00h, 13:00h, 16:00h, 19:00h, 22:00h
            //Complete Reading with 8 readings per day(data & alarms): 00:00h, 03:00h, 07:00h, 10:00h, 13:00h, 16:00h, 19:00h, 22:00h
            if (string.IsNullOrEmpty(cmdString))
            {
                LoggerManager.Warn($"ID {idtlt} Value not received for command {stratComm.Ticket} ({stratComm.Key})");
                return null;
            }

            switch (cmdString)
            {
                case "Hourly":
                    return setupForHourlyOfflineReadings();

                case "Basic":
                    return setupOfflineReadingsFixedHours(0x00);

                case "Extended":
                    return setupOfflineReadingsFixedHours(0x01);

                case "Complete":
                    return setupOfflineReadingsFixedHours(0x02);
            }

            LoggerManager.Warn($"ID {idtlt} Invalid value {cmdString} for command {stratComm.Ticket} ({stratComm.Key})");
            return null;
        }

        private ContazNBIoTProtocol.OfflineReadingData setupForHourlyOfflineReadings()
        {
            //Hourly Reading with 24 readings per day (data & alarms)

            //Modo di lettura: record orario con 24 campioni.
            //Istante di lettura ad un'ora random tra mezzanotte e l'una in modo che l'ultimo campione sia quello di mezzanotte
            //Come facevo nel comando di inizializzazione...
            //Faccio in modo che il valore dei minuti assuma randomicamente uno dei seguenti valori:
            //10-15-20-25-30-35-40-45-50 
            //in modo da non essere troppo vicini al cambio di ora ed avere una configurazione "elegante"
            int num = RandomGenerator.Next(2, 10);
            byte minutes = (byte)(5 * num);

            ContazNBIoTProtocol.OfflineReadingData retVal = new ContazNBIoTProtocol.OfflineReadingData();
            //Il flag active può assumere i tre seguenti valori:
            // 0x00 - Lettura disabilitata. L'hub non fa le letture dei record dei meter.
            // 0x01 - Lettura abilitata. L'hub fa le letture dei record dei meter.
            // 0x11 - Lettura abilitata e connessione al SAC. L'hub fa le letture dei record dei meter e subito dopo chiama il SAC.
            retVal.Active = 0x01;

            ContazNBIoTProtocol.Rdm rdm = new ContazNBIoTProtocol.Rdm();
            //Nella email di Javier di giovedì 15/07/2021 13:12 (e seguenti) ci dice che per fare in modo che l'orologio
            //della parte di comunicazione aggiorni l'orologio della parte metrologica è necessario alzare i quarto bit 
            //del campo "modo di lettura" della struttura Rdm quando si configura il reading type Hourly.
            //Nelle email successive Javier dice che è sufficiente alzare i quarto bit quando si configura il reading
            //type hourly 0x13 e non serve quando si configuano gli altri tipi di lettura: 0x00, 0x01 e 0x02.
            //rdm.mode = 0x13;
            rdm.SetMode(0x1B);
            rdm.SetMstruct(new byte[] { minutes, 0, 0, 7, 0 });
            retVal.SetRdmStruct(0, rdm);

            return retVal;
        }


        private ContazNBIoTProtocol.OfflineReadingData setupOfflineReadingsFixedHours(byte readingType)
        {
            //Qui posso gestire solo letture basiche estese o complete.
            if ((readingType < 0x00) || (readingType > 0x02))
            {
                LoggerManager.Warn($"ID {idtlt} Unaccepted reading type: {readingType}");
                return null;
            }

            //Offline reading with 8 readings per day (data & alarms): 00:00h, 03:00h, 07:00h, 10:00h, 13:00h, 16:00h, 19:00h, 22:00h
            ContazNBIoTProtocol.OfflineReadingData retVal = new ContazNBIoTProtocol.OfflineReadingData();
            //Il flag active può assumere i tre seguenti valori:
            // 0x00 - Lettura disabilitata. L'hub non fa le letture dei record dei meter.
            // 0x01 - Lettura abilitata. L'hub fa le letture dei record dei meter.
            // 0x11 - Lettura abilitata e connessione al SAC. L'hub fa le letture dei record dei meter e subito dopo chiama il SAC.
            retVal.Active = 0x01;

            //0x00 Basica, 0x01 Estesa, 0x02 Completa, 0xN3 giornaliera di N giorni 
            //minuti, ora, giorno, giorno della settimana, mese 

            ContazNBIoTProtocol.Rdm rdm;

            rdm = new ContazNBIoTProtocol.Rdm();
            rdm.SetMode(readingType);
            rdm.SetMstruct(new byte[] { 0, 0, 0, 7, 0 }); //tutti i giorni alle 00:00
            retVal.SetRdmStruct(0, rdm);

            rdm = new ContazNBIoTProtocol.Rdm();
            rdm.SetMode(readingType);
            rdm.SetMstruct(new byte[] { 0, 3, 0, 7, 0 }); //tutti i giorni alle 03:00
            retVal.SetRdmStruct(1, rdm);

            rdm = new ContazNBIoTProtocol.Rdm();
            rdm.SetMode(readingType);
            rdm.SetMstruct(new byte[] { 0, 7, 0, 7, 0 }); //tutti i giorni alle 07:00
            retVal.SetRdmStruct(2, rdm);

            rdm = new ContazNBIoTProtocol.Rdm();
            rdm.SetMode(readingType);
            rdm.SetMstruct(new byte[] { 0, 10, 0, 7, 0 }); //tutti i giorni alle 10:00
            retVal.SetRdmStruct(3, rdm);

            rdm = new ContazNBIoTProtocol.Rdm();
            rdm.SetMode(readingType);
            rdm.SetMstruct(new byte[] { 0, 13, 0, 7, 0 }); //tutti i giorni alle 13:00
            retVal.SetRdmStruct(4, rdm);

            rdm = new ContazNBIoTProtocol.Rdm();
            rdm.SetMode(readingType);
            rdm.SetMstruct(new byte[] { 0, 16, 0, 7, 0 }); //tutti i giorni alle 16:00
            retVal.SetRdmStruct(5, rdm);

            rdm = new ContazNBIoTProtocol.Rdm();
            rdm.SetMode(readingType);
            rdm.SetMstruct(new byte[] { 0, 19, 0, 7, 0 }); //tutti i giorni alle 19:00
            retVal.SetRdmStruct(6, rdm);

            rdm = new ContazNBIoTProtocol.Rdm();
            rdm.SetMode(readingType);
            rdm.SetMstruct(new byte[] { 0, 22, 0, 7, 0 }); //tutti i giorni alle 22:00
            retVal.SetRdmStruct(7, rdm);

            return retVal;
        }
    }

    public class MixedReadingCommandStateMachine : OfflineReadingCommandStateMachine
    {
        public MixedReadingCommandStateMachine(StrategyCommand stratComm, ContazNBIoTProtocol protocol, TimeZoneHelper timeZoneHelper, string idtlt, CtzDeviceProtocol deviceProtoType) : base(stratComm, protocol, timeZoneHelper, idtlt, deviceProtoType)
        {
        }

        public override PacketsContainer ExecuteStep(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr)
        {
            byte[] buffer = new byte[0];
            switch (commandStep)
            {
                case 0:
                    return executeStep0(receivedPacketType, packet, sr);

                case 1:
                    return executeStep1(receivedPacketType, packet, sr);

                case 2:
                    return executeStep2(receivedPacketType, packet, sr);
            }
            return new PacketsContainer(buffer);
        }

        protected override PacketsContainer executeStep0(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr)
        {
            //Questo è lo stato iniziale: è lo stato di ingresso di tutti i comandi. Tutti i comandi vengono lanciati
            //dopo la risposta alla richiesta dati o la risposta al comando precedente. 
            //Il packet type deve essere sempre null.
            if (receivedPacketType != CtzPacketType.Null)
            {
                LoggerManager.Warn($"ID {idtlt} Error in executing command {stratComm.Ticket} ({stratComm.Key})");
                updateCommandResult(sr, StatoComando.Ko);
                return null;
            }

            if ((stratComm.Value == "Hourly") && (deviceProtoType == CtzDeviceProtocol.Rev00))
            {
                LoggerManager.Warn($"ID {idtlt} Error in executing command {stratComm.Ticket} ({stratComm.Key}). Can't set hourly readings on devices that implements {deviceProtoType} protocol revision.");
                updateCommandResult(sr, StatoComando.Ko);
                return null;
            }

            MixedReadingData mixedReadingData = null;
            try
            {
                mixedReadingData = createMixedReadingDataForCommand(stratComm.Value);
            }
            catch (Exception)
            {
                mixedReadingData = null;
            }

            MixedReadingData.ConfType? confType = mixedReadingData?.getActiveConfiguration();
            if ((!confType.HasValue) || (confType == MixedReadingData.ConfType.None))
            {
                //Ho un errore nella creazione delle strutture dati
                //Devo già dichiarare fallito il comando
                LoggerManager.Warn($"ID {idtlt} Error in prepearing data for command {stratComm.Ticket} ({stratComm.Key})");
                updateCommandResult(sr, StatoComando.Ko);
                return null;
            }

            byte[] buffer = new byte[0];
            switch (confType)
            {
                case MixedReadingData.ConfType.Offline:
                    buffer = protocol.buildOfflineReadingProgPacket(mixedReadingData.offlineReadingData);
                    break;

                case MixedReadingData.ConfType.DataLogger:
                    buffer = protocol.buildDataLoggerReadingProgPacket(mixedReadingData.dataLoggerReadingData);
                    break;
            }



            if (buffer == null)
            {
                LoggerManager.Warn($"ID {idtlt} Error in prepearing packet for command {stratComm.Ticket} ({stratComm.Key})");
                updateCommandResult(sr, StatoComando.Ko);
                return null;
            }
            commandStep = 1;
            return new PacketsContainer(buffer);
        }

        protected override PacketsContainer executeStep1(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr)
        {
            //Qui devo ricevere solo la risposta alla richiesta di scrittura dell'oggetto 6 o dell'oggetto 7
            //Qualunque altro pacchetto non va bene, ma soprattutto, se non ricevo la risposta
            //alla richiesta di scrittura dell'oggetto 6 o 7 non posso andare avanti con l'esecuzione del comando

            //Se ho ricevuto un pacchetto da scartare restituisco null
            if (discardWrongPacket(receivedPacketType, packet, sr, CtzPacketType.Write, new CtzObjects[] { CtzObjects.OfflineProgram, CtzObjects.DataloggerProgram }, commandStep))
                return null;

            //Se il pacchetto è atteso adesso devo inviare il pacchetto per disabilitare a configurazione 
            //che non è stata programmata. 
            //Quindi se ho scritto l'oggetto 6 adesso devo scrivere un oggetto 7 vuoto e viceversa

            byte[] buffer = new byte[0];
            CtzObjects ctZobj = (CtzObjects)packet[3];
            switch (ctZobj)
            {
                case CtzObjects.OfflineProgram:
                    buffer = protocol.buildEmptyDataLoggerReadingProgPacket();
                    break;

                case CtzObjects.DataloggerProgram:
                    buffer = protocol.buildOfflineReadingProgPacket(new ContazNBIoTProtocol.OfflineReadingData());
                    break;
            }

            if (buffer == null)
            {
                LoggerManager.Warn($"ID {idtlt} Error in prepearing packet for command {stratComm.Ticket} ({stratComm.Key})");
                updateCommandResult(sr, StatoComando.Ko);
                return null;
            }

            commandStep = 2;
            return new PacketsContainer(buffer);
        }

        protected virtual PacketsContainer executeStep2(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr)
        {
            //Qui devo ricevere solo la risposta alla richiesta di scrittura dell'oggetto 6 o dell'oggetto 7
            //Qualunque altro pacchetto non va bene, ma soprattutto, se non ricevo la risposta
            //alla richiesta di scrittura dell'oggetto 6 o 7 non posso dichiarare eseguito il comando.

            //Se ho ricevuto un pacchetto da scartare restituisco null
            if (discardWrongPacket(receivedPacketType, packet, sr, CtzPacketType.Write, new CtzObjects[] { CtzObjects.OfflineProgram, CtzObjects.DataloggerProgram }, commandStep))
                return null;

            //Se il pacchetto è atteso adesso posso dichiarare concluso il comando

            updateCommandResult(sr, StatoComando.Ok);
            commandStep = 3;
            return new PacketsContainer(new byte[0]);
        }

        private MixedReadingData createMixedReadingDataForCommand(string cmdString)
        {
            MixedReadingData mixedReadingData = new MixedReadingData();

            switch (cmdString)
            {
                case "Hourly":
                case "Basic":
                case "Extended":
                case "Complete":
                    mixedReadingData.offlineReadingData = createOfflineReadingDataForCommand(cmdString);
                    break;

                case "Basic24":
                case "Extended24":
                case "Complete24":
                    mixedReadingData.dataLoggerReadingData = createDataLoggerReadingDataForCommand(cmdString);
                    break;
            }
            return mixedReadingData;
        }

        private ContazNBIoTProtocol.DataLoggerReadingDataBase createDataLoggerReadingDataForCommand(string cmdString)
        {
            //I possibili valori della stringa di comando sono i seguenti: 
            //Basic24, Extended24, Complete24

            //E queste sono le tre configurazioni richieste:
            //Basic Reading with 24 readings per day: one every sharp hour.
            //Extended Reading with 24 readings per day: one every sharp hour.
            //Complete Reading with 24 readings per day: one every sharp hour.
            //Non prevedo la possibilità di configurare le letture orarie sul dataLogger.
            if (string.IsNullOrEmpty(cmdString))
            {
                LoggerManager.Warn($"ID {idtlt} Value not received for command {stratComm.Ticket} ({stratComm.Key})");
                return null;
            }

            //0x00 Basica, 0x01 Estesa, 0x02 Completa, 0xN3 giornaliera di N giorni 
            byte readingType = 0x00; //Inizializzo il tipo di lettura a basica
            switch (cmdString)
            {
                case "Basic24":
                    readingType = 0x00;
                    break;

                case "Extended24":
                    readingType = 0x01;
                    break;

                case "Complete24":
                    readingType = 0x02;
                    break;

                default:
                    LoggerManager.Warn($"ID {idtlt} Invalid value {cmdString} for command {stratComm.Ticket} ({stratComm.Key})");
                    return null;
            }

            //Questo switch è molto brutto. Per toglierlo potrei spostare i metodi createDataLoggerReadingData...
            //nei rispettivi protocolli e gestire le differenze nelle due diverse implementazione del metodo.
            //Tuttavia preferisco comunque questo switch brutto per i seguenti motivi:
            //1) I metodi non creano delle strutture con valori generici o che sono passati per argomento, essi 
            //   creano delle strutture con dei valori fissi e dipendenti dal comando. Non essendo dei metodi 
            //   che possono essere usati in altre occasioni posso anche lasciarli qui nella macchina a stati 
            //   dedicata al comando.
            //2) Le azioni eseguite nei metodi non sono di competenza del protocollo.
            //3) La gerarchia delle strategia di Contazara è basata sul tipo di strategia (Reset, data download, 
            //   firmware upgrade) e non sul protocollo implementato, pertanto nella strategia sono inevitabili
            //   e già presenti delle decisioni basate sul tipo di protocollo. Rimuovere questa non ripulirebbe 
            //   la strategia da questo tipo di switch.
            switch (deviceProtoType)
            {
                case CtzDeviceProtocol.Rev00:
                    return createDataLoggerReadingDataForBase(readingType);

                case CtzDeviceProtocol.Rev01:
                case CtzDeviceProtocol.Rev02:
                case CtzDeviceProtocol.Rev10:
                    return createDataLoggerReadingDataForRev1(readingType);

                default:
                    return null;
            }
        }

        private ContazNBIoTRev01Protocol.DataLoggerReadingDataRev01 createDataLoggerReadingDataForRev1(byte readingType)
        {
            //Qui posso gestire solo letture basiche estese o complete.
            if ((readingType < 0x00) || (readingType > 0x02))
            {
                LoggerManager.Warn($"ID {idtlt} Unaccepted reading type: {readingType}");
                return null;
            }

            ContazNBIoTRev01Protocol.DataLoggerReadingDataRev01 dataLoggerReadingData = new ContazNBIoTRev01Protocol.DataLoggerReadingDataRev01();

            //Attivazione
            dataLoggerReadingData.Active = 0x01;

            //Struttura start
            ContazNBIoTRev01Protocol.Start startStruct = new ContazNBIoTRev01Protocol.Start();
            startStruct.interval = 60; //Devo estrarre una lettura ogni 60 minuti
            startStruct.readType = readingType;
            startStruct.setMstruct(new byte[] { 0, 0, 0, 7, 0 }); //Data inizo campagna: tutti i giorni alle 00:00
            dataLoggerReadingData.setStartStruct(0, startStruct);

            //Struttura stop
            ContazNBIoTRev01Protocol.Stop stopStruct = new ContazNBIoTRev01Protocol.Stop();
            //il campo mode indica se l'hub si deve connetere al SAC dopo la lettura. //NB Connection(01h yes, 00h no)
            stopStruct.SetMode(0x00); //Non si connette al SAC dopo i campionamento.
            //minuti, ora, giorno, giorno della settimana, mese 
            stopStruct.SetMstruct(new byte[] { 55, 23, 0, 7, 0 }); //Data fine campagna: tutti i giorni alle 23:55
            dataLoggerReadingData.setStopStruct(0, stopStruct);

            //Lascio i serial number vuoti

            return dataLoggerReadingData;
        }

        private ContazNBIoTProtocol.DataLoggerReadingData createDataLoggerReadingDataForBase(byte readingType)
        {
            //Qui posso gestire solo letture basiche estese o complete.
            if ((readingType < 0x00) || (readingType > 0x02))
            {
                LoggerManager.Warn($"ID {idtlt} Unaccepted reading type: {readingType}");
                return null;
            }

            ContazNBIoTProtocol.DataLoggerReadingData dataLoggerReadingData = new ContazNBIoTProtocol.DataLoggerReadingData();

            //Attivazione
            dataLoggerReadingData.Active = 0x01;

            //Struttura start
            dataLoggerReadingData.SetInterval(60); //Devo estrarre una lettura ogni 60 minuti
            dataLoggerReadingData.SetReadType(readingType);
            dataLoggerReadingData.SetStartMoment(0, new byte[] { 0, 0, 0, 7, 0 }); //Data inizo campagna: tutti i giorni alle 00:00

            //Struttura stop
            //minuti, ora, giorno, giorno della settimana, mese 
            dataLoggerReadingData.SetStopMoment(0, new byte[] { 55, 23, 0, 7, 0 }); //Data fine campagna: tutti i giorni alle 23:55

            //Lascio i serial number vuoti

            return dataLoggerReadingData;
        }
    }

    public class MixedReadingData
    {
        public ContazNBIoTProtocol.OfflineReadingData offlineReadingData;
        public ContazNBIoTProtocol.DataLoggerReadingDataBase dataLoggerReadingData;

        //  \_DL |
        // OF \  | NULL | ACT  | DIS  |
        //-----------------------------
        // NULL  | NONE | DATA | NONE |
        //-----------------------------
        // ACT   | OFFL | NONE | OFFL |
        //-----------------------------
        // DIS   | NONE | DATA | NONE |
        //-----------------------------

        public ConfType getActiveConfiguration()
        {
            //Metto questo test per primo. Se sono tutti e due attivi non so quale deve prevalere.
            if ((offlineReadingData?.Active == 0x01) && (dataLoggerReadingData?.Active == 0x01))
                return ConfType.None;

            if (offlineReadingData?.Active == 0x01)
                return ConfType.Offline;

            if (dataLoggerReadingData?.Active == 0x01)
                return ConfType.DataLogger;

            return ConfType.None;
        }

        public enum ConfType
        {
            None,
            Offline,
            DataLogger
        }
    }

    public class ModemSwapCommandStateMachine : CtzCommandStateMachine
    {
        public ModemSwapCommandStateMachine(StrategyCommand stratComm, ContazNBIoTProtocol protocol, TimeZoneHelper timeZoneHelper, string idtlt) : base(stratComm, protocol, timeZoneHelper, idtlt)
        {
        }

        public override PacketsContainer ExecuteStep(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr)
        {
            byte[] buffer = new byte[0];
            switch (commandStep)
            {
                case 0:
                    return executeStep0(receivedPacketType, packet, sr);

                case 1:
                    return executeStep1(receivedPacketType, packet, sr);
            }
            return new PacketsContainer(buffer);
        }

        protected virtual PacketsContainer executeStep0(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr)
        {
            //Questo è lo stato iniziale: è lo stato di ingresso di tutti i comandi. Tutti i comandi vengono lanciati
            //dopo la risposta alla richiesta dati o la risposta al comando precedente. 
            //Il packet type deve essere sempre null.
            if (receivedPacketType != CtzPacketType.Null)
            {
                LoggerManager.Warn($"ID {idtlt} Error in executing command {stratComm.Ticket} ({stratComm.Key})");
                updateCommandResult(sr, StatoComando.Ko);
                return null;
            }

            ContazNBIoTRev02Protocol.SwapStruct swapStruct = extractSwapStruct();
            if (swapStruct == null)
            {
                //Ho un errore nella stringa di comando. 
                //Devo già dichiarare fallito il comando.
                LoggerManager.Warn($"ID {idtlt} Error for command {stratComm.Ticket} ({stratComm.Key})");
                updateCommandResult(sr, StatoComando.Ko);
                return null;
            }

            byte[] buffer = ((ContazNBIoTRev02Protocol)protocol).buildSwapProgPacket(swapStruct);
            if (buffer == null)
            {
                LoggerManager.Warn($"ID {idtlt} Error in prepearing packet for command {stratComm.Ticket} ({stratComm.Key})");
                updateCommandResult(sr, StatoComando.Ko);
                return null;
            }
            commandStep = 1;
            return new PacketsContainer(buffer);
        }

        protected virtual PacketsContainer executeStep1(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr)
        {
            //Qui devo ricevere solo la risposta alla richiesta di scrittura dell'oggetto Swap @ 0x40 
            //Qualunque altro pacchetto non va bene, ma soprattutto, se non ricevo la risposta
            //alla richiesta di scrittura dell'oggetto swap non posso dichiarare eseguito il comando.

            //Se ho ricevuto un pacchetto da scartare restituisco null
            if (discardWrongPacket(receivedPacketType, packet, sr, CtzPacketType.Write, CtzObjects.Swap, commandStep))
                return null;

            //Se il pacchetto è atteso adesso posso dichiarare concluso il comando
            updateCommandResult(sr, StatoComando.Ok);
            commandStep = 2;
            return new PacketsContainer(new byte[0]);
        }

        private ContazNBIoTRev02Protocol.SwapStruct extractSwapStruct()
        {
            if (values.Length != 11)
            {
                LoggerManager.Warn($"ID {idtlt} Wrong number of arguments for command {stratComm.Ticket} ({stratComm.Key})");
                return null;
            }

            if (values[0].ToLower() == "active")
            {
                return extractActiveSwapStruct();
            }

            if (values[0].ToLower() == "disactive")
            {
                return extractDisactiveSwapStruct();
            }

            return null;
        }

        private ContazNBIoTRev02Protocol.SwapStruct extractActiveSwapStruct()
        {
            //Active;MM;GG;WW;HH;mm;MM;GG;WW;HH;mm

            //Attenzione!! Se nell'istante di inizio c'è un wildcard deve esserci anche nell'istante di fine.

            //Pare dei mesi di inizio e fine
            byte startMonth;
            byte endMonth;
            bool numericMonth;
            bool startParsed = byte.TryParse(values[1], out startMonth);
            bool endParsed = byte.TryParse(values[6], out endMonth);

            if (startParsed != endParsed)
            {
                LoggerManager.Warn($"ID {idtlt} Error in parsing command {stratComm.Ticket} ({stratComm.Key}). If a wildcard is present it must be in both start and end monthes.");
                return null;
            }
            numericMonth = startParsed;

            //Controllo di validità del valore del mese
            if (numericMonth)
            {
                if ((startMonth < 1) || (startMonth > 12))
                {
                    LoggerManager.Warn($"ID {idtlt} Error in parsing command {stratComm.Ticket} ({stratComm.Key}). Invalid value {startMonth} for start month.");
                    return null;
                }
                if ((endMonth < 1) || (endMonth > 12))
                {
                    LoggerManager.Warn($"ID {idtlt} Error in parsing command {stratComm.Ticket} ({stratComm.Key}). Invalid value {endMonth} for end month.");
                    return null;
                }
            }



            //parse dei giorni di inizio e fine
            byte startDay;
            byte endDay;
            bool numericDay;
            startParsed = byte.TryParse(values[2], out startDay);
            endParsed = byte.TryParse(values[7], out endDay);

            if (startParsed != endParsed)
            {
                LoggerManager.Warn($"ID {idtlt} Error in parsing command {stratComm.Ticket} ({stratComm.Key}). If a wildcard is present it must be in both start and end days.");
                return null;
            }
            numericDay = startParsed;

            //Controllo di validità del valore del giorno
            if (numericDay)
            {
                if ((startDay < 1) || (startDay > 31))
                {
                    LoggerManager.Warn($"ID {idtlt} Error in parsing command {stratComm.Ticket} ({stratComm.Key}). Invalid value {startDay} for start day.");
                    return null;
                }
                if ((endDay < 1) || (endDay > 31))
                {
                    LoggerManager.Warn($"ID {idtlt} Error in parsing command {stratComm.Ticket} ({stratComm.Key}). Invalid value {endDay} for end day.");
                    return null;
                }
            }



            //parse dei giorni della settimana di inizio e fine
            byte startWeekDay;
            byte endWeekDay;
            bool numericWeekDay;
            startParsed = byte.TryParse(values[3], out startWeekDay);
            endParsed = byte.TryParse(values[8], out endWeekDay);

            if (startParsed != endParsed)
            {
                LoggerManager.Warn($"ID {idtlt} Error in parsing command {stratComm.Ticket} ({stratComm.Key}). If a wildcard is present it must be in both start and end week days.");
                return null;
            }
            numericWeekDay = startParsed;

            //Controllo di validità del valore del giorno della settimana
            if (numericWeekDay)
            {
                if ((startWeekDay < 1) || (startWeekDay > 7))
                {
                    LoggerManager.Warn($"ID {idtlt} Error in parsing command {stratComm.Ticket} ({stratComm.Key}. Invalid value {startWeekDay} for start week day.");
                    return null;
                }
                if ((endWeekDay < 1) || (endWeekDay > 7))
                {
                    LoggerManager.Warn($"ID {idtlt} Error in parsing command {stratComm.Ticket} ({stratComm.Key}. Invalid value {endWeekDay} for end week day.");
                    return null;
                }
            }



            //Parse delle ore e dei minuti di inizio e fine. Questi non possono avere wildcards.
            //Se il parse fallisce fallisce il comando
            byte startHour;
            if (!byte.TryParse(values[4], out startHour))
            {
                LoggerManager.Warn($"ID {idtlt} Error in parsing command {stratComm.Ticket} ({stratComm.Key}. Invalid value {values[4]} for start hour");
                return null;
            }

            //Controllo di validità del valore dell'ora
            if (startHour > 23)
            {
                LoggerManager.Warn($"ID {idtlt} Error in parsing command {stratComm.Ticket} ({stratComm.Key}. Invalid value {startHour} for start hour");
                return null;
            }

            byte startMinute;
            if (!byte.TryParse(values[5], out startMinute))
            {
                LoggerManager.Warn($"ID {idtlt} Error in parsing command {stratComm.Ticket} ({stratComm.Key}. Invalid value {values[5]} for start minute");
                return null;
            }
            //Controllo di validità del valore del minuto
            if (startMinute > 59)
            {
                LoggerManager.Warn($"ID {idtlt} Error in parsing command {stratComm.Ticket} ({stratComm.Key}. Invalid value {startMinute} for start minute");
                return null;
            }

            byte endHour;
            if (!byte.TryParse(values[9], out endHour))
            {
                LoggerManager.Warn($"ID {idtlt} Error in parsing command {stratComm.Ticket} ({stratComm.Key}. Invalid value {values[9]} for end hour");
                return null;
            }

            //Controllo di validità del valore dell'ora
            if (endHour > 23)
            {
                LoggerManager.Warn($"ID {idtlt} Error in parsing command {stratComm.Ticket} ({stratComm.Key}. Invalid value {endHour} for end hour");
                return null;
            }

            byte endMinute;
            if (!byte.TryParse(values[10], out endMinute))
            {
                LoggerManager.Warn($"ID {idtlt} Error in parsing command {stratComm.Ticket} ({stratComm.Key}. Invalid value {values[10]} for end minute");
                return null;
            }
            //Controllo di validità del valore del minuto
            if (endMinute > 59)
            {
                LoggerManager.Warn($"ID {idtlt} Error in parsing command {stratComm.Ticket} ({stratComm.Key}. Invalid value {endMinute} for end minute");
                return null;
            }

            //Se sono arrivato fino qui ho tutte le informazioni per popolare la SwapStruct
            ContazNBIoTRev02Protocol.SwapStruct result = new ContazNBIoTRev02Protocol.SwapStruct();
            result.active = 1;


            //Popolo la struttura start
            result.startMStruct[0] = startMinute;
            result.startMStruct[1] = startHour;
            result.startMStruct[2] = numericDay ? startDay : (byte)0;

            if (numericWeekDay)
            {
                if (startWeekDay == 7)
                    result.startMStruct[3] = 0;
                else
                    result.startMStruct[3] = startWeekDay;
            }
            else
                result.startMStruct[3] = 7;

            result.startMStruct[4] = numericMonth ? startMonth : (byte)0;



            //Popolo la struttura end
            result.endMStruct[0] = endMinute;
            result.endMStruct[1] = endHour;
            result.endMStruct[2] = numericDay ? endDay : (byte)0;

            if (numericWeekDay)
            {
                if (endWeekDay == 7)
                    result.endMStruct[3] = 0;
                else
                    result.endMStruct[3] = endWeekDay;
            }
            else
                result.endMStruct[3] = 7;

            result.endMStruct[4] = numericMonth ? endMonth : (byte)0;


            return result;
        }

        private ContazNBIoTRev02Protocol.SwapStruct extractDisactiveSwapStruct()
        {
            ContazNBIoTRev02Protocol.SwapStruct swapStruct = new ContazNBIoTRev02Protocol.SwapStruct();
            swapStruct.active = 0;
            swapStruct.startMStruct = new byte[] { 0x3d, 0x00, 0x00, 0x00, 0x00 };
            swapStruct.endMStruct = new byte[] { 0x3d, 0x00, 0x00, 0x00, 0x00 };
            return swapStruct;
        }
    }

    public class ModemFotaWindowCommandStateMachine : CtzCommandStateMachine
    {
        protected ContazNBIoTRev02Protocol.ModemFotaWindow modemFotaWindow = null;
        protected readonly UTF8Encoding utf8Encoding;


        public ModemFotaWindowCommandStateMachine(StrategyCommand stratComm, ContazNBIoTProtocol protocol, TimeZoneHelper timeZoneHelper, string idtlt) : base(stratComm, protocol, timeZoneHelper, idtlt)
        {
            utf8Encoding = new UTF8Encoding(false, true);
        }

        public override PacketsContainer ExecuteStep(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr)
        {
            byte[] buffer = new byte[0];
            switch (commandStep)
            {
                case 0:
                    return executeStep0(receivedPacketType, packet, sr);

                case 1:
                    return executeStep1(receivedPacketType, packet, sr);
            }
            return new PacketsContainer(buffer);
        }

        protected virtual PacketsContainer executeStep0(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr)
        {
            //Questo è lo stato iniziale: è lo stato di ingresso di tutti i comandi. Tutti i comandi vengono lanciati
            //dopo la risposta alla richiesta dati o la risposta al comando precedente. 
            //Il packet type deve essere sempre null.
            if (receivedPacketType != CtzPacketType.Null)
            {
                LoggerManager.Warn($"ID {idtlt} Error in executing command {stratComm.Ticket} ({stratComm.Key})");
                updateCommandResult(sr, StatoComando.Ko);
                return null;
            }

            modemFotaWindow = extractModemFotaWindow();
            if (modemFotaWindow == null)
            {
                //Ho un errore nella stringa di comando. 
                //Devo già dichiarare fallito il comando.
                LoggerManager.Warn($"ID {idtlt} Error for command {stratComm.Ticket} ({stratComm.Key})");
                updateCommandResult(sr, StatoComando.Ko);
                return null;
            }


            byte[] buffer = new byte[0];
            buffer = ((ContazNBIoTRev02Protocol)protocol).buildModemFotaWindowProgPacket(modemFotaWindow);

            if (buffer == null)
            {
                LoggerManager.Warn($"ID {idtlt} Error in prepearing packet for command {stratComm.Ticket} ({stratComm.Key})");
                updateCommandResult(sr, StatoComando.Ko);
                return null;
            }
            commandStep = 1;
            return new PacketsContainer(buffer);
        }

        protected virtual PacketsContainer executeStep1(CtzPacketType receivedPacketType, byte[] packet, IStrategyResult sr)
        {
            //Qui devo ricevere solo la risposta alla richiesta di scrittura dell'oggetto Modem FOTA Window A 0x41 
            //Qualunque altro pacchetto non va bene, ma soprattutto, se non ricevo la risposta
            //alla richiesta di scrittura dell'oggetto Modem FOTA Window non posso dichiarare eseguito il comando.

            //Se ho ricevuto un pacchetto da scartare restituisco null
            if (discardWrongPacket(receivedPacketType, packet, sr, CtzPacketType.Write, CtzObjects.ModemFotaWindow, commandStep))
                return null;

            //Se il pacchetto è atteso adesso posso dichiarare concluso il comando
            updateCommandResult(sr, StatoComando.Ok);
            commandStep = 2;
            return new PacketsContainer(new byte[0]);
        }

        private ContazNBIoTRev02Protocol.ModemFotaWindow extractModemFotaWindow()
        {
            if (values.Length != 9)
            {
                LoggerManager.Warn($"ID {idtlt} Wrong number of arguments for command {stratComm.Ticket} ({stratComm.Key})");
                return null;
            }

            if (values[0].ToLower() == "active")
            {
                return extractActiveModemFotaWindow();
            }

            if (values[0].ToLower() == "disactive")
            {
                return extractDisactiveModemFotaWindow();
            }

            return null;
        }

        private ContazNBIoTRev02Protocol.ModemFotaWindow extractActiveModemFotaWindow()
        {
            //Active;Ipaddr;Port;MM;GG;WW;HH;mm;intervalLength

            //Parse dell'IP address
            //Faccio il parse usando l'IPAddress per verificare che la tringa che rappresenta l'indirizzo IP sia formalmente corretta
            IPAddress ipAddress = null;
            byte[] ipAddBytes = null;
            if (!IPAddress.TryParse(values[1], out ipAddress))
            {
                LoggerManager.Warn($"ID {idtlt} Error in parsing command {stratComm.Ticket} ({stratComm.Key}). Invalid value {values[1]} for IP address.");
                return null;
            }
            //ipAddBytes = ipAddress.GetAddressBytes();

            //Ho fatto il parse usando l'IPAddress per verificare che la tringa che rappresenta l'indirizzo IP sia formalmente corretta
            //Ma per estrarre i bytes da inviare nel pacchetto non uso l'IPAddress perchè nel pacchetto ci vogliono le codifiche ASCII.
            //Per il comandi RIftel questa codifica la facevo nel protocollo, nel metodo che costruisce il pacchetto, e forse sarebbe
            //anche più corretto, ma in questo modo dovrei gestire nel protocollo le finestre attive e disattive. In questo modo 
            //gestisco qui la differenza tra finestre attive e disattive e nel protocollo mi limito a creatre il pacchetto sulla base 
            //dei bytes estratti qui.
            ipAddBytes = utf8Encoding.GetBytes(StringByteHelper.FixStringLength(values[1], 16));


            //Parse della porta
            ushort port;
            byte[] portBytes = null;
            if (!ushort.TryParse(values[2], out port))
            {
                LoggerManager.Warn($"ID {idtlt} Error in parsing command {stratComm.Ticket} ({stratComm.Key}. Invalid value {values[2]} for TCP Port.");
                return null;
            }
            portBytes = BitConverter.GetBytes(port);

            byte startMonth;
            bool numericMonth = byte.TryParse(values[3], out startMonth);
            //Controllo di validità del valore del mese
            if (numericMonth)
            {
                if ((startMonth < 1) || (startMonth > 12))
                {
                    LoggerManager.Warn($"ID {idtlt} Error in parsing command {stratComm.Ticket} ({stratComm.Key}). Invalid value {startMonth} for start month.");
                    return null;
                }
            }



            byte startDay;
            bool numericDay = byte.TryParse(values[4], out startDay);
            //Controllo di validità del valore del giorno
            if (numericDay)
            {
                if ((startDay < 1) || (startDay > 31))
                {
                    LoggerManager.Warn($"ID {idtlt} Error in parsing command {stratComm.Ticket} ({stratComm.Key}). Invalid value {startDay} for start day.");
                    return null;
                }
            }


            byte startWeekDay;
            bool numericWeekDay = byte.TryParse(values[5], out startWeekDay);
            //Controllo di validità del valore del giorno della settimana
            if (numericWeekDay)
            {
                if ((startWeekDay < 1) || (startWeekDay > 7))
                {
                    LoggerManager.Warn($"ID {idtlt} Error in parsing command {stratComm.Ticket} ({stratComm.Key}. Invalid value {startWeekDay} for start week day.");
                    return null;
                }
            }


            //Parse delle ore e dei minuti di inizio e fine. Questi non possono avere wildcards.
            //Se il parse fallisce fallisce il comando
            byte startHour;
            if (!byte.TryParse(values[6], out startHour))
            {
                LoggerManager.Warn($"ID {idtlt} Error in parsing command {stratComm.Ticket} ({stratComm.Key}. Invalid value {values[6]} for start hour.");
                return null;
            }

            //Controllo di validità del valore dell'ora
            if (startHour > 23)
            {
                LoggerManager.Warn($"ID {idtlt} Error in parsing command {stratComm.Ticket} ({stratComm.Key}. Invalid value {startHour} for start hour.");
                return null;
            }

            byte startMinute;
            if (!byte.TryParse(values[7], out startMinute))
            {
                LoggerManager.Warn($"ID {idtlt} Error in parsing command {stratComm.Ticket} ({stratComm.Key}. Invalid value {values[7]} for start minute.");
                return null;
            }
            //Controllo di validità del valore del minuto
            if (startMinute > 59)
            {
                LoggerManager.Warn($"ID {idtlt} Error in parsing command {stratComm.Ticket} ({stratComm.Key}. Invalid value {startMinute} for start minute.");
                return null;
            }


            //Parse della durata
            short intervalLength;
            byte[] intervalLengthBytes = null;
            if (!short.TryParse(values[8], out intervalLength))
            {
                LoggerManager.Warn($"ID {idtlt} Error in parsing command {stratComm.Ticket} ({stratComm.Key}. Invalid value {values[8]} for interval length.");
                return null;
            }
            intervalLengthBytes = BitConverter.GetBytes(intervalLength);


            //Se sono arrivato fino qui ho tutte le informazioni per popolare la ModemFotaWindow
            ContazNBIoTRev02Protocol.ModemFotaWindow modemFotaWindow = new ContazNBIoTRev02Protocol.ModemFotaWindow();
            modemFotaWindow.active = 1;

            //Popolo l'indirizzo IP
            Array.Copy(ipAddBytes, modemFotaWindow.ipAddr, ipAddBytes.Length);

            //Popolo la porta
            Array.Copy(portBytes, modemFotaWindow.port, portBytes.Length);

            //Popolo la struttura start
            modemFotaWindow.startMStruct[0] = startMinute;
            modemFotaWindow.startMStruct[1] = startHour;
            modemFotaWindow.startMStruct[2] = numericDay ? startDay : (byte)0;

            if (numericWeekDay)
            {
                if (startWeekDay == 7)
                    modemFotaWindow.startMStruct[3] = 0;
                else
                    modemFotaWindow.startMStruct[3] = startWeekDay;
            }
            else
                modemFotaWindow.startMStruct[3] = 7;

            modemFotaWindow.startMStruct[4] = numericMonth ? startMonth : (byte)0;


            //Popolo l'intervallo
            //Vedere se l'ordine va bene o si deve fare il reverse
            Array.Copy(intervalLengthBytes, modemFotaWindow.intervalLength, intervalLengthBytes.Length);

            return modemFotaWindow;
        }

        private ContazNBIoTRev02Protocol.ModemFotaWindow extractDisactiveModemFotaWindow()
        {
            ContazNBIoTRev02Protocol.ModemFotaWindow mfw = new ContazNBIoTRev02Protocol.ModemFotaWindow();
            mfw.startMStruct = new byte[] { 0x3d, 0x00, 0x00, 0x00, 0x00 };
            return mfw;
        }

    }

    #endregion macchine a stati per i comandi

    #region Encoder per i timer del PSM

    public static class PsmTimersEncoder
    {

        /*
        Codifica del TAU timer secondo il documento 3GPP TS 24.008 V16.4.0 (2020-03)
        Table 10.5.163a/3GPP TS 24.008

        GPRS Timer 3 value (octet 3)
        Bits 5 to 1 represent the binary coded timer value.
        Bits 6 to 8 defines the timer value unit for the GPRS timer as follows:
        
        Bits 
        8 7 6
        0 0 0 value is incremented in multiples of 10 minutes 
        0 0 1 value is incremented in multiples of 1 hour 
        0 1 0 value is incremented in multiples of 10 hours
        0 1 1 value is incremented in multiples of 2 seconds
        1 0 0 value is incremented in multiples of 30 seconds
        1 0 1 value is incremented in multiples of 1 minute
        1 1 0 value is incremented in multiples of 320 hours (NOTE 1)
        1 1 1 value indicates that the timer is deactivated (NOTE 2).

        NOTE 1:	This timer value unit is only applicable to the T3312 extended value IE and the T3412 extended value IE (see 3GPP TS 24.301 [120]). 
        If the UE receives the IE in an integrity protected message, then it shall interpret the value as multiples of 320 hours. 
        Otherwise it shall interpret the value as multiples of 1 hour.
        If the network receives the IE in S1 mode, the network shall interpret the value as multiples of 320 hours, regardless whether the IE is 
        received in an integrity protected message (e.g., an ATTACH REQUEST message or TRACKING AREA UPDATE REQUEST message (see 3GPP TS 24.301 [120])) or not. 
        Otherwise it shall interpret the value as multiples of 1 hour.

        NOTE 2:	This timer value unit is not applicable to the T3412 extended value IE. 
        If this timer value is received, the T3412 extended value IE shall be considered as not included in the message (see 3GPP TS 24.301 [120]).
        */

        /*
        Nello stesso documento si trova anche la codifica del RAT tier T3324
        Timer value (octet 2)

        Bits 5 to 1 represent the binary coded timer value.

        Bits 6 to 8 defines the timer value unit for the GPRS timer as follows:
        Bits 
        8 7 6
        0 0 0  value is incremented in multiples of 2 seconds
        0 0 1  value is incremented in multiples of 1 minute 
        0 1 0  value is incremented in multiples of decihours
        1 1 1  value indicates that the timer is deactivated.

        Other values shall be interpreted as multiples of 1 minute in this version of the protocol.
        */

        private static int[][] tauTimerTable;
        private static int[][] ratTimerTable;
        static PsmTimersEncoder()
        {
            createTauTimerTable();
            createRatTimerTable();
        }

        private static void createTauTimerTable()
        {
            tauTimerTable = new int[8][];
            //Unit in seconds    High three bits   Lower limit in seconds   Higher limit in seconds
            tauTimerTable[0] = new int[4] { 2, 0x60, 0, 62 };
            tauTimerTable[1] = new int[4] { 30, 0x80, 62, 930 };
            tauTimerTable[2] = new int[4] { 60, 0xA0, 930, 1860 };
            tauTimerTable[3] = new int[4] { 600, 0x00, 1860, 18600 };
            tauTimerTable[4] = new int[4] { 3600, 0x20, 18600, 111600 };
            tauTimerTable[5] = new int[4] { 36000, 0x40, 111600, 1116000 };
            tauTimerTable[6] = new int[4] { 1152000, 0xC0, 1116000, int.MaxValue };
            tauTimerTable[7] = new int[4] { -1, 0xE0, int.MinValue, -1 };
        }

        private static void createRatTimerTable()
        {
            ratTimerTable = new int[4][];
            //Unit in seconds    High three bits   Lower limit in seconds   Higher limit in seconds
            ratTimerTable[0] = new int[4] { 2, 0x00, 0, 62 };
            ratTimerTable[1] = new int[4] { 60, 0x20, 62, 1860 };
            ratTimerTable[2] = new int[4] { 360, 0x40, 1860, 11160 };
            ratTimerTable[3] = new int[4] { -1, 0xE0, int.MinValue, -1 };
        }

        #region Tau timer

        #region Tau timer encode

        public static byte TAUTimerEncode(TimeSpan interval)
        {
            return timerEncode(interval, TimerType.TAU_T3412);
        }

        #endregion Tau timer encode


        #region Tau timer decode

        public static TimeSpan? TAUTimerDecode(byte encodedTauTimer)
        {
            return timerDecode(encodedTauTimer, TimerType.TAU_T3412);
        }

        #endregion Tau timer decode

        #endregion Tau timer

        #region Rat timer

        #region Rat timer encode

        public static byte RATTimerEncode(TimeSpan interval)
        {
            return timerEncode(interval, TimerType.RAT_T3324);
        }

        #endregion Rat timer encode


        #region Rat timer decode

        public static TimeSpan? RATTimerDecode(byte encodedRatTimer)
        {
            return timerDecode(encodedRatTimer, TimerType.RAT_T3324);
        }

        #endregion Rat timer decode

        #endregion Rat timer

        #region Common to both timer

        #region encode

        private static byte timerEncode(TimeSpan interval, TimerType timerType)
        {
            int[] row = scanTableInterval(interval, timerType);
            int highBits = row[(int)DataType.HighBytes];

            byte lowBits = timerGetLowBits(interval, row[(int)DataType.Unit], timerType);
            if (lowBits > 31)
                throw new FormatException($"Error in encoding timer: unexpected value {lowBits}");

            byte retVal = (byte)(highBits | lowBits);
            return retVal;
        }

        private static byte timerGetLowBits(TimeSpan interval, int unit, TimerType timerType)
        {
            int seconds = (int)interval.TotalSeconds;

            if ((timerType == TimerType.TAU_T3412) && (unit == 1152000) && (seconds <= unit))
                return 1;

            if (seconds < 0)
                return 0;

            int measure = seconds / unit;
            if (seconds % unit != 0)
                measure++;

            if (measure > 31)
                throw new FormatException($"Error in encoding timer: unexpected value {measure}");

            return (byte)measure;
        }

        private static int[] scanTableInterval(TimeSpan interval, TimerType timerType)
        {
            int seconds = (int)interval.TotalSeconds;
            return scanTableInterval(seconds, timerType);
        }

        private static int[] scanTableInterval(int seconds, TimerType timerType)
        {
            int[][] table = null;
            switch (timerType)
            {
                case TimerType.TAU_T3412:
                    table = tauTimerTable;
                    break;

                case TimerType.RAT_T3324:
                    table = ratTimerTable;
                    break;
            }

            if (table == null)
                throw new FormatException("Error in decoding timer");

            if (seconds == 0)
                return table[0];

            if (seconds == int.MinValue)
                return table[table.Length - 1];

            for (int i = 0; i < table.Length; i++)
            {
                if ((seconds > table[i][2]) && (seconds <= table[i][3]))
                {
                    return table[i];
                }
            }

            throw new FormatException("Error in encoding timer");
        }


        #endregion encode

        #region decode

        private static TimeSpan? timerDecode(byte encodedTimer, TimerType timerType)
        {
            //Calcolo l'unità
            int seconds = scanTable(encodedTimer, timerType);
            if (seconds == -1)
            {
                //Il byte indica che il TAU timer è disabilitato.
                //Non si può decodificare in un tempo.
                //return TimeSpan.Zero;
                return null;
            }

            //Calcolo la misura
            int measure = encodedTimer & 0x1F;

            return new TimeSpan(0, 0, seconds * measure);
        }


        private static int scanTable(byte encodedTimer, TimerType timerType)
        {
            int[][] table = null;
            switch (timerType)
            {
                case TimerType.TAU_T3412:
                    table = tauTimerTable;
                    break;

                case TimerType.RAT_T3324:
                    table = ratTimerTable;
                    break;
            }

            if (table == null)
                throw new FormatException("Error in decoding timer");

            int highBits = encodedTimer & 0xE0;

            for (int i = 0; i < table.Length; i++)
            {
                if (table[i][1] == highBits)
                {
                    return table[i][0];
                }
            }

            throw new FormatException("Error in decoding timer");
        }

        #endregion decode

        #endregion Common to both timer

        private enum TimerType
        {
            TAU_T3412,
            RAT_T3324
        }

        private enum DataType
        {
            Unit = 0,
            HighBytes = 1
        }
    }

    #endregion Encoder per i timer del PSM
}

