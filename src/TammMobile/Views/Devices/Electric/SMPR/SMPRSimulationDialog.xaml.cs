using System;
using TammMobile.App;
using Xamarin.Forms;

namespace TammMobile.Views.Devices.Electric.SMPR
{
    public partial class SMPRSimulationDialog : Frame
    {
        public SMPRSimulationDialog()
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