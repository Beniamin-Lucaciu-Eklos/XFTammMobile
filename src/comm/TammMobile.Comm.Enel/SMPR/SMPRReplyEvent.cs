using System;
using Terranova.CrossPlatform.Mobile.MVVM.Events;

namespace TammMobile.Comm.Enel.SMPR
{
    public class SMPRReplyEvent : PubSubEvent<ISMPRResponse>
    {
        public static void Subscribe(IEventAggregator eventAggregator, Action<ISMPRResponse> action)
        {
            Func<string, string, string> getValueOrNull = (title, value) => !string.IsNullOrEmpty(value) ? $"{title}:{value}\r\n" : null;

            eventAggregator.GetEvent<SMPRReplyEvent>().Subscribe((ISMPRResponse outcome) =>
            {
                //Result = reply;
                string resultDescription = $"Result Code:{outcome.ResultCode}\r\n";
                resultDescription += getValueOrNull("IsSuccess", outcome.IsSuccess.ToString());
                resultDescription += getValueOrNull("Result Error", outcome.ResultError);
                //await MessageBox.Show(NavigationService, "Reply from Smart Module", resultDescription, MessagBoxType.Ok).ConfigureAwait(false);
            });
        }
    }
}