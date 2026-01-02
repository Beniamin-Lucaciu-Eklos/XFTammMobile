using System;

namespace SACObjects.Communications.DataManagers
{
    public abstract class BaseCommandFromMDM
    {
        public TimeSpan WaitTimePost;       //Tempo di assestamento da attendere dopo l'esecuzione del comando (Inserito per MeterItalia PP4 ma generalizzato per potere essere usato anche da altri)
    }
}
