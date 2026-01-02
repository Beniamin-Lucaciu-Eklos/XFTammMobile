using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PersistentStore
{
    public interface ISmsQueueReader
    {
        //Usato solo dall'smsServer all'avvio per leggere la coda di eventuali SMS provenienti dal SAC
        //che non erano stati inoltrati verso la PSTI ed erano stati salvati al precedente spegnimento.
        List<SmsDataFromSAC> readSmsFromSacList(string dirName);

        //Usato solo dall'smsServer all'avvio per leggere la coda di eventuali SMS destinati al SAC che 
        //non erano stati inoltrati ed erano stati salvati al precedente spegnimento.
        List<SmsDataToSAC> readSmsToSacList(string dirName);
    }
}
