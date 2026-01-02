using System;
using TammMobile.Core;
using TammMobile.Views.Devices.Electric.GME;
using TammMobile.Views.Devices.Gas;
using TammMobile.Views.Devices.Gas.Gateway;
using TammMobile.Views.Devices.Water.Configurator;
using Terranova.CrossPlatform.Core.Abstractions.Messaging;
using Terranova.CrossPlatform.Mobile.Core.Messaging;
using Terranova.CrossPlatform.Mobile.Core.Views;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Xamarin.Forms;

namespace TammMobile.Views.Devices
{
    public partial class DeviceMainContainerView : TrnContentView
    {
        public DeviceMainContainerView()
        {
        }

        protected override void OnInitializeComponent()
        {
            InitializeComponent();

            //TMBL!!!! Events Subscribe Page
            TrnMessagingCenter.Subscribe<TrnBindingContextChangeMessage>(this, TrnBindingContextChangeMessage.Code, source =>
            {
                OnClearControls();
                OnCreateControls();
            });

        }

        protected override void OnClearControls()
        {
            base.OnClearControls();

            Content = null;
        }

        protected override void OnCreateControls()
        {
            base.OnCreateControls();

            ITMContext context = UnitOfWork?.Context as ITMContext;

            if (context is null)
                return;

            try
            {
                switch (context.Stage.Kind)
                {
                    case TMStageKind.GMEStandalone:
                        GMEDiagnosticView diagnosticGMEMeterView = new GMEDiagnosticView();
                        diagnosticGMEMeterView.SetBinding(BindingContextProperty, "DiagnosticGMEMeter");
                        Content = diagnosticGMEMeterView;
                        break;

                    case TMStageKind.WaterConfigurator:
                        WaterDeviceMainContentView waterMainView = new WaterDeviceMainContentView();
                        waterMainView.SetBinding(BindingContextProperty, "DiagnosticWater");
                        Content = waterMainView;
                        break;

                    case TMStageKind.GasStandalone:
                        if (context.Stage.Device.Model.DeviceKind != TammMobileDeviceKind.Gateway)
                        {
                            GasDeviceMainContentView deviceMainView = new GasDeviceMainContentView();
                            deviceMainView.SetBinding(BindingContextProperty, "DeviceMain");
                            Content = deviceMainView;
                        }
                        else
                        {
                            GatewayDeviceMainContentView deviceMainView = new GatewayDeviceMainContentView();
                            deviceMainView.SetBinding(BindingContextProperty, "DiagnosticGateway");
                            Content = deviceMainView;
                        }
                        break;

                    default:
                        throw new NotImplementedException($"The stage kind '{context.Stage.Kind}' is not implemented.");
                }
            }
            catch (Exception ex)
            {
                context.Logger.WriteError(ex);
                throw;
            }
        }

        protected override void OnBindingContextChanged()
        {
            base.OnBindingContextChanged();
        }
    }
}