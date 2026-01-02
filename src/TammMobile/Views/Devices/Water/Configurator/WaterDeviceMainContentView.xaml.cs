using System;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Views.Cards;
using TammMobile.Views.Cards.Water.Read;
using Terranova.CrossPlatform.Mobile.Core.Views;

namespace TammMobile.Views.Devices.Water.Configurator
{
    public partial class WaterDeviceMainContentView : TrnContentView
    {
        public WaterDeviceMainContentView()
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

                if (WaterGeneralInformationsCard.Supports(model))
                    content.Items.Add(new WaterGeneralInformationsCard(context));

                if (WaterFirmwareCard.Supports(model))
                    content.Items.Add(new WaterFirmwareCard(context));

                if (WaterReadClockCard.Supports(model))
                    content.Items.Add(new WaterReadClockCard(context));

                if (WaterMeasuresCard.Supports(model))
                    content.Items.Add(new WaterMeasuresCard(context));

                if (WaterRadioModuleInfoCard.Supports(model))
                    content.Items.Add(new WaterRadioModuleInfoCard(context));

                if (WaterLeakageDiagnosticCard.Supports(model))
                    content.Items.Add(new WaterLeakageDiagnosticCard(context));

                if (WaterBurstDiagnosticCard.Supports(model))
                    content.Items.Add(new WaterBurstDiagnosticCard(context));

                if (WaterOverflowDiagnosticCard.Supports(model))
                    content.Items.Add(new WaterOverflowDiagnosticCard(context));

                if (WaterBackflowDiagnosticCard.Supports(model))
                    content.Items.Add(new WaterBackflowDiagnosticCard(context));

                if (WaterBatteryDiagnosticCard.Supports(model))
                    content.Items.Add(new WaterBatteryDiagnosticCard(context));

                if (WaterTamperingDiagnosticCard.Supports(model))
                    content.Items.Add(new WaterTamperingDiagnosticCard(context));

                if (WaterFreezingDiagnosticCard.Supports(model))
                    content.Items.Add(new WaterFreezingDiagnosticCard(context));

                if (WaterReverseInstallationDiagnosticCard.Supports(model))
                    content.Items.Add(new WaterReverseInstallationDiagnosticCard(context));

                if (WaterZeroConsumptionDiagnosticCard.Supports(model))
                    content.Items.Add(new WaterZeroConsumptionDiagnosticCard(context));

                if (DisplayDataVisualizationCard.Supports(model))
                    content.Items.Add(new DisplayDataVisualizationCard(context));

                if (WaterValveCard.Supports(model))
                    content.Items.Add(new WaterValveCard(context));

                if (WaterDeviceDiagnosticCard.Supports(model))
                    content.Items.Add(new WaterDeviceDiagnosticCard(context));

            }
            catch (Exception ex)
            {
                context.Logger.WriteError(ex);
                throw;
            }
        }
    }
}