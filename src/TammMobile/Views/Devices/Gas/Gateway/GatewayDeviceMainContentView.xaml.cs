using System;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Views.Cards;
using TammMobile.Views.Cards.Gas.Read;
using TammMobile.Views.Cards.Gas.Read.Gateway;
using Terranova.CrossPlatform.Mobile.Core.Views;

namespace TammMobile.Views.Devices.Gas.Gateway
{
    public partial class GatewayDeviceMainContentView : TrnContentView
    {
        public GatewayDeviceMainContentView()
        {
        }

        protected override void OnInitializeComponent()
        {
            InitializeComponent();
        }

        protected override void OnBindingContextChanged()
        {
            base.OnBindingContextChanged();

            if (UnitOfWork is not null)
            {
                OnClearControls();
                OnCreateControls();
            }
        }

        protected override void OnClearControls()
        {
            base.OnClearControls();

            content.Items.Clear();
        }

        protected override void OnCreateControls()
        {
            base.OnCreateControls();

            ITMContext context = UnitOfWork?.Context as ITMContext;

            if (context is null)
                return;

            try
            {
                IDeviceModel model = context.Stage.Device.Model;

                if (GasGeneralInformationsCard.Supports(model))
                    content.Items.Add(new GasGeneralInformationsCard(context));

                if (GasFirmwareForMeterCard.Supports(model))
                    content.Items.Add(new GasFirmwareForMeterCard(context));

                if (GasReadClockCard.Supports(model))
                    content.Items.Add(new GasReadClockCard(context));

                if (GasBatteriesCard.Supports(model))
                    content.Items.Add(new GasBatteriesCard(context));

                if (GasCommunicationCard.Supports(model))
                    content.Items.Add(new GasCommunicationCard(context));

                if (GatewayStatusCard.Supports(model))
                    content.Items.Add(new GatewayStatusCard(context));
            }
            catch (Exception ex)
            {
                context.Logger.WriteError(ex);
                throw;
            }
        }
    }
}