using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PersistentStore
{
    public interface ISMSWriter
    {
        //Usato solo dal SAC per scrivere gli SMS nella Outgoing directory
        bool AddOutgoingSms(SmsDataFromSAC smsData, string outgoingSmsDir);
        //void DeleteOutgoneSms(string fileName);

        //Usato solo dall'SmsServer per scrivere gli SMS nella Incoming directory del SAC
        bool AddIncomingSms(SmsDataToSAC smsData, string incomingSMSDir);
    }
}
