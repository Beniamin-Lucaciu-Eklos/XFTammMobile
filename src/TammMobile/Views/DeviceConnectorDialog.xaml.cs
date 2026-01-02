using System;
using TammMobile.App;
using Xamarin.Forms;

namespace TammMobile.Views
{
    public partial class DeviceConnectorDialog : Frame
    {
        public DeviceConnectorDialog()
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
