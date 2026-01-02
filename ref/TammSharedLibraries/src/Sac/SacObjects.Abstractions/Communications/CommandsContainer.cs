using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SACObjects.Communications
{
    public class CommandsContainer
    {
        //Costruttore
        public CommandsContainer(List<StrategyCommand> NewCommands, List<StrategyCommand> RunningCommands)
        {
            News = NewCommands;
            Runnings = RunningCommands;
        }
        public CommandsContainer()
        {
            News = new List<StrategyCommand>();
            Runnings = new List<StrategyCommand>();
        }
        public CommandsContainer(params StrategyCommand[] NewCommands)
        {
            News = NewCommands.ToList();
            Runnings = new List<StrategyCommand>();
        }
        public IFirmwareCache FirmwareCache { get; set; }
        public List<StrategyCommand> News { get; set; }
        public List<StrategyCommand> Runnings { get; set; }

        public List<MeterCommandResult> DoneOk { get; protected set; }
        public List<MeterCommandResult> DoneFail { get; protected set; }

        public bool IsEmpty
        {
            get { return Count == 0; }
        }
        public int Count
        {
            get { return News.Count + Runnings.Count; }
        }

        //Metodi pubblici ------------------------------------------------------------------------

        /// <summary>
        /// Trattamento dei file di comando in base all'esito
        /// </summary>
        /// <param name="Results">Esito dei comandi</param>
        public void SetResult(List<MeterCommandResult> Results)
        {
            if (Results == null || News == null || Runnings == null)
                return;

            ////Creo la lista dei comandi andati a buon fine.
            ////List<MeterCommandResult> okMcr = Results.Where(mcr => mcr.Esito == StatoComando.Ok).ToList();
            //HashSet<Guid> okMcrGuids = new HashSet<Guid>(Results.Where(mcr => mcr.Esito == StatoComando.Ok).Select(mcr => mcr.Ticket));
            //List<StrategyCommand> okCommands = News.Where(sc => okMcrGuids.Contains(sc.Ticket)).ToList();
            //okCommands.AddRange(Runnings.Where(sc => okMcrGuids.Contains(sc.Ticket)));


            ////Creo la lista dei comandi falliti
            //HashSet<Guid> failedMcrGuids = new HashSet<Guid>(Results.Where(mcr => mcr.Esito == StatoComando.Ko).Select(mcr => mcr.Ticket));
            //List<StrategyCommand> failedCommands = News.Where(sc => failedMcrGuids.Contains(sc.Ticket)).ToList();
            
            //failedCommands.AddRange(Runnings.Where(sc => failedMcrGuids.Contains(sc.Ticket)));
                     
            ////Creo la lista dei comandi che sono stati messi in progress
            //HashSet<Guid> inProgressMcrGuids = new HashSet<Guid>(Results.Where(mcr => mcr.Esito == StatoComando.InProgress).Select(mcr => mcr.Ticket));
            //List<StrategyCommand> inProgressCommands = News.Where(sc => inProgressMcrGuids.Contains(sc.Ticket)).ToList();


            ////Aggiungo alla lista dei comandi running tutti quei comandi che erano già nella lista dei running, 
            ////ma non sono andati nè a buon fine nè sono falliti. Potrebbe essere caduta la comunicazione ed un
            ////comando che era in running è rimasto in running.
            //inProgressCommands.AddRange(Runnings.Where(sc => (!okCommands.Contains(sc) && !failedCommands.Contains(sc))));


            ////Alcuni comandi potrebbero essere rimasti nella Inbox perchè non c'è stato tempo di processarli.
            ////Creo anche la lista dei comandi rimasti nella inbox. 
            ////Ci metto tutti i comandi che all'inizio erano nella inbox e che alla fne non sono nè ok, nè in progress, nè failed
            //List<StrategyCommand> inboxCommands = News.Where(sc => (!okCommands.Contains(sc) && !failedCommands.Contains(sc) && !inProgressCommands.Contains(sc))).ToList();



            //Inbox
            // Crea un HashSet per lookup più veloce delle chiavi Ticket
            var resultTickets = new HashSet<Guid>(Results.Select(mcr => mcr.Ticket));
            // Comandi che rimangono nella inbox (quelli non presenti nei Results)
            List<StrategyCommand> inboxCommands = News.Where(sc => !resultTickets.Contains(sc.Ticket)).ToList();


            //Running
            var inProgressTickets = new HashSet<Guid>(Results.Where(mcr => mcr.Esito == StatoComando.InProgress).Select(mcr => mcr.Ticket));
            // Comandi in progress: mantiene i running non eseguiti, quelli proseguiti ma non conclusi e quelli nuovi
            List<StrategyCommand> inProgressCommands = Runnings.Where(sc => !resultTickets.Contains(sc.Ticket) || inProgressTickets.Contains(sc.Ticket))  //Running ancora non gestiti o che rimangono tali
                                                              .Concat(News.Where(sc => inProgressTickets.Contains(sc.Ticket)))      //Nuovi running
                                                              .ToList();

            //Se nella conunicazione non è accaduto niente e tutti i comandi che erano nella inbox sono rimasti
            //nella inbox non serve aggiornare la coda della inbox su Redis. Perciò metto la inboxCommands a null
            //in modo che la coda dei comandi in inbox su Redis non venga aggiornata.
            //Per verificare che le due liste siano uguali prima controllo le lunghezze delle due liste. 
            //Se le lunghezze sono differenti mi risparmio l'iterazione.

            //Se la inbox contiene gli stessi elementi della news
            //e viceversa, allora non è cambiata e la metto a null per evitare di fare su Redis la replace di una lista con una uguale.


            if (ListsAreEqual(inboxCommands, News))
                inboxCommands = null;



            //Faccio lo stesso controllo anche sulla lista dei comandi running. Se non è variata la metto a null per evitare 
            //poi di fare su Redis la replace di una lista con una uguale.
            //Non posso omettere questo controllo e mettere a null la lista dei running quando la lista degli inbox non è 
            //cambiata  perchè potrebbe esserci stata un chiamata in cui è stato completato un comando running ma non è stato 
            //eseguito nessun inbox. 
            if (ListsAreEqual(inProgressCommands, Runnings))
                inProgressCommands = null;





            News = inboxCommands;
            Runnings = inProgressCommands;
            DoneOk = Results.Where(mcr => mcr.Esito == StatoComando.Ok).ToList();
            DoneFail = Results.Where(mcr => mcr.Esito == StatoComando.Ko).ToList();

            //Il compito di aggiornare il PdrInfoSource è di chi ha creato il Commands container e lo ha riempito (quindi del session manager)
        }


        /// <summary>
        ///Per verificare che le due liste siano uguali prima controllo le lunghezze delle due liste.
        ///Se le lunghezze sono differenti mi risparmio l'iterazione.
        ///</summary>


        private static bool ListsAreEqual<T>(IReadOnlyCollection<T> list1, IReadOnlyCollection<T> list2)
        {
            if (list1.Count != list2.Count)
                return false;

            // Utilizziamo un HashSet per un confronto più efficiente
            var set = new HashSet<T>(list1);
            return set.SetEquals(list2);
        }

        /// <summary>
        /// Predisposizione stringa per log
        /// </summary>
        public override string ToString() { return $"New {News.Count} / Running {Runnings.Count}"; }
    }
}
