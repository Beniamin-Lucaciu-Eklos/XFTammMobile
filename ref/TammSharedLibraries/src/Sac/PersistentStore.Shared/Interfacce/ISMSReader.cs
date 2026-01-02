using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PersistentStore
{
    public interface ISMSReader
    {
        //Usato solo dall'SmsServer per leggere gli SMS nella Outgoing directory del SAC
        //Il SAC mette gli SMS nella Outgoing directory, e l'SmsServer li legge per inoltrarli
        SmsDataFromSAC GetOutgoingSms(string fileName);

        //Usato solo dall'SmsServer per cancellare i file degli SMS nella Outgoing directory del SAC 
        //dopo averli letti
        void DeleteOutgoingSms(string fileName);
    }
}
