using System;

namespace Terranova.CrossPlatform.Mobile.Core.Views
{
    public class TrnContentPageLoadEventArgs : EventArgs
    {
        public TrnContentPageLoadEventArgs(TrnContentPage page)
        {
            Page = page;
        }

        public TrnContentPage Page { get; }
    }
}
