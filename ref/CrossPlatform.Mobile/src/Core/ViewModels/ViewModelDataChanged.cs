using System;

namespace Terranova.CrossPlatform.Mobile.Core.ViewModels
{
    public delegate void ViewModelDataChangedEventHandler(object sender, ViewModelDataChangedEventArgs e);

    public class ViewModelDataChangedEventArgs : EventArgs
    {
        public ViewModelDataChangedEventArgs(string additionalInformations = null)
        {
            AdditionalInformations = additionalInformations;
        }

        public virtual string AdditionalInformations { get; }
    }
}