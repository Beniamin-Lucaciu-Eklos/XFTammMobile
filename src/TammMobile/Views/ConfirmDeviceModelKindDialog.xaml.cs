using System;
using TammMobile.App;
using Xamarin.Forms;

namespace TammMobile.Views
{
    public partial class ConfirmDeviceModelKindDialog : Frame
    {
        public ConfirmDeviceModelKindDialog()
        {
            try
            {
                InitializeComponent();
            }
            catch (Exception ex)
            {
                TMApplication.Current.Logger.WriteError(ex);
                throw;
            }
        }
    }
}
