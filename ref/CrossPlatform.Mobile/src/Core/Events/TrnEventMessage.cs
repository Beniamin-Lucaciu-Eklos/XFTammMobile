using Terranova.CrossPlatform.Mobile.Core.Views;

namespace Terranova.CrossPlatform.Mobile.Core.Events
{
    public class TrnEventMessage
    {
        public const string Id = "TrnEventMessage";

        public TrnEventMessage(TrnContentPageLoadEventArgs e)
        {
            Args = e;
        }

        public TrnContentPageLoadEventArgs Args { get; }
    }

    //public class TrnEventMessage<TrnMobileContextChangeEventArgs>
    //{
    //    public TrnEventMessage(TrnMobileContextChangeEventArgs)
    //    {

    //    }

    //    public const string TrnContextChanged = nameof(TrnContextChanged);
    //}
}
