using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PersistentStore
{
    //Questa classe serve soltanto all'SMSService per inoltrare SMS al SAC
    [System.Runtime.Serialization.DataContractAttribute()]
    public class SmsDataToSAC
    {
        [System.Runtime.Serialization.DataMemberAttribute()]
        public string smsOrigAddress;

        [System.Runtime.Serialization.DataMemberAttribute()]
        public string smsRecipientAddress;
        
        [System.Runtime.Serialization.DataMemberAttribute()]
        public SMSCommunication strategyCommunication;

        public SmsDataToSAC(string originatorAddress, string recipAddress, SMSCommunication strategyComm)
        {
            smsOrigAddress = originatorAddress;
            smsRecipientAddress = recipAddress;
            strategyCommunication = strategyComm;
        }
    }
}
