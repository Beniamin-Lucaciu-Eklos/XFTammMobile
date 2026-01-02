using System;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using TammMobile.Views.Controls;
using Terranova.CrossPlatform.Mobile.Core;
using Xamarin.Forms;

namespace TammMobile.Views.Devices.Gas
{
    public partial class GasValveLeakageTestForMeterPage : DeviceContentPage
    {
        protected override void OnInitializeComponent()
        {
            InitializeComponent();
        }

        protected override void OnClearControls()
        {
            base.OnClearControls();

            content.Items.Clear();
            innerCommands.Children.Clear();
        }

        protected override void OnCreateControls()
        {
            try
            {
                base.OnCreateControls();

                IsProceedVisible = false;

                if (Cards.Gas.Write.GasLeakageTestSettingsCard.Supports(UnitOfWork.Context.Stage.Device.Model))
                {
                    content.Items.Add(new Cards.Gas.Write.GasLeakageTestSettingsCard(UnitOfWork.Context));
                    IsProceedVisible = true;
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}