using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PersistentStore
{
    public interface ISmsQueueWriter
    {
        //Usato solo dall'smsServer allo spegnimento per salvare la coda di eventuali SMS ricevuti dal SAC e non inoltrati alla PSTI
        void writeSmsFromSacQueue(Queue<SmsDataFromSAC> smsQueue, string dirName);
             
        //Usato solo dall'smsServer per cancellare il file contenente la coda di eventuali SMS ricevuti dal SAC e non inoltrati alla PSTI
        void deleteSmsFromSacQueueFile(string dirName);

        //Usato solo dall'smsServer allo spegnimento per salvare la coda di eventuali SMS che ancora non sono stati inoltrati verso il SAC
        void writeSmsToSacQueue(Queue<SmsDataToSAC> smsQueue, string dirName);

        //Usato solo dall'smsServer per cancellare il file contenente la coda di eventuali SMS che ancora non sono stati inoltrati verso il SAC
        void deleteSmsToSacQueueFile(string dirName);
    }
}
