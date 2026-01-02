using System;
using System.Collections.Generic;
using System.Linq;
using TammMobile.Comm.Ctr.Types;

namespace TammMobile.Comm.Ctr.HAL.Common
{
    public class CommandsContainer
    {
        //Costruttore
        public CommandsContainer(List<StrategyCommand> NewCommands, List<StrategyCommand> RunningCommands)
        {
            this.News = NewCommands;
            this.Runnings = RunningCommands;
        }
        public CommandsContainer()
        {
            News = new List<StrategyCommand>();
            Runnings = new List<StrategyCommand>();
        }
        public List<StrategyCommand> News;
        public List<StrategyCommand> Runnings;

        //Metodi pubblici ------------------------------------------------------------------------

        /// <summary>
        /// Trattamento dei file di comando in base all'esito
        /// </summary>
        /// <param name="Id">Identificativo del dispositivo destinatario dei comandi</param>
        /// <param name="Results">Esito del comando</param>
        public void SetResult(string Id, List<MeterCommandResult> Results)
        {
            foreach (MeterCommandResult item in Results)
            {
                switch (item.Esito)
                {
                    case StatoComando.Ok:
                        CommandResult_Eseguito(Id, item.Ticket);
                        break;
                    case StatoComando.InEsecuzione:
                        CommandResult_InEsecuzione(Id, item.Ticket);
                        break;
                    default:
                        CommandResult_KO(Id, item.Ticket);
                        break;
                }
            }
        }

        /// <summary>
        /// Predisposizione stringa per log
        /// </summary>
        public override string ToString() { return string.Format("New {0} / Running {1}", News.Count, Runnings.Count); }

        //Metodi privati -------------------------------------------------------------------------

        /// <summary>
        /// Reject dei comandi che hanno avuto esito KO
        /// </summary>
        /// <param name="Id">Identificativo del dispositivo destinatario dei comandi</param>
        /// <param name="Tckt">Identificativo del comando</param>
        private void CommandResult_KO(string Id, Guid Tckt)
        {
            IEnumerable<StrategyCommand> ExecutedCommands;
            ExecutedCommands = News.Where(t => t.Ticket == Tckt);
            if (ExecutedCommands.Any())
            {
                StrategyCommand[] sca = ExecutedCommands.ToArray();
                LoggerManager.Warn("ID {0} - Reject {1} command(s) from News for [{2}]", Id, sca.Length, Tckt);
                PDRInfoSource.Instance.RejectCommand(Id, sca, false);
                return;
            }
            ExecutedCommands = Runnings.Where(t => t.Ticket == Tckt);
            if (ExecutedCommands.Any())
            {
                StrategyCommand[] sca = ExecutedCommands.ToArray();
                LoggerManager.Warn("ID {0} - Reject {1} command(s) from Runnings for [{2}]", Id, sca.Length, Tckt);
                PDRInfoSource.Instance.RejectCommand(Id, sca, true);
            }
        }

        /// <summary>
        /// Mantenimento dei comandi ancora in corso di esecuzione (trasferimento immagine)
        /// </summary>
        /// <param name="Id">Identificativo del dispositivo destinatario dei comandi</param>
        /// <param name="Tckt">Identificativo del comando</param>
        private void CommandResult_InEsecuzione(string Id, Guid Tckt)
        {
            IEnumerable<StrategyCommand> ExecutedCommands;
            ExecutedCommands = News.Where(t => t.Ticket == Tckt);
            if (ExecutedCommands.Any())
            {
                StrategyCommand[] sca = ExecutedCommands.ToArray();
                LoggerManager.Info("ID {0} - Keep running the downloading procedure for [{1}]", Id, Tckt);
                PDRInfoSource.Instance.KeepCommand(Id, sca);
            }
            else
            {
                //Se era già in Running non c'è da fare nulla
                LoggerManager.Info("ID {0} - Downloading procedure still running for [{1}]", Id, Tckt);
            }
        }

        /// <summary>
        /// Commit dei comandi che hanno avuto successo
        /// </summary>
        /// <param name="Id">Identificativo del dispositivo destinatario dei comandi</param>
        /// <param name="Tckt">Identificativo del comando</param>
        private void CommandResult_Eseguito(string Id, Guid Tckt)
        {
            IEnumerable<StrategyCommand> ExecutedCommands;
            ExecutedCommands = News.Where(t => t.Ticket == Tckt);
            if (ExecutedCommands.Any())
            {
                StrategyCommand[] sca = ExecutedCommands.ToArray();
                LoggerManager.Debug("ID {0} - Commit {1} command(s) from News for [{2}]", Id, sca.Length, Tckt);
                PDRInfoSource.Instance.CommitCommand(Id, sca, false);
                return;
            }
            ExecutedCommands = Runnings.Where(t => t.Ticket == Tckt);
            if (ExecutedCommands.Any())
            {
                StrategyCommand[] sca = ExecutedCommands.ToArray();
                LoggerManager.Debug("ID {0} - Commit {1} command(s) from Runnings for [{2}]", Id, sca.Length, Tckt);
                PDRInfoSource.Instance.CommitCommand(Id, sca, true);
            }
        }
    }
}
