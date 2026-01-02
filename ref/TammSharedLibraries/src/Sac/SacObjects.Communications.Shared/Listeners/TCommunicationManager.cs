using System.Threading;

namespace SACObjects.Communications.Listeners
{
    public abstract class TCommunicationManager
    {
        /// <summary>
        /// CancellationToken usato per terminare il Manager ed i tasks eventualmente da lui creati
        /// </summary>
        protected CancellationToken GeneralCancellationToken { get; private set; }

        /// <summary>
        /// Conserva il token di cancellazione generale per il Manager e i task che esso crea.
        /// Poi invoca il Run() per iniziare l'esecuzione del gestore delle comunicazioni.
        /// </summary>
        public void Run(object cancellationToken)
        {
            GeneralCancellationToken = (CancellationToken)cancellationToken;
            Run();
        }

        /// <summary>
        /// Ridefinire per implementare il corpo del gestore delle comunicazioni
        /// Deve controllare il GeneralCancellationToken per decidere quando terminare
        /// </summary>
        protected abstract void Run();


        //NOTA: potrebbe essere utile un metodo che informi quando effettivamente il Manager e gli eventuali sotto task da lui creati sono tutti terminati
        /// <summary>
        /// Ridefinire per implementare la modalita' di terminazione
        /// </summary>
        //public abstract void Terminate();
    }
}
