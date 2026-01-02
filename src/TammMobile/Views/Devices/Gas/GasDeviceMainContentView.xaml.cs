using System;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Views.Cards;
using TammMobile.Views.Cards.Gas.Read;
using Terranova.CrossPlatform.Mobile.Core.Views;

namespace TammMobile.Views.Devices.Gas
{
    public partial class GasDeviceMainContentView : TrnContentView
    {
        public GasDeviceMainContentView()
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

                if (GasFlowrateThresholdCard.Supports(model))
                    content.Items.Add(new GasFlowrateThresholdCard(context));

                if (GasTotalizersCard.Supports(model))
                    content.Items.Add(new GasTotalizersCard(context));

                if (GasMeasuresCard.Supports(model))
                    content.Items.Add(new GasMeasuresCard(context));

                if (GasPressureThresholdsCard.Supports(model))
                    content.Items.Add(new GasPressureThresholdsCard(context));

                if (GasValveCard.Supports(model))
                    content.Items.Add(new GasValveCard(context));

                if (GasBatteriesCard.Supports(model))
                    content.Items.Add(new GasBatteriesCard(context));

                if (GasCommunicationCard.Supports(model))
                    content.Items.Add(new GasCommunicationCard(context));

                if (GasProverPulseCard.Supports(model))
                    content.Items.Add(new GasProverPulseCard(context));

                if (GasNetworkStatusCard.Supports(model))
                    content.Items.Add(new GasNetworkStatusCard(context));

                if (GasStatusCard.Supports(model))
                    content.Items.Add(new GasStatusCard(context));
            }
            catch (Exception ex)
            {
                context.Logger.WriteError(ex);
                throw;
            }
        }
    }
}