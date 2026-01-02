using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using SACObjects.Communications.Devices;
using SACObjects.Communications;

namespace SACObjects.Communications.Protocols
{
    public interface ISmsBaseProtocol
    {
        List<SmsToSendData> GetSmsToSendList();

        void EnqueueSmsToSend(byte[] content);

        void SetFeedbackDelegate(Feedback feedbackMethod);
    }
}
