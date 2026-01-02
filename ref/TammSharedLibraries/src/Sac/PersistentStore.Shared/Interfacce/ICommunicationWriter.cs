using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PersistentStore
{
    public interface ICommunicationWriter
    {
        bool AddRejectedSms(SMSCommunication sc);
        void DeleteInboxedSms(string fileName);
        //bool AddRejectedPush(StrategyCommunication sc);
    }
}
