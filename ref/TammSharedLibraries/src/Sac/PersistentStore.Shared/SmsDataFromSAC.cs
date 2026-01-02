using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PersistentStore
{
    //Questa classe serve soltanto per inoltrare SMS verso l'SMSService
    [System.Runtime.Serialization.DataContractAttribute()]
    public class SmsDataFromSAC
    {
        [System.Runtime.Serialization.DataMemberAttribute()]
        public string origNumber;

        [System.Runtime.Serialization.DataMemberAttribute()]
        public string destNumber;

        [System.Runtime.Serialization.DataMemberAttribute()]
        public string body;

        public SmsDataFromSAC(string smsDestinationNumber, string smsOriginatorNumber, string smsBody)
        {
            destNumber = smsDestinationNumber;
            origNumber = smsOriginatorNumber;
            body = smsBody;
        }
    }
}
