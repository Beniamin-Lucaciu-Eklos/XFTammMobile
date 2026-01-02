using System;
using System.Collections.Generic;
using System.Linq;

namespace TammMobile.Comm.Ctr.Types
{
    public class StrategyCommand
    {
        public Guid Ticket { get; set; }
        public DateTime DataRichiesta { get; set; }
        public CommandName Command { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
    }

    public class TicketStrategyCommandsCouple
    {
        public Guid Ticket;
        public List<StrategyCommand> Commands = new List<StrategyCommand>();

        public static List<TicketStrategyCommandsCouple> GroupByTickets(List<StrategyCommand> commands)
        {
            List<TicketStrategyCommandsCouple> groups = new List<TicketStrategyCommandsCouple>();

            var commandsByTicket = from command in commands
                                   group command by command.Ticket;
            foreach (var commandByTicket in commandsByTicket)
            {
                TicketStrategyCommandsCouple group = null;
                foreach (var command in commandByTicket)
                {
                    if (group == null)
                    {
                        group = new TicketStrategyCommandsCouple();
                        group.Ticket = command.Ticket;
                        groups.Add(group);
                    }
                    group.Commands.Add(command);
                }
            }

            return groups;
        }

        public void RejectAllCommands(string pdr)
        {
            ////Procedendo nel modo seguente i comandi sarbbero salvati come file singoli
            ////foreach (StrategyCommand sc in Commands)
            ////{
            ////    Store.CommandReader.RejectCommand(pdr, sc);
            ////}
            ////Meglio salvarli in uno unico
            //Store.CommandReader.RejectCommand(pdr, Commands.ToArray());
        }

        public void CommitAllCommands(string pdr)
        {
            ////Procedendo nel modo seguente i comandi sarbbero salvati come file singoli
            ////foreach (StrategyCommand sc in Commands)
            ////{
            ////    Store.CommandReader.CommitCommand(pdr, sc);
            ////}
            ////Meglio salvarli in uno unico
            //Store.CommandReader.CommitCommand(pdr, Commands.ToArray());
        }

        public void RejectSingleCommand(string pdr, CommandName cmdName)
        {
            foreach (StrategyCommand sc in Commands)
            {
                if (sc.Command == cmdName)
                {
                    //Store.CommandReader.RejectCommand(pdr, sc);
                }
            }
        }

        public void CommitSingleCommand(string pdr, CommandName cmdName)
        {
            foreach (StrategyCommand sc in Commands)
            {
                if (sc.Command == cmdName)
                {
                    //Store.CommandReader.CommitCommand(pdr, sc);
                }
            }
        }
    }
}
