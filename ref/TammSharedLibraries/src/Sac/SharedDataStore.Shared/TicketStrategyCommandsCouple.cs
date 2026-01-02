using System;
using System.Collections.Generic;
using System.Linq;

namespace SharedDataStore
{
    public class TicketStrategyCommandsCouple
    {
        public Guid Ticket;
        public List<StrategyCommand> Commands = new List<StrategyCommand>();

        public static List<TicketStrategyCommandsCouple> GroupByTickets(List<StrategyCommand> commands)
        {
            return commands.GroupBy(t => t.Ticket).Select(g => new TicketStrategyCommandsCouple() { Ticket = g.Key, Commands = g.ToList() }).ToList();
        }     

        public void moveAPNCommandToEnd()
        {
            //Se nella lista c'è un solo comando non faccio niente: se il comando è APN di sicuro è l'ultimo!
            if (Commands.Count == 1)
                return;

            Commands.Sort((l, r) => (IsAPN(l.Key) ? 1 : 0) + (IsAPN(r.Key) ? -1 : 0));
            ////Devo considerare anche il caso di APN sul secondo DCE. Aggiungo la ricerca di E.E.2
            //StrategyCommand[] apnCommands = Commands.Where(sc => (sc.Key == "E.E.1" || sc.Key == "e.e.1" || sc.Key == "E.E.2" || sc.Key == "e.e.2")).ToArray();
            ////Se non ci sono comandi APN non faccio niente
            //if ((apnCommands?.Length ?? 0) == 0)
            //    return;
            ////Rimuovo tutti i comandi APN dalla lista
            //Commands.RemoveAll(c => apnCommands.Contains(c));
            ////Li riaggiungo in fondo
            //Commands.AddRange(apnCommands);
        }
        private static bool IsAPN(string txt)
        {
            return txt.Substring(0, 4).ToUpper() == "E.E.";
        }
    }
}
